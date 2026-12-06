using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;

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
}