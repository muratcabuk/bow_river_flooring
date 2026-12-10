using Microsoft.Playwright;
using Shouldly;

namespace BowRiver.Web.UiTests;

/// <summary>The "Book a free measure" form (spec 008). The test server accepts instant posts.</summary>
public sealed class MobileMeasureRequestTests(SiteServer server) : BrowserTest(server)
{
    protected override Device Device => Device.Mobile;

    [Fact]
    public async Task Fill_in_and_send_the_form_from_the_footer_link()
    {
        await GoAsync("/en-ca/");
        await Page.Locator("footer").GetByRole(AriaRole.Link, new() { Name = "Book a free measure" }).ClickAsync();
        await WaitForPageAsync("**/en-ca/book-a-measure");

        await Page.GetByLabel("Name", new() { Exact = true }).FillAsync("Test Person");
        await Page.GetByLabel("Phone", new() { Exact = true }).FillAsync("403 555 0100");
        await Page.GetByRole(AriaRole.Radio, new() { Name = "Text message" }).CheckAsync();
        await Page.GetByLabel("Neighbourhood or postal code").FillAsync("Bowness");
        await Page.GetByRole(AriaRole.Checkbox, new() { Name = "LVP & LVT" }).CheckAsync();
        await Page.GetByRole(AriaRole.Button, new() { Name = "Send request" }).ClickAsync();

        await WaitForPageAsync("**/en-ca/book-a-measure?sent=true");
        (await Page.GetByRole(AriaRole.Status).GetByRole(AriaRole.Heading).TextContentAsync()).ShouldBe("Thanks, we've got your request.");
    }
}

public sealed class DesktopMeasureRequestTests(SiteServer server) : BrowserTest(server)
{
    [Fact]
    public async Task Errors_are_listed_with_links_to_their_fields_and_pass_axe()
    {
        await GoAsync("/en-ca/book-a-measure");
        await Page.GetByRole(AriaRole.Button, new() { Name = "Send request" }).ClickAsync();

        var summary = Page.GetByRole(AriaRole.Alert);
        await Assertions.Expect(summary.GetByRole(AriaRole.Heading)).ToHaveTextAsync("Please check 5 things");
        await Assertions.Expect(summary.GetByRole(AriaRole.Link, new() { Name = "Enter your name." })).ToHaveAttributeAsync("href", "#Input_Name");
        await Assertions.Expect(Page.GetByLabel("Name", new() { Exact = true })).ToHaveAttributeAsync("aria-invalid", "true");

        await AssertAccessibleAsync();
    }
}
