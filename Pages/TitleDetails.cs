using Microsoft.Playwright;

namespace StreamBoxTests.Pages;

/// <summary>Plan cards, the detail panel's subtitle and facts, catalogue card summaries, the position slider and reset.</summary>
public class TitleDetails : BasePage
{
    public TitleDetails(IPage page) : base(page)
    {
    }

    private ILocator PlanCard(string plan) => Page.Locator($"#plan-cards .plan[data-plan='{plan}']");

    public async Task<IReadOnlyList<string>> PlanNamesAsync()
    {
        await Page.Locator("#plan-cards .plan").First.WaitForAsync();
        var names = new List<string>();
        foreach (var card in await Page.Locator("#plan-cards .plan").AllAsync())
        {
            names.Add(await card.GetAttributeAsync("data-plan") ?? "");
        }
        return names;
    }

    public async Task<string> PlanPriceAsync(string plan) => (await PlanCard(plan).Locator("b").InnerTextAsync()).Trim();
    public async Task<string> PlanFeaturesAsync(string plan) => (await PlanCard(plan).Locator("p").InnerTextAsync()).Trim();
    public async Task<string> PlanButtonLabelAsync(string plan) => (await PlanCard(plan).Locator("button").InnerTextAsync()).Trim();
    public Task<bool> IsPlanButtonEnabledAsync(string plan) => PlanCard(plan).Locator("button").IsEnabledAsync();

    public async Task<string> DetailSubtitleAsync() => (await Page.Locator("#detail-title small").InnerTextAsync()).Trim();
    public async Task<string> DetailFactsAsync() => (await Page.Locator("#detail p.meta").InnerTextAsync()).Trim();

    public async Task<string> CardSummaryAsync(string title) =>
        (await Page.Locator($"#catalogue .card[data-title=\"{title}\"] .meta").InnerTextAsync()).Trim();

    public async Task<IReadOnlyList<string>> CardTitlesAsync()
    {
        await Page.Locator("#catalogue .card").First.WaitForAsync();
        var titles = new List<string>();
        foreach (var card in await Page.Locator("#catalogue .card").AllAsync())
        {
            titles.Add(await card.GetAttributeAsync("data-title") ?? "");
        }
        return titles;
    }

    public async Task StartPlayingAsync()
    {
        await Page.Locator("#play").ClickAsync();
        await Page.Locator("#player").WaitForAsync();
    }

    /// <summary>Moves the range input the way a user drag does: set the value and fire the input event.</summary>
    public Task MoveSliderToAsync(int percent) => Page.Locator("#seek").EvaluateAsync(
        "(el, v) => { el.value = v; el.dispatchEvent(new Event('input', { bubbles: true })); }", percent.ToString());

    public async Task<string> PositionAsync() => (await Page.Locator("#seek-value").InnerTextAsync()).Trim();

    public Task ResetDemoAsync() => Page.Locator("#reset").ClickAsync();
}
