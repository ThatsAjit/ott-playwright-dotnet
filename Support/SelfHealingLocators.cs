using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace StreamBoxTests.Support;

/// <summary>
/// Resolves a Playwright locator by its page-object selector and, when the selector matches nothing,
/// asks Claude for a replacement based on the live DOM and the <i>intent</i> of the element
/// ("Book now link of a room card"). A healed selector is verified against the page, cached for the
/// rest of the run (and in test-artifacts/ai/heals.json for review), and recorded so the test report
/// shows every heal.
/// <para>
/// Offline (no API key) the intent is turned into a few conventional candidates (exact visible text,
/// aria-label / placeholder, form controls by label text, partial id / name from the broken selector).
/// </para>
/// </summary>
public static class SelfHealingLocators
{
    public sealed record HealEvent(string Intent, string Original, string Healed, string Source, string Reason)
    {
        public string Describe() => $"[{Source}] \"{Intent}\": {Original}  ->  {Healed} ({Reason})";
    }

    private static readonly Dictionary<string, string> Cache = new();
    private static readonly List<HealEvent> Events = new();
    private static readonly object Gate = new();
    public static int DomMaxChars => int.TryParse(Environment.GetEnvironmentVariable("AI_DOM_MAX_CHARS"), out var n) ? n : 20000;
    public static string CachePath => Path.Combine(AppContext.BaseDirectory, "test-artifacts", "ai", "heals.json");

    public static IReadOnlyList<HealEvent> ScenarioEvents { get { lock (Gate) { return Events.ToList(); } } }

    public static void Reset() { lock (Gate) { Events.Clear(); } }

    public static bool IsHealed(string original) { lock (Gate) { return Cache.ContainsKey(original); } }

    public static string Resolve(string original) { lock (Gate) { return Cache.TryGetValue(original, out var h) ? h : original; } }

    /// <summary>
    /// A locator for <paramref name="selector"/>; when it matches nothing, a healed locator.
    /// Throws <see cref="PlaywrightException"/> with the intent when nothing can be healed.
    /// </summary>
    public static async Task<ILocator> FindAsync(IPage page, string selector, string intent)
    {
        var current = Resolve(selector);
        if (await page.Locator(current).CountAsync() > 0)
        {
            return page.Locator(current).First;
        }
        if (current != selector)
        {
            lock (Gate) { Cache.Remove(selector); }
            if (await page.Locator(selector).CountAsync() > 0)
            {
                return page.Locator(selector).First;
            }
        }
        var healed = await HealAsync(page, selector, intent);
        return page.Locator(healed).First;
    }

    private static async Task<string> HealAsync(IPage page, string selector, string intent)
    {
        if (AiAssistant.IsOnline)
        {
            var byAi = await HealWithClaudeAsync(page, selector, intent);
            if (byAi is not null)
            {
                return byAi;
            }
        }
        foreach (var candidate in HeuristicCandidates(selector, intent))
        {
            try
            {
                if (await page.Locator(candidate).CountAsync() > 0)
                {
                    Record(selector, candidate, intent, "heuristic", "matched a conventional locator built from the intent");
                    return candidate;
                }
            }
            catch (PlaywrightException)
            {
                // invalid candidate for this page, try the next
            }
        }
        throw new PlaywrightException($"No element for \"{intent}\" (selector {selector}) and no healed locator matched either.");
    }

    private static async Task<string?> HealWithClaudeAsync(IPage page, string selector, string intent)
    {
        const string system = """
            You repair Playwright selectors for a test automation framework.
            Given the intent of an element, the selector that no longer matches, and the page's HTML,
            answer with a single JSON object and nothing else:
            {"selector":"<css selector or xpath=... >","reason":"<one short sentence>"}
            Prefer stable attributes (id, name, data-*, aria-label, visible text via :has-text()) over positions or styling classes.
            The selector must match exactly the element described by the intent.
            """;
        var html = await DomSnapshot.CaptureAsync(page, DomMaxChars);
        var reply = await AiAssistant.AskAsync(system, $"Intent: {intent}\nBroken selector: {selector}\nPage HTML:\n{html}", 1024);
        if (reply is null)
        {
            return null;
        }
        try
        {
            using var doc = JsonDocument.Parse(AiAssistant.Unfence(reply));
            var candidate = doc.RootElement.GetProperty("selector").GetString() ?? "";
            var reason = doc.RootElement.TryGetProperty("reason", out var r) ? r.GetString() ?? "" : "";
            if (candidate.Length > 0 && await page.Locator(candidate).CountAsync() > 0)
            {
                Record(selector, candidate, intent, "claude", reason);
                return candidate;
            }
            TestContext.Progress.WriteLine($"Claude proposed {candidate} for \"{intent}\" but it matches nothing");
        }
        catch (Exception e) when (e is JsonException or KeyNotFoundException or PlaywrightException)
        {
            TestContext.Progress.WriteLine($"Could not use Claude's selector proposal: {e.Message}");
        }
        return null;
    }

