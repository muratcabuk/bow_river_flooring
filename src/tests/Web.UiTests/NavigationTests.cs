using Microsoft.Playwright;

namespace BowRiver.Web.UiTests;

public sealed class DesktopNavigationTests(SiteServer server) : BrowserTest(server)
{
    [Fact]
    public async Task Home_to_flooring_to_lvp_lvt()
    {
        await GoAsync("/en-ca/");
        await Page.GetByRole(AriaRole.Navigation, new() { Name = "Main", Exact = true }).GetByRole(AriaRole.Link, new() { Name = "Flooring" }).ClickAsync();
        await WaitForPageAsync("**/en-ca/flooring");
        (await Page.GetByRole(AriaRole.Heading, new() { Level = 1 }).TextContentAsync()).ShouldBe("Five floors, chosen room by room.");

        await Page.GetByRole(AriaRole.Navigation, new() { Name = "Jump to a floor type" }).GetByRole(AriaRole.Link, new() { Name = "LVP & LVT" }).ClickAsync();
        await WaitForPageAsync("**/en-ca/flooring#lvp-lvt");

        await Page.GetByRole(AriaRole.Link, new() { Name = "LVP & LVT details" }).ClickAsync();
        await WaitForPageAsync("**/en-ca/flooring/lvp-lvt");
        (await Page.GetByRole(AriaRole.Heading, new() { Level = 1 }).TextContentAsync()).ShouldBe("LVP & LVT");
    }

    [Fact]
    public async Task Interior_to_wall_panelling_and_back_through_the_breadcrumb()
    {
        await GoAsync("/en-ca/interior");
        await Page.GetByRole(AriaRole.Link, new() { Name = "Wall panelling details" }).ClickAsync();
        await WaitForPageAsync("**/en-ca/interior/wall-panelling");
        (await Page.GetByRole(AriaRole.Heading, new() { Level = 1 }).TextContentAsync()).ShouldBe("Wall panelling");

        await Page.GetByRole(AriaRole.Navigation, new() { Name = "Breadcrumb" }).GetByRole(AriaRole.Link, new() { Name = "Interior" }).ClickAsync();
        await WaitForPageAsync("**/en-ca/interior");
    }

    [Fact]
    public async Task Theme_choice_persists_across_pages()
    {
        await GoAsync("/en-ca/");
        await Page.Locator("label[for=th-dark]").ClickAsync();
        (await Page.Locator("html").GetAttributeAsync("data-theme")).ShouldBe("dark");

        await GoAsync("/en-ca/about");
        (await Page.Locator("html").GetAttributeAsync("data-theme")).ShouldBe("dark");
        (await Page.Locator("#th-dark").IsCheckedAsync()).ShouldBeTrue();

        await Page.Locator("label[for=th-system]").ClickAsync();
        await GoAsync("/en-ca/");
        (await Page.Locator("html").GetAttributeAsync("data-theme")).ShouldBeNull();
    }

    [Fact]
    public async Task Slideshow_starts_paused_under_reduced_motion_and_steps_with_the_buttons()
    {
        await GoAsync("/en-ca/");
        var carousel = Page.GetByRole(AriaRole.Region, new() { Name = "Sample floors" });
        await carousel.GetByRole(AriaRole.Button, new() { Name = "Play slideshow" }).WaitForAsync();

        var slides = carousel.Locator("[data-slide]");
        (await slides.CountAsync()).ShouldBeGreaterThanOrEqualTo(6);
        (await slides.Nth(0).GetAttributeAsync("aria-hidden")).ShouldBeNull();

        await carousel.GetByRole(AriaRole.Button, new() { Name = "Next photo" }).ClickAsync();
        (await slides.Nth(1).GetAttributeAsync("aria-hidden")).ShouldBeNull();
        (await slides.Nth(0).GetAttributeAsync("aria-hidden")).ShouldBe("true");

        await carousel.GetByRole(AriaRole.Button, new() { Name = "Previous photo" }).ClickAsync();
        await carousel.GetByRole(AriaRole.Button, new() { Name = "Previous photo" }).ClickAsync();
        (await slides.Last.GetAttributeAsync("aria-hidden")).ShouldBeNull();
    }
}

public sealed class MobileNavigationTests(SiteServer server) : BrowserTest(server)
{
    protected override Device Device => Device.Mobile;

    [Fact]
    public async Task Menu_opens_navigates_and_closes_with_escape()
    {
        await GoAsync("/en-ca/");
        var toggle = Page.GetByRole(AriaRole.Button, new() { Name = "Open menu" });
        (await Page.GetByRole(AriaRole.Navigation, new() { Name = "Main", Exact = true }).IsVisibleAsync()).ShouldBeFalse();
        (await Page.GetByRole(AriaRole.Link, new() { Name = "Bow River Flooring & Decor on Facebook" }).IsVisibleAsync()).ShouldBeTrue();

        await toggle.ClickAsync();
        var menu = Page.GetByRole(AriaRole.Navigation, new() { Name = "Main, mobile" });
        await menu.WaitForAsync();
        (await Page.GetByRole(AriaRole.Button, new() { Name = "Close menu" }).GetAttributeAsync("aria-expanded")).ShouldBe("true");

        await Page.Keyboard.PressAsync("Escape");
        await menu.WaitForAsync(new() { State = WaitForSelectorState.Hidden });

        await toggle.ClickAsync();
        await menu.GetByRole(AriaRole.Link, new() { Name = "Interior" }).ClickAsync();
        await WaitForPageAsync("**/en-ca/interior");
        (await Page.GetByRole(AriaRole.Heading, new() { Level = 1 }).TextContentAsync()).ShouldBe("Soft floors, and the finishing around them.");
    }

    [Fact]
    public async Task Home_to_interior_to_carpet_through_the_menu()
    {
        await GoAsync("/en-ca/");
        await Page.GetByRole(AriaRole.Button, new() { Name = "Open menu" }).ClickAsync();
        await Page.GetByRole(AriaRole.Navigation, new() { Name = "Main, mobile" }).GetByRole(AriaRole.Link, new() { Name = "Interior" }).ClickAsync();
        await WaitForPageAsync("**/en-ca/interior");

        await Page.GetByRole(AriaRole.Link, new() { Name = "Carpet details" }).ClickAsync();
        await WaitForPageAsync("**/en-ca/interior/carpet");
        (await Page.GetByRole(AriaRole.Heading, new() { Level = 1 }).TextContentAsync()).ShouldBe("Carpet");
        var overflow = await Page.EvaluateAsync<int>("document.documentElement.scrollWidth - window.innerWidth");
        overflow.ShouldBeLessThanOrEqualTo(0);
    }
}
