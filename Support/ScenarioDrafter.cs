using System.Text.RegularExpressions;

namespace StreamBoxTests.Support;

/// <summary>
/// Drafts a Gherkin feature from a plain-English requirement, using <b>only the step definitions that
/// already exist</b> in this framework (it scans the Steps folder), so the draft runs without new glue code.
/// <para>
/// It is an NUnit test marked Explicit, so it never runs with the normal suite. Run it on demand:
/// <code>
/// $env:ANTHROPIC_API_KEY = "..."; $env:AI_REQUIREMENT = "A guest books the first room for 3 nights and sees the confirmation"
/// dotnet test --filter "FullyQualifiedName~ScenarioDrafter"
/// </code>
/// The draft is written to Features/drafts/ with the @draft tag.
/// </para>
/// </summary>
[TestFixture]
public class ScenarioDrafter
{
    private static readonly Regex Step = new("\\[(Given|When|Then|And|But)\\(\"((?:[^\"\\\\]|\\\\.)*)\"\\)\\]");

    [Test, Explicit("Needs ANTHROPIC_API_KEY and AI_REQUIREMENT; writes a draft feature file")]
    public async Task DraftFromRequirement()
    {
        var requirement = (Environment.GetEnvironmentVariable("AI_REQUIREMENT") ?? "").Trim();
        Assert.That(requirement, Is.Not.Empty, "Set AI_REQUIREMENT to what the scenario should verify");
        Assert.That(AiAssistant.IsOnline, Is.True, "ANTHROPIC_API_KEY is not set: the drafter needs Claude");

        var root = FindProjectRoot();
        var steps = Directory.GetFiles(Path.Combine(root, "Steps"), "*.cs")
            .SelectMany(f => Step.Matches(File.ReadAllText(f)).Select(m => $"{m.Groups[1].Value} {m.Groups[2].Value.Replace("\\\"", "\"")}"))
            .ToList();
        var examples = Directory.GetFiles(Path.Combine(root, "Features"), "*.feature").Take(2).Select(File.ReadAllText);

        const string system = """
            You write Reqnroll (Cucumber) Gherkin scenarios for an existing Playwright test framework.
            Use ONLY step texts from the provided list (Cucumber expressions: {int} is a number, {string} is a quoted string,
            a trailing colon means the step takes a data table; Reqnroll treats the first table row as a header).
            Do not invent steps. Output a complete .feature file only: a tag line "@draft", a Feature line, one or more
            Scenarios. Match the style of the example features. No explanations, no code fences.
            """;
        var user = $"Requirement:\n{requirement}\n\nAvailable steps:\n- {string.Join("\n- ", steps)}\n\nExample features for style:\n{string.Join("\n\n", examples)}";
        var feature = await AiAssistant.AskAsync(system, user, 4096);
        Assert.That(feature, Is.Not.Null.And.Contains("Feature:"), "Claude did not return a feature file");

        var slug = Regex.Replace(requirement.ToLowerInvariant(), "[^a-z0-9]+", "-").Trim('-');
        if (slug.Length > 60) slug = slug[..60];
        var dir = Path.Combine(root, "Features", "drafts");
        Directory.CreateDirectory(dir);
        var path = Path.Combine(dir, slug + ".feature");
        await File.WriteAllTextAsync(path, AiAssistant.Unfence(feature!) + "\n");
        TestContext.Out.WriteLine($"Draft written to {path}\n\n{feature}\n\n{AiAssistant.UsageSummary()}");
    }

    private static string FindProjectRoot()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null && dir.GetFiles("*.csproj").Length == 0)
        {
            dir = dir.Parent;
        }
        return dir?.FullName ?? throw new InvalidOperationException("Project root not found");
    }
}
