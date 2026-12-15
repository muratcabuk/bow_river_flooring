using Microsoft.Playwright;
using static Microsoft.Playwright.Assertions;

namespace BowRiver.Web.UiTests;

/// <summary>The cookie banner and the Google tag (spec 013). Google is never reached; see BrowserTest.</summary>
public abstract class ConsentTests(SiteServer server) : BrowserTest(server)
{
    protected override bool AnswerCookieBanner => false;

    private ILocator Banner => Page.GetByRole(AriaRole.Region, new() { Name = "Cookie choice" });

    private async Task<string?> ConsentCookieAsync() =>
        (await Page.Context.CookiesAsync()).FirstOrDefault(cookie => cookie.Name == "consent")?.Value;

    [Fact]
    public async Task Allowing_loads_the_google_tag_now_and_on_the_next_page()
    {
        await GoAsync("/en-ca/");
        await Expect(Banner).ToBeVisibleAsync();
        GoogleTagRequests.ShouldBeEmpty();

        await Banner.GetByRole(AriaRole.Button, new() { Name = "Allow" }).ClickAsync();

        await Expect(Banner).ToBeHiddenAsync();
        await Expect(Page.Locator("head script[data-google-tag-loader]")).ToHaveCountAsync(1);
        (await ConsentCookieAsync()).ShouldBe("granted");
        GoogleTagRequests.ShouldContain(path => path.StartsWith("/gtm.js?id=GTM-", StringComparison.Ordinal));

        GoogleTagRequests.Clear();
        await GoAsync("/en-ca/flooring");
        await Expect(Banner).ToBeHiddenAsync();
        GoogleTagRequests.ShouldContain(path => path.StartsWith("/gtm.js?id=GTM-", StringComparison.Ordinal));
    }

    [Fact]
    public async Task Saying_no_thanks_never_loads_the_google_tag()
    {
        await GoAsync("/en-ca/");

        await Banner.GetByRole(AriaRole.Button, new() { Name = "No thanks" }).ClickAsync();

        await Expect(Banner).ToBeHiddenAsync();
        (await ConsentCookieAsync()).ShouldBe("denied");
        await GoAsync("/en-ca/flooring");
        await Expect(Banner).ToBeHiddenAsync();
        await Expect(Page.Locator("head script[data-google-tag-loader]")).ToHaveCountAsync(0);
        GoogleTagRequests.ShouldBeEmpty();
    }

    [Fact]
    public async Task Cookie_settings_in_the_footer_reopens_the_choice_and_can_withdraw_it()
    {
        await Page.Context.AddCookiesAsync([new Cookie { Name = "consent", Value = "granted", Url = Server.BaseUrl }]);
        await GoAsync("/en-ca/");
        await Expect(Banner).ToBeHiddenAsync();

        var settings = Page.GetByRole(AriaRole.Contentinfo).GetByRole(AriaRole.Button, new() { Name = "Cookie settings" });
        await settings.ClickAsync();
        await Expect(Banner).ToBeVisibleAsync();
        await Expect(Banner.GetByRole(AriaRole.Button, new() { Name = "Allow" })).ToBeFocusedAsync();

        await Banner.GetByRole(AriaRole.Button, new() { Name = "No thanks" }).ClickAsync();

        // Withdrawing reloads the page, so a tag that already ran is gone.
        await Expect(Page.Locator("head script[data-google-tag-loader]")).ToHaveCountAsync(0);
        (await ConsentCookieAsync()).ShouldBe("denied");
    }

    [Fact]
    public async Task The_page_passes_axe_with_the_banner_open()
    {
        await GoAsync("/en-ca/");
        await Expect(Banner).ToBeVisibleAsync();
        await AssertAccessibleAsync();

        await Page.Context.AddCookiesAsync([new Cookie { Name = "theme", Value = "dark", Url = Server.BaseUrl }]);
        await GoAsync("/en-ca/book-a-measure");
        await Expect(Banner).ToBeVisibleAsync();
        await AssertAccessibleAsync();
    }
}

public sealed class DesktopConsentTests(SiteServer server) : ConsentTests(server);

public sealed class MobileConsentTests(SiteServer server) : ConsentTests(server)
{
    protected override Device Device => Device.Mobile;
}
