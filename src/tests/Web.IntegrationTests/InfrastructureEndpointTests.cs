using System.Net;
using System.Xml.Linq;

namespace BowRiver.Web.IntegrationTests;

public sealed class InfrastructureEndpointTests(SiteFactory factory) : IClassFixture<SiteFactory>
{
    [Fact]
    public async Task Sitemap_lists_every_public_page_with_lastmod_and_alternates()
    {
        using var response = await factory.CreateSiteClient().GetAsync("/sitemap.xml", TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        response.Content.Headers.ContentType!.MediaType.ShouldBe("application/xml");
        var doc = XDocument.Parse(await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken));
        XNamespace ns = "http://www.sitemaps.org/schemas/sitemap/0.9";
        var urls = doc.Root!.Elements(ns + "url").ToList();
        urls.Select(u => u.Element(ns + "loc")!.Value).ShouldBe([
            "https://bowriverflooringdecor.ca/en-ca/",
            "https://bowriverflooringdecor.ca/en-ca/flooring",
            "https://bowriverflooringdecor.ca/en-ca/flooring/hardwood",
            "https://bowriverflooringdecor.ca/en-ca/flooring/laminate",
            "https://bowriverflooringdecor.ca/en-ca/flooring/vinyl",
            "https://bowriverflooringdecor.ca/en-ca/flooring/lvp-lvt",
            "https://bowriverflooringdecor.ca/en-ca/flooring/tile",
            "https://bowriverflooringdecor.ca/en-ca/interior",
            "https://bowriverflooringdecor.ca/en-ca/interior/wall-panelling",
            "https://bowriverflooringdecor.ca/en-ca/interior/baseboards",
            "https://bowriverflooringdecor.ca/en-ca/interior/carpet",
            "https://bowriverflooringdecor.ca/en-ca/interior/area-rugs",
            "https://bowriverflooringdecor.ca/en-ca/about",
            "https://bowriverflooringdecor.ca/en-ca/book-a-measure",
            "https://bowriverflooringdecor.ca/en-ca/privacy",
            "https://bowriverflooringdecor.ca/en-ca/faq/choosing",
            "https://bowriverflooringdecor.ca/en-ca/faq/installation",
            .. BowRiver.Web.Work.WorkQueries.PublicPages(new BowRiver.Web.Work.WorkCatalog()).Select(page => "https://bowriverflooringdecor.ca/en-ca" + page.PagePath),
        ]);
        urls.ShouldAllBe(u => u.Element(ns + "lastmod")!.Value.EndsWith('Z'));
        urls.ShouldAllBe(u => u.Elements(XName.Get("link", "http://www.w3.org/1999/xhtml")).Count() == 2);
    }

    [Fact]
    public async Task Robots_disallows_crawling_and_pages_are_noindex_when_indexing_is_off()
    {
        using var hidden = factory.WithWebHostBuilder(b => b.UseSetting("Site:AllowIndexing", "false"));
        var client = hidden.CreateClient(new() { BaseAddress = new Uri(SiteFactory.HttpsBase) });

        var body = await client.GetStringAsync("/robots.txt", TestContext.Current.CancellationToken);
        body.ShouldBe("User-agent: *\nDisallow: /\n");

        using var page = await client.GetAsync("/en-ca/", TestContext.Current.CancellationToken);
        var doc = await SiteFactory.ParseAsync(page);
        doc.QuerySelector("meta[name=robots]")!.GetAttribute("content").ShouldBe("noindex, nofollow");
    }

    [Fact]
    public async Task Robots_allows_crawling_and_points_to_the_sitemap_by_default()
    {
        // Indexing has been on since 2026-12-10, when the site went live (bowriverflooringyyc.ca, moved to bowriverflooringdecor.ca on 2026-12-15).
        var client = factory.CreateSiteClient();

        var robots = await client.GetStringAsync("/robots.txt", TestContext.Current.CancellationToken);
        robots.ShouldContain("Allow: /");
        robots.ShouldContain("Sitemap: https://bowriverflooringdecor.ca/sitemap.xml");

        using var page = await client.GetAsync("/en-ca/", TestContext.Current.CancellationToken);
        var doc = await SiteFactory.ParseAsync(page);
        doc.QuerySelector("meta[name=robots]").ShouldBeNull();
    }

