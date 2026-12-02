using Microsoft.Playwright;

namespace StreamBoxTests.Support;

/// <summary>
/// Produces a short diagnosis of a failed scenario for the test report: what the test expected, what
/// the page showed, the most likely cause and a suggested next step. With Claude online the diagnosis
/// is written by the model from the error, the URL, the page text and a DOM excerpt; offline it is a
/// plain structured summary of the same facts.
/// </summary>
public static class FailureTriage
{
    public static async Task<string> DiagnoseAsync(string scenarioName, string error, IPage page)
    {
        var url = page.IsClosed ? "" : page.Url;
        var title = page.IsClosed ? "" : await page.TitleAsync();
        var pageText = page.IsClosed ? "" : await DomSnapshot.VisibleTextAsync(page);

        if (AiAssistant.IsOnline && !page.IsClosed)
        {
            const string system = """
                You are a senior test automation engineer triaging a failed Playwright Reqnroll scenario.
                Reply in Markdown with exactly these headings: Summary, Likely cause, Evidence, Suggested fix.
                Be concrete and brief (under 150 words). Say whether this looks like an application defect,
                a test/locator problem, test data, or an environment/timing issue.
                """;
            var dom = await DomSnapshot.CaptureAsync(page, SelfHealingLocators.DomMaxChars);
            var reply = await AiAssistant.AskAsync(system,
                $"Scenario: {scenarioName}\nError: {error}\nURL: {url}\nTitle: {title}\nVisible page text: {pageText}\nDOM excerpt: {dom}", 1024);
            if (reply is not null)
            {
                return "### AI failure triage (Claude)\n" + reply;
            }
        }
        var firstLine = error.Split('\n')[0];
        var preview = pageText.Length > 300 ? pageText[..300] + "..." : pageText;
        return "### Failure triage (offline summary)\n"
               + $"- Scenario: {scenarioName}\n- Error: {firstLine}\n- URL: {url}\n- Page title: {title}\n"
               + $"- Visible text (start): {preview}\n- Set ANTHROPIC_API_KEY to get a model-written diagnosis here.";
    }
}
