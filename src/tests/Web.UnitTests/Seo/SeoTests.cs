using System.Text.Json;
using System.Xml.Linq;
using BowRiver.Web.Company;
using BowRiver.Web.Seo;
using Microsoft.Extensions.Options;

namespace BowRiver.Web.UnitTests.Seo;

public sealed class SeoTests
{
    private static readonly SiteUrls Urls = new(Options.Create(new SiteOptions { BaseUrl = "https://bowriverflooringdecor.ca/" }));

    [Fact]
    public void Page_urls_use_the_primary_domain_and_culture_prefix()
    {
        Urls.Page(Web.Localization.CultureCatalog.Default, "/").ShouldBe("https://bowriverflooringdecor.ca/en-ca/");
        Urls.Page(Web.Localization.CultureCatalog.Default, "/interior/wall-panelling")
            .ShouldBe("https://bowriverflooringdecor.ca/en-ca/interior/wall-panelling");
        Urls.Asset("img/a.webp").ShouldBe("https://bowriverflooringdecor.ca/img/a.webp");
    }

    [Fact]
    public void Alternates_list_every_culture_and_x_default()
    {
        var links = Urls.Alternates("/about");

        links.ShouldBe([
            new AlternateLink("en-CA", "https://bowriverflooringdecor.ca/en-ca/about"),
            new AlternateLink("x-default", "https://bowriverflooringdecor.ca/en-ca/about"),
        ]);
    }

    [Fact]
    public void Sitemap_lists_each_page_with_utc_lastmod_and_alternates()
    {
        var xml = Sitemap.Build([new PublicPage("/flooring", new DateTimeOffset(2026, 12, 9, 5, 0, 0, TimeSpan.FromHours(-7)))], Urls);

        var doc = XDocument.Parse(xml);
        XNamespace ns = "http://www.sitemaps.org/schemas/sitemap/0.9";
        var url = doc.Root!.Elements(ns + "url").ShouldHaveSingleItem();
        url.Element(ns + "loc")!.Value.ShouldBe("https://bowriverflooringdecor.ca/en-ca/flooring");
        url.Element(ns + "lastmod")!.Value.ShouldBe("2026-12-09T12:00:00Z");
        url.Elements(XName.Get("link", "http://www.w3.org/1999/xhtml"))
            .Select(l => l.Attribute("hreflang")!.Value)
            .ShouldBe(["en-CA", "x-default"]);
    }

    [Fact]
    public void Robots_blocks_crawling_until_indexing_is_allowed()
    {
        Robots.Build(false, Urls).ShouldBe("User-agent: *\nDisallow: /\n");
        Robots.Build(true, Urls).ShouldContain("Sitemap: https://bowriverflooringdecor.ca/sitemap.xml");
    }

    [Fact]
    public void Local_business_json_ld_carries_the_address_and_skips_empty_social_links()
    {
        var company = new CompanyOptions
        {
            Name = "Bow River Flooring & Decor",
            StreetAddress = "6404 Bowness Rd NW #113",
            Locality = "Calgary",
            Region = "AB",
            PostalCode = "T3B 0E6",
            CountryCode = "CA",
            PhoneDial = "+18255130961",
            Email = "info@bowriverflooringdecor.ca",
            MapUrl = "https://maps.app.goo.gl/x",
            AreaServed = ["Calgary"],
            InstagramUrl = "",
        };

        var json = StructuredData.LocalBusiness(company, Urls, "https://bowriverflooringdecor.ca/en-ca/");

        json.ShouldNotContain("<");
        json.ShouldNotContain("&");
        using var doc = JsonDocument.Parse(json);
        var root = doc.RootElement;
        root.GetProperty("@type").GetString().ShouldBe("HomeAndConstructionBusiness");
        root.GetProperty("name").GetString().ShouldBe("Bow River Flooring & Decor");
        root.GetProperty("address").GetProperty("addressLocality").GetString().ShouldBe("Calgary");
        root.TryGetProperty("sameAs", out _).ShouldBeFalse();
    }
}
