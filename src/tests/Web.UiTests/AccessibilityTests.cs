namespace BowRiver.Web.UiTests;

public static class AccessibilityPages
{
    public static TheoryData<string> Paths => new()
    {
        "/en-ca/",
        "/en-ca/flooring",
        "/en-ca/flooring/hardwood",
        "/en-ca/flooring/laminate",
        "/en-ca/flooring/vinyl",
        "/en-ca/flooring/lvp-lvt",
        "/en-ca/flooring/tile",
        "/en-ca/interior",
        "/en-ca/interior/wall-panelling",
        "/en-ca/interior/baseboards",
        "/en-ca/interior/carpet",
        "/en-ca/interior/area-rugs",
        "/en-ca/about",
        "/en-ca/book-a-measure",
        "/en-ca/privacy",
        "/en-ca/our-work",
        "/en-ca/our-work/" + UiTestWorkCatalog.BeforeAfterSlug,
        "/en-ca/faq/choosing",
        "/en-ca/faq/installation",
        "/en-ca/not-a-page",
    };
}

public sealed class DesktopAccessibilityTests(SiteServer server) : BrowserTest(server)
{
    [Theory]
    [MemberData(nameof(AccessibilityPages.Paths), MemberType = typeof(AccessibilityPages))]
    public async Task Page_passes_axe_in_the_light_theme(string path)
    {
        await Page.GotoAsync(path);
        await AssertAccessibleAsync();
    }

    [Theory]
    [MemberData(nameof(AccessibilityPages.Paths), MemberType = typeof(AccessibilityPages))]
    public async Task Page_passes_axe_in_the_dark_theme(string path)
    {
        await Page.Context.AddCookiesAsync([new() { Name = "theme", Value = "dark", Url = Server.BaseUrl }]);
        await Page.GotoAsync(path);
        await AssertAccessibleAsync();
    }
}

public sealed class MobileAccessibilityTests(SiteServer server) : BrowserTest(server)
{
    protected override Device Device => Device.Mobile;

    [Theory]
    [MemberData(nameof(AccessibilityPages.Paths), MemberType = typeof(AccessibilityPages))]
    public async Task Page_passes_axe_on_a_phone(string path)
    {
        await Page.GotoAsync(path);
        await AssertAccessibleAsync();
    }
}
