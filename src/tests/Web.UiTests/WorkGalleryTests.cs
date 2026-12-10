using Microsoft.Playwright;
using Shouldly;

namespace BowRiver.Web.UiTests;

/// <summary>"Our work" (spec 010). The test server adds a project with a before and after pair.</summary>
public sealed class MobileWorkGalleryTests(SiteServer server) : BrowserTest(server)
{
    protected override Device Device => Device.Mobile;

    [Fact]
    public async Task Open_a_project_from_the_menu_and_the_listing()
    {
        await GoAsync("/en-ca/");
        await Page.GetByRole(AriaRole.Button, new() { Name = "Open menu" }).ClickAsync();
        await Page.GetByRole(AriaRole.Navigation, new() { Name = "Main, mobile" }).GetByRole(AriaRole.Link, new() { Name = "Our work" }).ClickAsync();
        await WaitForPageAsync("**/en-ca/our-work");

        var card = Page.Locator("article.work-card").First;
        var title = await card.GetByRole(AriaRole.Heading).TextContentAsync();
        await card.GetByRole(AriaRole.Link).ClickAsync();

        (await Page.GetByRole(AriaRole.Heading, new() { Level = 1 }).TextContentAsync()).ShouldBe(title);
        var overflow = await Page.EvaluateAsync<int>("document.documentElement.scrollWidth - window.innerWidth");
        overflow.ShouldBeLessThanOrEqualTo(0);
    }
}

public sealed class DesktopWorkGalleryTests(SiteServer server) : BrowserTest(server)
{
    [Fact]
    public async Task The_before_and_after_divider_moves_with_the_keyboard()
    {
        await GoAsync("/en-ca/our-work/" + UiTestWorkCatalog.BeforeAfterSlug);
        var slider = Page.GetByRole(AriaRole.Slider, new() { Name = "Slide to compare before and after" });
        await Assertions.Expect(slider).ToBeVisibleAsync();

        await slider.FocusAsync();
        await Page.Keyboard.PressAsync("End");

        await Assertions.Expect(slider).ToHaveValueAsync("100");
        await Assertions.Expect(slider).ToHaveAttributeAsync("aria-valuetext", "100% before, 0% after");
        (await Page.Locator("figure[data-compare]").EvaluateAsync<string>("f => f.style.getPropertyValue('--pos')")).ShouldBe("100%");
    }
}
