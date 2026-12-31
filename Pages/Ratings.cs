using Microsoft.Playwright;
using static Microsoft.Playwright.Assertions;

namespace StreamBoxTests.Pages;

/// <summary>The star rating row of the detail panel, the rating badge on catalogue cards and the Rated tab.</summary>
public class Ratings : BasePage
{
    public Ratings(IPage page) : base(page)
    {
    }

    private ILocator YourRating => Page.Locator("#your-rating");
    private ILocator Stars => Page.Locator("#rating-row .rate");

    private async Task<string> TextAsync(string selector) => (await Page.Locator(selector).InnerTextAsync()).Trim();

    /// <summary>Clicks a star and waits for the rating line to show it, because the panel is redrawn after every rating.</summary>
    public async Task RateAsync(int stars)
    {
        await Page.Locator($"#rating-row .rate[data-stars='{stars}']").ClickAsync();
        await Expect(YourRating).ToHaveTextAsync($"Your rating: {stars} of 5");
    }

    public async Task ClearAsync()
    {
        await Page.Locator("#clear-rating").ClickAsync();
        await Expect(YourRating).ToHaveTextAsync("Not rated yet");
    }

    public async Task<string> RatingLineAsync()
    {
        await YourRating.WaitForAsync();
        return (await YourRating.InnerTextAsync()).Trim();
    }

    public async Task<bool> CanClearAsync()
    {
        await YourRating.WaitForAsync();
        return await Page.Locator("#clear-rating").CountAsync() > 0;
    }

    public async Task<int> FilledStarsAsync()
    {
        await YourRating.WaitForAsync();
        return await Page.Locator("#rating-row .rate.on").CountAsync();
    }

    public async Task<bool> AnyStarEnabledAsync()
    {
        await YourRating.WaitForAsync();
        foreach (var star in await Stars.AllAsync())
        {
            if (await star.IsEnabledAsync())
            {
                return true;
            }
        }
        return false;
    }

    public Task<int> StarCountAsync() => Stars.CountAsync();

    public Task<string> LockedHintAsync() => TextAsync("#rating-locked");

    public Task OpenRatedTabAsync() => Page.Locator("#tab-rated").ClickAsync();

    public async Task<int> RatedCountAsync() => int.Parse(await TextAsync("#rated-count"));

    public async Task<string> RatedSummaryAsync()
    {
        await OpenRatedTabAsync();
        return await TextAsync("#rated-summary");
    }

    public async Task<string> RatedEmptyNoticeAsync()
    {
        await OpenRatedTabAsync();
        return await TextAsync("#rated-empty");
    }

    /// <summary>Title and stars pairs, in the order the Rated tab lists them.</summary>
    public async Task<List<string>> RatedAsync()
    {
        await OpenRatedTabAsync();
        var rows = new List<string>();
        foreach (var item in await Page.Locator("#rated-list .detail").AllAsync())
        {
            rows.Add($"{await item.GetAttributeAsync("data-title")}={(await item.Locator(".stars").InnerTextAsync()).Trim()}");
        }
        return rows;
    }

    /// <summary>The rating badge on a catalogue card, or an empty string when the title is not rated.</summary>
    public async Task<string> CardBadgeAsync(string title)
    {
        await Page.Locator("#tab-browse").ClickAsync();
        var card = Page.Locator($"#catalogue .card[data-title=\"{title}\"]");
        await card.WaitForAsync();
        var badge = card.Locator(".my-rating");
        return await badge.CountAsync() == 0 ? "" : (await badge.InnerTextAsync()).Trim();
    }
}