    /// <summary>Candidates derived from the intent text and the tokens of the broken selector.</summary>
    public static IEnumerable<string> HeuristicCandidates(string selector, string intent)
    {
        var quoted = Regex.Match(intent, "[\"']([^\"']+)[\"']");
        var text = quoted.Success
            ? quoted.Groups[1].Value
            : Regex.Replace(intent.Trim(), @"(?i)\s+(link|button|field|input|checkbox|heading|menu|tab|icon|card)s?\b.*$", "");
        var isField = Regex.IsMatch(intent, @"(?i)\b(field|input|textarea|text ?box|select|dropdown)\b");
        if (text.Length > 0)
        {
            var lit = text.Replace("\"", "\\\"");
            if (isField)
            {
                yield return $"input[placeholder=\"{lit}\"], textarea[placeholder=\"{lit}\"], input[aria-label=\"{lit}\"], input[name=\"{lit.ToLowerInvariant()}\"], input[id=\"{lit.ToLowerInvariant()}\"]";
                yield return $"xpath=//*[self::input or self::textarea or self::select][@id=//label[normalize-space()=\"{lit}\"]/@for]";
                yield return $"xpath=//label[normalize-space()=\"{lit}\"]/following::*[self::input or self::textarea or self::select][1]";
            }
            yield return $"xpath=//*[self::a or self::button or self::input[@type='submit' or @type='button']][normalize-space()=\"{lit}\" or @value=\"{lit}\"]";
            yield return $"[aria-label=\"{lit}\"], [placeholder=\"{lit}\"], [title=\"{lit}\"]";
            yield return $"a:has-text(\"{lit}\"), button:has-text(\"{lit}\")";
        }
        foreach (var token in Regex.Split(selector, "[^A-Za-z0-9]+").Select(t => t.ToLowerInvariant())
                     .Where(t => t.Length >= 4 && t is not ("legacy" or "input" or "button" or "class" or "xpath")))
        {
            yield return $"[id*=\"{token}\" i], [name*=\"{token}\" i], [data-testid*=\"{token}\" i]";
        }
    }

    private static void Record(string original, string healed, string intent, string source, string reason)
    {
        var e = new HealEvent(intent, original, healed, source, reason);
        lock (Gate)
        {
            Cache[original] = healed;
            Events.Add(e);
        }
        TestContext.Progress.WriteLine("Healed locator " + e.Describe());
        Persist();
    }

    /// <summary>Writes every healed selector of this run to test-artifacts/ai/heals.json so they can be fixed in the page objects.</summary>
    private static void Persist()
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(CachePath)!);
            Dictionary<string, string> copy;
            lock (Gate) { copy = new Dictionary<string, string>(Cache); }
            File.WriteAllText(CachePath, JsonSerializer.Serialize(copy, new JsonSerializerOptions { WriteIndented = true }));
        }
        catch (IOException e)
        {
            TestContext.Progress.WriteLine($"Could not write heal cache: {e.Message}");
        }
    }
}

/// <summary>A trimmed copy of the current page's HTML, small enough to send to the model.</summary>
public static class DomSnapshot
{
    public static async Task<string> CaptureAsync(IPage page, int maxChars)
    {
        string html;
        try
        {
            html = await page.EvaluateAsync<string>(
                "() => { const c = document.body.cloneNode(true); c.querySelectorAll('script,style,noscript,svg,iframe,link,meta').forEach(e => e.remove()); return c.outerHTML; }");
        }
        catch (PlaywrightException)
        {
            html = await page.ContentAsync();
        }
        html = Regex.Replace(html, "(?s)<!--.*?-->", "");
        html = Regex.Replace(html, "data:[a-z/+;=]+base64,[A-Za-z0-9+/=]+", "data:...");
        html = Regex.Replace(html, @"\s+", " ");
        return html.Length > maxChars ? html[..maxChars] + " ...[truncated]" : html;
    }

    public static async Task<string> VisibleTextAsync(IPage page)
    {
        try
        {
            var text = Regex.Replace(await page.InnerTextAsync("body"), @"\s+", " ").Trim();
            return text.Length > 4000 ? text[..4000] + " ...[truncated]" : text;
        }
        catch (PlaywrightException)
        {
            return "";
        }
    }
}