    [Theory]
    [InlineData("/healthz/live")]
    [InlineData("/healthz/ready")]
    public async Task Health_endpoints_answer_over_plain_http_without_redirect(string path)
    {
        var client = factory.CreateClient(new() { BaseAddress = new Uri(SiteFactory.HttpBase), AllowAutoRedirect = false });

        using var response = await client.GetAsync(path, TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        (await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken)).ShouldBe("Healthy");
    }

    [Fact]
    public async Task Security_headers_and_strict_csp_are_sent()
    {
        using var response = await factory.CreateSiteClient().GetAsync("/en-ca/", TestContext.Current.CancellationToken);

        var csp = response.Headers.GetValues("Content-Security-Policy").ShouldHaveSingleItem();
        csp.ShouldContain("default-src 'self'");
        // The Google tag host is the only script exception (spec 013); the tag waits for consent.
        csp.ShouldContain("script-src 'self' https://*.googletagmanager.com;");
        csp.ShouldContain("connect-src 'self' https://*.google-analytics.com https://*.analytics.google.com https://*.googletagmanager.com https://www.google.com;");
        csp.ShouldContain("style-src 'self';");
        csp.ShouldContain("frame-ancestors 'none'");
        csp.ShouldNotContain("unsafe-inline");
        response.Headers.GetValues("X-Content-Type-Options").ShouldHaveSingleItem().ShouldBe("nosniff");
        response.Headers.GetValues("Referrer-Policy").ShouldHaveSingleItem().ShouldBe("strict-origin-when-cross-origin");
        response.Headers.GetValues("Strict-Transport-Security").ShouldHaveSingleItem().ShouldContain("max-age=");
        response.Headers.Contains("Permissions-Policy").ShouldBeTrue();
    }

    [Fact]
    public async Task Forwarded_https_from_the_ingress_is_honoured()
    {
        var client = factory.CreateClient(new() { BaseAddress = new Uri(SiteFactory.HttpBase), AllowAutoRedirect = false });
        using var request = new HttpRequestMessage(HttpMethod.Get, "/en-ca/");
        request.Headers.Add("X-Forwarded-Proto", "https");

        using var response = await client.SendAsync(request, TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        response.Headers.Contains("Strict-Transport-Security").ShouldBeTrue();
    }

    [Fact]
    public async Task Fingerprinted_static_files_get_a_long_cache_lifetime()
    {
        var client = factory.CreateSiteClient();
        using var page = await client.GetAsync("/en-ca/", TestContext.Current.CancellationToken);
        var doc = await SiteFactory.ParseAsync(page);
        var css = doc.QuerySelector("link[rel=stylesheet]")!.GetAttribute("href")!;
        css.ShouldContain("?v=");

        using var response = await client.GetAsync(css, TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        response.Headers.CacheControl!.ToString().ShouldBe("public, max-age=31536000, immutable");
    }

    [Fact]
    public async Task Responsive_images_have_versioned_srcset_and_lazy_loading_below_the_fold()
    {
        using var page = await factory.CreateSiteClient().GetAsync("/en-ca/", TestContext.Current.CancellationToken);
        var doc = await SiteFactory.ParseAsync(page);

        var images = doc.QuerySelectorAll("img[srcset]").ToList();
        images.ShouldNotBeEmpty();
        images.ShouldAllBe(i => i.GetAttribute("srcset")!.Contains("?v=") && i.HasAttribute("width") && i.HasAttribute("height"));
        images.Count(i => i.GetAttribute("fetchpriority") == "high").ShouldBe(1);
        images.Skip(1).ShouldAllBe(i => i.GetAttribute("loading") == "lazy");
    }
}
