using System.Net;

namespace BowRiver.Web.IntegrationTests;

public sealed class RoutingTests(SiteFactory factory) : IClassFixture<SiteFactory>
{
    [Theory]
    [InlineData(null, null, "/en-ca/")]
    [InlineData(null, "fr-FR,en;q=0.5", "/en-ca/")]
    [InlineData("culture=en-CA", "de-DE", "/en-ca/")]
    public async Task Bare_root_redirects_to_a_culture(string? cookie, string? acceptLanguage, string expected)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, "/");
        if (cookie is not null) request.Headers.Add("Cookie", cookie);
        if (acceptLanguage is not null) request.Headers.Add("Accept-Language", acceptLanguage);

        using var response = await factory.CreateSiteClient().SendAsync(request, TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.Redirect);
        response.Headers.Location!.OriginalString.ShouldBe(expected);
        response.Headers.Vary.ShouldContain("Accept-Language");
    }

    [Fact]
    public async Task Prefixed_urls_are_never_redirected_by_headers()
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, "/en-ca/flooring");
        request.Headers.Add("Accept-Language", "fr-FR");

        using var response = await factory.CreateSiteClient().SendAsync(request, TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
    }

    [Theory]
    [InlineData("/flooring")]
    [InlineData("/xx-yy/flooring")]
    [InlineData("/ca-en/flooring")]
    [InlineData("/en-ca/flooring/index")]
    [InlineData("/en-ca/does-not-exist")]
    public async Task Unknown_or_unprefixed_urls_return_the_styled_404(string path)
    {
        using var response = await factory.CreateSiteClient().GetAsync(path, TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
        var doc = await SiteFactory.ParseAsync(response);
        doc.Title.ShouldBe("Page not found | Bow River Flooring & Decor");
        doc.QuerySelector("meta[name=robots]")!.GetAttribute("content").ShouldBe("noindex, nofollow");
        doc.QuerySelector("link[rel=canonical]").ShouldBeNull();
    }

    [Fact]
    public async Task Culture_endpoint_sets_the_cookie_and_returns_to_the_same_page()
    {
        using var response = await factory.CreateSiteClient().GetAsync(
            "/culture/en-ca?returnUrl=%2Fen-ca%2Fflooring%23tile", TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.Redirect);
        response.Headers.Location!.OriginalString.ShouldBe("/en-ca/flooring#tile");
        var cookie = response.Headers.GetValues("Set-Cookie").ShouldHaveSingleItem();
        cookie.ShouldStartWith("culture=en-CA");
        cookie.ShouldContain("httponly", Case.Insensitive);
        cookie.ShouldContain("secure", Case.Insensitive);
        cookie.ShouldContain("samesite=lax", Case.Insensitive);
    }

    [Theory]
    [InlineData("//evil.example/")]
    [InlineData("https://evil.example/")]
    public async Task Culture_endpoint_is_not_an_open_redirect(string returnUrl)
    {
        using var response = await factory.CreateSiteClient().GetAsync(
            "/culture/en-ca?returnUrl=" + Uri.EscapeDataString(returnUrl), TestContext.Current.CancellationToken);

        response.Headers.Location!.OriginalString.ShouldBe("/en-ca/");
    }

    [Fact]
    public async Task Culture_endpoint_rejects_unknown_cultures()
    {
        using var response = await factory.CreateSiteClient().GetAsync("/culture/xx-yy", TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
    }
}
