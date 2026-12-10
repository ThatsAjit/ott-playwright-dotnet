using StreamBoxTests.Support;
using Microsoft.Playwright;

namespace StreamBoxTests.Pages;

/// <summary>
/// StreamBox demo (https://thatsajit.github.io/demo/ott/): catalogue with search, filters and sort, the
/// title detail panel with playback, My List, Continue watching and plans. One page object, because the
/// app is a single page with tabs.
/// </summary>
public class StreamBoxPage : BasePage
{
    public StreamBoxPage(IPage page) : base(page)
    {
    }

    private ILocator Cards => Page.Locator("#catalogue .card");
    private ILocator DetailMessage => Page.Locator("#detail-message .alert");
    private ILocator PlanMessage => Page.Locator("#plan-message .alert");

    // Selectors from an older build of the app that no longer match: used to demonstrate self-healing.
    private const string LegacySearch = "#catalogue-search-legacy";
    private const string LegacyAddToList = "button#add-to-list-legacy";
    private const string LegacyPlansTab = "a#nav-plans-legacy";

    /// <summary>Opens the app with its demo data reset, so every scenario starts on the Basic plan with an empty list.</summary>
    public async Task<StreamBoxPage> OpenAsync()
    {
        await Page.GotoAsync(TestConfig.BaseUrl.TrimEnd('/') + "/?reset=1");
        await Cards.First.WaitForAsync();
        return this;
    }

    public Task OpenBrowseTabAsync() => Page.ClickAsync("#tab-browse");
    public Task OpenMyListTabAsync() => Page.ClickAsync("#tab-mylist");
    public Task OpenContinueTabAsync() => Page.ClickAsync("#tab-continue");
    public Task OpenPlansTabAsync() => Page.ClickAsync("#tab-plans");

    public Task SwitchProfileAsync(string value) => Page.SelectOptionAsync("#profile", value);
    public async Task<string> PlanBadgeAsync() => (await Page.InnerTextAsync("#plan-badge")).Trim();
    public async Task<int> MyListCountAsync() => int.Parse(await Page.InnerTextAsync("#mylist-count"));

    // ---- browse ----
    public Task SearchAsync(string text) => Page.FillAsync("#search", text);
    public Task FilterGenreAsync(string genre) => Page.SelectOptionAsync("#filter-genre", new SelectOptionValue { Label = genre });
    public Task FilterTypeAsync(string value) => Page.SelectOptionAsync("#filter-type", value);
    public Task SortByAsync(string value) => Page.SelectOptionAsync("#sort", value);
    public Task<IReadOnlyList<string>> CardTitlesAsync() => TitlesAsync("#catalogue .card");
    public Task<int> CardCountAsync() => Cards.CountAsync();
    public Task<bool> IsBrowseEmptyShownAsync() => Page.Locator("#browse-empty").IsVisibleAsync();

    public async Task OpenTitleAsync(string title)
    {
        await Page.Locator($"#catalogue .card[data-title='{title}']").ClickAsync();
        await Page.Locator("#detail-title").WaitForAsync();
    }

    /// <summary>The heading text without its inline subtitle (year, genre, age, plan).</summary>
    public async Task<string> DetailTitleAsync() => (await Page.EvalOnSelectorAsync<string>("#detail-title", "h => h.firstChild.textContent")).Trim();
    public async Task<string> DetailSynopsisAsync() => (await Page.InnerTextAsync("#detail-synopsis")).Trim();
    public Task<bool> IsPlayEnabledAsync() => Page.Locator("#play").IsEnabledAsync();
    public async Task<bool> IsUpgradeShownAsync() => await Page.Locator("#upgrade").CountAsync() > 0;
    public async Task<string> ToggleListLabelAsync() => (await Page.InnerTextAsync("#toggle-list")).Trim();
    public Task ToggleMyListAsync() => Page.ClickAsync("#toggle-list");

    public async Task PlayAsync() { await Page.ClickAsync("#play"); await Page.Locator("#player").WaitForAsync(); }

    /// <summary>Moves the position slider to a percentage through the DOM (range inputs do not accept typed text).</summary>
    public Task SeekToAsync(int percent) => Page.EvalOnSelectorAsync("#seek", "(el, v) => { el.value = v; el.dispatchEvent(new Event('input', { bubbles: true })); }", percent.ToString());

    public async Task StopAndSaveAsync() { await Page.ClickAsync("#stop"); await DetailMessage.WaitForAsync(); }
    public async Task<string> DetailMessageAsync() => (await DetailMessage.InnerTextAsync()).Trim();

    // ---- my list, continue watching, plans ----
    public Task<IReadOnlyList<string>> MyListTitlesAsync() => TitlesAsync("#mylist-grid .card");
    public Task<IReadOnlyList<string>> ContinueWatchingTitlesAsync() => TitlesAsync("#continue-list .detail");
    public async Task<string> ContinueWatchingProgressOfAsync(string title) => (await Page.InnerTextAsync($"#continue-list .detail[data-title='{title}'] .progress-value")).Trim();

    public async Task ChoosePlanAsync(string plan) { await Page.ClickAsync($".plan[data-plan='{plan}'] .choose-plan"); await PlanMessage.WaitForAsync(); }
    public async Task<string> PlanMessageAsync() => (await PlanMessage.InnerTextAsync()).Trim();
    public async Task<bool> IsCurrentPlanAsync(string plan) => await Page.Locator($".plan.current[data-plan='{plan}']").CountAsync() > 0;

    private async Task<IReadOnlyList<string>> TitlesAsync(string selector)
    {
        var titles = new List<string>();
        foreach (var el in await Page.Locator(selector).AllAsync())
        {
            titles.Add(await el.GetAttributeAsync("data-title") ?? "");
        }
        return titles;
    }

    // ---- downloads ----
    public async Task DownloadAsync() { await Page.ClickAsync("#download"); await DetailMessage.WaitForAsync(); }
    public async Task<string> DownloadButtonLabelAsync() => (await Page.InnerTextAsync("#download")).Trim();
    public Task<bool> IsDownloadEnabledAsync() => Page.Locator("#download").IsEnabledAsync();
    public Task OpenDownloadsTabAsync() => Page.ClickAsync("#tab-downloads");
    public async Task<int> DownloadsCountAsync() => int.Parse(await Page.InnerTextAsync("#downloads-count"));
    public async Task<string> DownloadsLimitTextAsync() => (await Page.InnerTextAsync("#downloads-limit")).Trim();
    public Task<IReadOnlyList<string>> DownloadTitlesAsync() => TitlesAsync("#downloads-list .detail");
    public Task RemoveDownloadAsync(string title) => Page.ClickAsync($"#downloads-list .detail[data-title='{title}'] .remove-download");

    // ---- self-healing demonstrations ----
    public async Task SearchWithLegacyLocatorAsync(string text)
    {
        var field = await SelfHealingLocators.FindAsync(Page, LegacySearch, "Search field of the catalogue (placeholder \"title or cast\")");
        await field.FillAsync(text);
    }

    public async Task AddToMyListWithLegacyLocatorAsync()
    {
        var button = await SelfHealingLocators.FindAsync(Page, LegacyAddToList, "\"Add to My List\" button");
        await button.ClickAsync();
    }

    public async Task OpenPlansTabWithLegacyLocatorAsync()
    {
        var tab = await SelfHealingLocators.FindAsync(Page, LegacyPlansTab, "\"Plans\" tab button");
        await tab.ClickAsync();
    }
}
