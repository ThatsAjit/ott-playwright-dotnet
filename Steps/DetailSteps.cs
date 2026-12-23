using NUnit.Framework;
using Reqnroll;
using StreamBoxTests.Pages;
using StreamBoxTests.Support;

namespace StreamBoxTests.Steps;

/// <summary>Plan cards and buttons, the detail subtitle and facts, card summaries, A-Z sort, the position slider and reset.</summary>
[Binding]
public sealed class DetailSteps
{
    private readonly ScenarioState _state;

    public DetailSteps(ScenarioState state)
    {
        _state = state;
    }

    private TitleDetails Details => new(_state.Page);

    [When("I start playing the title")]
    public Task WhenIStartPlayingTheTitle() => Details.StartPlayingAsync();

    [When("I move the position slider to {int} percent")]
    public Task WhenIMoveThePositionSliderToPercent(int percent) => Details.MoveSliderToAsync(percent);

    [When("I reset the demo")]
    public Task WhenIResetTheDemo() => Details.ResetDemoAsync();

    [Then("the plan cards are:")]
    public async Task ThenThePlanCardsAre(DataTable table)
    {
        var d = Details;
        var expected = new List<string>();
        var actual = new List<string>();
        foreach (var row in table.Rows)
        {
            var plan = row["plan"];
            expected.Add($"{plan} | {row["price"]} | {row["features"]}");
            actual.Add($"{plan} | {await d.PlanPriceAsync(plan)} | {await d.PlanFeaturesAsync(plan)}");
        }
        Assert.That(await d.PlanNamesAsync(), Is.EqualTo(table.Rows.Select(r => r["plan"]).ToList()), "Plan order");
        Assert.That(actual, Is.EqualTo(expected), "Plan cards");
    }

    [Then("the plan buttons read:")]
    public async Task ThenThePlanButtonsRead(DataTable table)
    {
        var d = Details;
        foreach (var (plan, label) in ScenarioState.KeyValues(table))
        {
            Assert.That(await d.PlanButtonLabelAsync(plan), Is.EqualTo(label), $"{plan} button");
        }
    }

    [Then("only the {string} plan button is disabled")]
    public async Task ThenOnlyThePlanButtonIsDisabled(string current)
    {
        var d = Details;
        foreach (var plan in await d.PlanNamesAsync())
        {
            Assert.That(await d.IsPlanButtonEnabledAsync(plan), Is.EqualTo(plan != current), $"{plan} button enabled");
        }
    }

    [Then("the detail subtitle reads {string}")]
    public async Task ThenTheDetailSubtitleReads(string subtitle) => Assert.That(await Details.DetailSubtitleAsync(), Is.EqualTo(subtitle), "Detail subtitle");

    [Then("the detail facts read {string}")]
    public async Task ThenTheDetailFactsRead(string facts) => Assert.That(await Details.DetailFactsAsync(), Is.EqualTo(facts), "Detail facts");

    [Then("the card of {string} reads {string}")]
    public async Task ThenTheCardOfReads(string title, string summary) => Assert.That(await Details.CardSummaryAsync(title), Is.EqualTo(summary), $"{title} card");

    [Then("the titles are in alphabetical order")]
    public async Task ThenTheTitlesAreInAlphabeticalOrder()
    {
        var titles = await Details.CardTitlesAsync();
        Assert.That(titles, Is.EqualTo(titles.OrderBy(t => t, StringComparer.OrdinalIgnoreCase).ToList()), "Catalogue order");
    }

    [Then("the position reads {string}")]
    public async Task ThenThePositionReads(string position) => Assert.That(await Details.PositionAsync(), Is.EqualTo(position), "Position label");
}
