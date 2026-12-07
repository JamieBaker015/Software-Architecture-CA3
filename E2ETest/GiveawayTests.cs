using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;

namespace E2ETest;

public class GiveawayTests : PageTest
{
    [Test]
    public async Task PlatformButtonTest()
    {
        await Page.RouteAsync(
            "https://www.gamerpower.com/api/giveaways",
            route => route.FulfillAsync(new()
            {
                ContentType = "application/json",
                Body = """
                [
                  {
                    "id": 1,
                    "title": "PC test Giveaway",
                    "platforms": "PC",
                    "type": "Game",
                    "image": "",
                    "end_date": "",
                    "open_giveaway": "https://example.com/pc"
                  }
                ]
                """
            }));

        await Page.GotoAsync("http://localhost:5053");
        await Page.GetByRole(AriaRole.Link, new() { Name = "PC" }).ClickAsync();

        Assert.That(Page.Url, Does.Contain("platform=PC"));
        await Expect(Page.GetByLabel("Filter by platform")).ToHaveValueAsync("PC");
    }

    [Test]
    public async Task SearchFiltersGiveawaysByTitle()
    {
        await Page.RouteAsync(
            "https://www.gamerpower.com/api/giveaways",
            route => route.FulfillAsync(new()
            {
                ContentType = "application/json",
                Body = """
                [
                  {
                    "id": 1,
                    "title": "The Witcher 3 (PC) Giveaway",
                    "platforms": "PC",
                    "type": "Game",
                    "image": "",
                    "end_date": "",
                    "open_giveaway": "https://example.com/witcher-pc"
                  },
                  {
                    "id": 2,
                    "title": "Stardew Valley Giveaway",
                    "platforms": "PC",
                    "type": "Game",
                    "image": "",
                    "end_date": "",
                    "open_giveaway": "https://example.com/stardew"
                  },
                  {
                    "id": 3,
                    "title": "The Witcher 3 (Xbox) Giveaway",
                    "platforms": "Xbox",
                    "type": "Game",
                    "image": "",
                    "end_date": "",
                    "open_giveaway": "https://example.com/witcher-xbox"
                  }
                ]
                """
            }));

        await Page.GotoAsync("http://localhost:5053");
        await Page.GetByRole(AriaRole.Link, new() { Name = "View All Giveaways" }).ClickAsync();

        var rows = Page.Locator("tbody tr");
        await Expect(rows).ToHaveCountAsync(3);

        var search = Page.GetByLabel("Search titles");
        await search.FillAsync("  WITCHER  ");

        await Expect(rows).ToHaveCountAsync(2);
        await Expect(Page.GetByText("Stardew Valley Giveaway")).ToHaveCountAsync(0);

        await search.FillAsync("");
        await Expect(rows).ToHaveCountAsync(3);
    }
}