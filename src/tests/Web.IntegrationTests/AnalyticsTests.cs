using AngleSharp.Dom;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Shouldly;

namespace BowRiver.Web.IntegrationTests;

/// <summary>The Google tag and the cookie banner (spec 013).</summary>
public sealed class AnalyticsTests(SiteFactory factory) : IClassFixture<SiteFactory>
{
    private const string TagId = "GTM-WBR44S8B";

    private static async Task<IDocument> GetAsync(HttpClient client, string? consentCookie = null)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, "/en-ca/");
        if (consentCookie is not null)
        {
            request.Headers.Add("Cookie", "consent=" + consentCookie);
        }

        using var response = await client.SendAsync(request, TestContext.Current.CancellationToken);
        response.EnsureSuccessStatusCode();
        return await SiteFactory.ParseAsync(response);
    }

    private static IElement? GoogleTag(IDocument doc) => doc.Head!.QuerySelector("script[src^='https://www.googletagmanager.com/gtm.js']");

    [Fact]
    public async Task A_first_visit_gets_the_banner_and_no_google_tag()
    {
        var doc = await GetAsync(factory.CreateSiteClient());

        var setup = doc.Head!.QuerySelector("script[data-google-tag]").ShouldNotBeNull();
        setup.GetAttribute("data-google-tag").ShouldBe(TagId);
        setup.GetAttribute("src")!.ShouldStartWith("/js/consent.js?v=");
        GoogleTag(doc).ShouldBeNull();

        var banner = doc.QuerySelector("section[data-consent]").ShouldNotBeNull();
        banner.HasAttribute("hidden").ShouldBeFalse();
        banner.GetAttribute("aria-label").ShouldBe("Cookie choice");
        banner.QuerySelectorAll("button[data-consent-choice]").Select(b => b.GetAttribute("data-consent-choice")).ShouldBe(["granted", "denied"]);
        banner.QuerySelector("a[href='/en-ca/privacy']").ShouldNotBeNull();
        doc.QuerySelector("footer button[data-consent-open]").ShouldNotBeNull();
    }

    [Fact]
    public async Task After_allowing_the_google_tag_loads_in_the_head_and_the_banner_stays_hidden()
    {
        var doc = await GetAsync(factory.CreateSiteClient(), "granted");

        GoogleTag(doc).ShouldNotBeNull().GetAttribute("src").ShouldBe($"https://www.googletagmanager.com/gtm.js?id={TagId}");
        GoogleTag(doc)!.HasAttribute("async").ShouldBeTrue();
        doc.QuerySelector("section[data-consent]")!.HasAttribute("hidden").ShouldBeTrue();
    }

    [Theory]
    [InlineData("denied")]
    [InlineData("something-else")]
    public async Task Without_an_allow_the_google_tag_never_loads(string cookie)
    {
        var doc = await GetAsync(factory.CreateSiteClient(), cookie);

        GoogleTag(doc).ShouldBeNull();
    }

    [Fact]
    public async Task Without_a_tag_id_there_is_no_tag_no_banner_and_a_strict_script_policy()
    {
        using var host = factory.WithWebHostBuilder(builder => builder.UseSetting("Analytics:GoogleTagId", ""));
        using var client = host.CreateClient(new WebApplicationFactoryClientOptions { BaseAddress = new Uri(SiteFactory.HttpsBase) });

        using var response = await client.GetAsync("/en-ca/", TestContext.Current.CancellationToken);
        var doc = await SiteFactory.ParseAsync(response);

        doc.Head!.QuerySelector("script[data-google-tag]").ShouldBeNull();
        doc.QuerySelector("[data-consent]").ShouldBeNull();
        doc.QuerySelector("[data-consent-open]").ShouldBeNull();
        response.Headers.GetValues("Content-Security-Policy").ShouldHaveSingleItem().ShouldContain("script-src 'self';");
    }
}
