using StreamBoxTests.Pages;
using StreamBoxTests.Support;
using Reqnroll;

namespace StreamBoxTests.Steps;

[Binding]
public sealed class StreamBoxSteps
{
    private readonly ScenarioState _state;

    public StreamBoxSteps(ScenarioState state)
    {
        _state = state;
    }

    private StreamBoxPage App => _state.RequireApp();

    [Given("I open the streaming app")]
    public async Task GivenIOpenTheStreamingApp() => _state.App = await new StreamBoxPage(_state.Page).OpenAsync();

    [When("I search the catalogue for {string}")]
    public Task WhenISearchTheCatalogueFor(string text) => App.SearchAsync(text);

    [When("I filter the catalogue by genre {string}")]
    public Task WhenIFilterTheCatalogueByGenre(string genre) => App.FilterGenreAsync(genre);

    [When("I filter the catalogue by type {string}")]
    public Task WhenIFilterTheCatalogueByType(string type) => App.FilterTypeAsync(type);

    [When("I sort the catalogue by {string}")]
    public Task WhenISortTheCatalogueBy(string sort) => App.SortByAsync(sort);

    [When("I switch to the {string} profile")]
    public Task WhenISwitchToTheProfile(string profile) => App.SwitchProfileAsync(profile);

    [When("I open the title {string}")]
    public async Task WhenIOpenTheTitle(string title)
    {
        await App.OpenBrowseTabAsync();
        await App.OpenTitleAsync(title);
    }

    [When("I toggle the title in My List")]
    public Task WhenIToggleTheTitleInMyList() => App.ToggleMyListAsync();

    [When("I play the title and stop at {int} percent")]
    public async Task WhenIPlayTheTitleAndStopAtPercent(int percent)
    {
        await App.PlayAsync();
        await App.SeekToAsync(percent);
        await App.StopAndSaveAsync();
    }

    [When("I open the My List tab")]
    public Task WhenIOpenTheMyListTab() => App.OpenMyListTabAsync();

    [When("I open the Continue watching tab")]
    public Task WhenIOpenTheContinueWatchingTab() => App.OpenContinueTabAsync();

    [When("I open the Plans tab")]
    public Task WhenIOpenThePlansTab() => App.OpenPlansTabAsync();

    [When("I choose the {string} plan")]
    public async Task WhenIChooseThePlan(string plan)
    {
        await App.OpenPlansTabAsync();
        await App.ChoosePlanAsync(plan);
    }

    [Then("{int} title(s) is/are shown")]
    public async Task ThenTitlesAreShown(int expected) =>
        Assert.That(await App.CardCountAsync(), Is.EqualTo(expected), "Titles: " + string.Join(", ", await App.CardTitlesAsync()));

    [Then("the shown titles are:")]
    public async Task ThenTheShownTitlesAre(DataTable table) => Assert.That(await App.CardTitlesAsync(), Is.EqualTo(ScenarioState.Column(table)));

    [Then("the first title shown is {string}")]
    public async Task ThenTheFirstTitleShownIs(string title) => Assert.That((await App.CardTitlesAsync())[0], Is.EqualTo(title));

    [Then("no titles are shown")]
    public async Task ThenNoTitlesAreShown()
    {
        Assert.That(await App.CardCountAsync(), Is.EqualTo(0));
        Assert.That(await App.IsBrowseEmptyShownAsync(), Is.True, "Empty message shown");
    }

    [Then("the detail panel shows {string}")]
    public async Task ThenTheDetailPanelShows(string title)
    {
        Assert.That(await App.DetailTitleAsync(), Is.EqualTo(title));
        Assert.That(await App.DetailSynopsisAsync(), Is.Not.Empty);
    }

    [Then("playback is locked behind an upgrade")]
    public async Task ThenPlaybackIsLockedBehindAnUpgrade()
    {
        Assert.That(await App.IsPlayEnabledAsync(), Is.False, "Play enabled");
        Assert.That(await App.IsUpgradeShownAsync(), Is.True, "Upgrade button shown");
    }

    [Then("playback is available")]
    public async Task ThenPlaybackIsAvailable()
    {
        Assert.That(await App.IsPlayEnabledAsync(), Is.True, "Play enabled");
        Assert.That(await App.IsUpgradeShownAsync(), Is.False, "Upgrade button hidden");
    }

    [Then("the My List button reads {string}")]
    public async Task ThenTheMyListButtonReads(string label) => Assert.That(await App.ToggleListLabelAsync(), Is.EqualTo(label));

    [Then("the My List badge shows {int}")]
    public async Task ThenTheMyListBadgeShows(int expected) => Assert.That(await App.MyListCountAsync(), Is.EqualTo(expected));

    [Then("My List contains:")]
    public async Task ThenMyListContains(DataTable table)
    {
        await App.OpenMyListTabAsync();
        Assert.That(await App.MyListTitlesAsync(), Is.EqualTo(ScenarioState.Column(table)));
    }

    [Then("My List is empty")]
    public async Task ThenMyListIsEmpty()
    {
        await App.OpenMyListTabAsync();
        Assert.That(await App.MyListTitlesAsync(), Is.Empty);
    }

    [Then("the detail message is {string}")]
    public async Task ThenTheDetailMessageIs(string expected) => Assert.That(await App.DetailMessageAsync(), Is.EqualTo(expected));

    [Then("Continue watching shows {string} at {string}")]
    public async Task ThenContinueWatchingShowsAt(string title, string progress)
    {
        await App.OpenContinueTabAsync();
        Assert.That(await App.ContinueWatchingTitlesAsync(), Does.Contain(title));
        Assert.That(await App.ContinueWatchingProgressOfAsync(title), Is.EqualTo(progress));
    }

    [Then("Continue watching is empty")]
    public async Task ThenContinueWatchingIsEmpty()
    {
        await App.OpenContinueTabAsync();
        Assert.That(await App.ContinueWatchingTitlesAsync(), Is.Empty);
    }

    [Then("the plan badge reads {string}")]
    public async Task ThenThePlanBadgeReads(string expected) => Assert.That(await App.PlanBadgeAsync(), Is.EqualTo(expected));

    [Then("the plan message is {string}")]
    public async Task ThenThePlanMessageIs(string expected) => Assert.That(await App.PlanMessageAsync(), Is.EqualTo(expected));

    [Then("the {string} plan is marked current")]
    public async Task ThenThePlanIsMarkedCurrent(string plan) => Assert.That(await App.IsCurrentPlanAsync(plan), Is.True, plan + " current");
}
