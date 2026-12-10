using StreamBoxTests.Support;
using Reqnroll;

namespace StreamBoxTests.Steps;

[Binding]
public sealed class DownloadSteps
{
    private readonly ScenarioState _state;

    public DownloadSteps(ScenarioState state)
    {
        _state = state;
    }

    [When("I download the title")]
    public Task WhenIDownloadTheTitle() => _state.RequireApp().DownloadAsync();

    [When("I open the Downloads tab")]
    public Task WhenIOpenTheDownloadsTab() => _state.RequireApp().OpenDownloadsTabAsync();

    [When("I remove {string} from Downloads")]
    public async Task WhenIRemoveFromDownloads(string title)
    {
        await _state.RequireApp().OpenDownloadsTabAsync();
        await _state.RequireApp().RemoveDownloadAsync(title);
    }

    [Then("the download button reads {string}")]
    public async Task ThenTheDownloadButtonReads(string label) => Assert.That(await _state.RequireApp().DownloadButtonLabelAsync(), Is.EqualTo(label));

    [Then("the download button is disabled")]
    public async Task ThenTheDownloadButtonIsDisabled() => Assert.That(await _state.RequireApp().IsDownloadEnabledAsync(), Is.False);

    [Then("the download button is enabled")]
    public async Task ThenTheDownloadButtonIsEnabled() => Assert.That(await _state.RequireApp().IsDownloadEnabledAsync(), Is.True);

    [Then("the Downloads badge shows {int}")]
    public async Task ThenTheDownloadsBadgeShows(int expected) => Assert.That(await _state.RequireApp().DownloadsCountAsync(), Is.EqualTo(expected));

    [Then("the Downloads tab says {string}")]
    public async Task ThenTheDownloadsTabSays(string text)
    {
        await _state.RequireApp().OpenDownloadsTabAsync();
        Assert.That(await _state.RequireApp().DownloadsLimitTextAsync(), Is.EqualTo(text));
    }

    [Then("Downloads contains:")]
    public async Task ThenDownloadsContains(DataTable table)
    {
        await _state.RequireApp().OpenDownloadsTabAsync();
        Assert.That(await _state.RequireApp().DownloadTitlesAsync(), Is.EqualTo(ScenarioState.Column(table)));
    }

    [Then("Downloads is empty")]
    public async Task ThenDownloadsIsEmpty()
    {
        await _state.RequireApp().OpenDownloadsTabAsync();
        Assert.That(await _state.RequireApp().DownloadTitlesAsync(), Is.Empty);
    }
}
