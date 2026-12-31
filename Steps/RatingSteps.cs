using NUnit.Framework;
using Reqnroll;
using StreamBoxTests.Pages;
using StreamBoxTests.Support;

namespace StreamBoxTests.Steps;

/// <summary>Rating a title, the rating badge on cards, the Rated tab and sorting by my rating.</summary>
[Binding]
public sealed class RatingSteps
{
    private readonly ScenarioState _state;

    public RatingSteps(ScenarioState state)
    {
        _state = state;
    }

    private Ratings Rate => new(_state.Page);

    [When("I rate {string} {int} stars")]
    public async Task WhenIRateStars(string title, int stars)
    {
        var app = _state.RequireApp();
        await app.OpenBrowseTabAsync();
        await app.OpenTitleAsync(title);
        await Rate.RateAsync(stars);
    }

    [When("I clear the rating")]
    public Task WhenIClearTheRating() => Rate.ClearAsync();

    [When("I open the Rated tab")]
    public Task WhenIOpenTheRatedTab() => Rate.OpenRatedTabAsync();

    [Then("the rating line reads {string}")]
    public async Task ThenTheRatingLineReads(string expected) => Assert.That(await Rate.RatingLineAsync(), Is.EqualTo(expected), "Rating line");

    [Then("{int} stars are filled")]
    public async Task ThenStarsAreFilled(int expected) => Assert.That(await Rate.FilledStarsAsync(), Is.EqualTo(expected), "Filled stars");

    [Then("there is no button to clear the rating")]
    public async Task ThenThereIsNoButtonToClearTheRating() => Assert.That(await Rate.CanClearAsync(), Is.False, "Clear rating button shown");

    [Then("the rating stars are disabled")]
    public async Task ThenTheRatingStarsAreDisabled()
    {
        var r = Rate;
        Assert.That(await r.AnyStarEnabledAsync(), Is.False, "A rating star is enabled");
        Assert.That(await r.StarCountAsync(), Is.EqualTo(5), "Rating stars");
    }

    [Then("the rating hint reads {string}")]
    public async Task ThenTheRatingHintReads(string expected) => Assert.That(await Rate.LockedHintAsync(), Is.EqualTo(expected), "Rating hint");

    [Then("the Rated badge shows {int}")]
    public async Task ThenTheRatedBadgeShows(int expected) => Assert.That(await Rate.RatedCountAsync(), Is.EqualTo(expected), "Rated badge");

    [Then("the Rated tab says {string}")]
    public async Task ThenTheRatedTabSays(string expected) => Assert.That(await Rate.RatedEmptyNoticeAsync(), Is.EqualTo(expected), "Rated tab notice");

    [Then("the Rated tab lists:")]
    public async Task ThenTheRatedTabLists(DataTable table)
    {
        // a two-column table without a header row: Reqnroll treats the first line as the header
        var expected = new List<string> { $"{table.Header.ElementAt(0)}={table.Header.ElementAt(1)}" };
        expected.AddRange(table.Rows.Select(r => $"{r[0]}={r[1]}"));
        Assert.That(await Rate.RatedAsync(), Is.EqualTo(expected), "Rated titles in order");
    }

    [Then("the Rated summary reads {string}")]
    public async Task ThenTheRatedSummaryReads(string expected) => Assert.That(await Rate.RatedSummaryAsync(), Is.EqualTo(expected), "Rated summary");

    [Then("the card of {string} is badged {string}")]
    public async Task ThenTheCardOfIsBadged(string title, string badge) =>
        Assert.That(await Rate.CardBadgeAsync(title), Is.EqualTo(badge), $"{title} rating badge");

    [Then("the card of {string} has no rating badge")]
    public async Task ThenTheCardOfHasNoRatingBadge(string title) =>
        Assert.That(await Rate.CardBadgeAsync(title), Is.EqualTo(""), $"{title} rating badge");

    [Then("the first titles shown are:")]
    public async Task ThenTheFirstTitlesShownAre(DataTable table)
    {
        var expected = ScenarioState.Column(table);
        var titles = await _state.RequireApp().CardTitlesAsync();
        Assert.That(titles.Take(expected.Count), Is.EqualTo(expected), "First titles of " + string.Join(", ", titles));
    }
}
