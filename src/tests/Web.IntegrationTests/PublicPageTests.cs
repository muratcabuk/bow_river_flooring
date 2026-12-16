using System.Net;
using System.Text.Json;
using BowRiver.Web.Catalog;

namespace BowRiver.Web.IntegrationTests;

public sealed class PublicPageTests(SiteFactory factory) : IClassFixture<SiteFactory>
{
    private const string Site = "https://bowriverflooringdecor.ca";

    [Theory]
    [MemberData(nameof(PublicPageData.Pages), MemberType = typeof(PublicPageData))]
    public async Task Page_renders_with_a_complete_head(string path, string title)
    {
        using var response = await factory.CreateSiteClient().GetAsync(path, TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        response.Content.Headers.ContentType!.MediaType.ShouldBe("text/html");
        var doc = await SiteFactory.ParseAsync(response);

        doc.DocumentElement.GetAttribute("lang").ShouldBe("en-CA");
        doc.DocumentElement.GetAttribute("dir").ShouldBe("ltr");
        doc.Title.ShouldBe(title);
        doc.QuerySelectorAll("h1").Length.ShouldBe(1);

        var description = doc.QuerySelector("meta[name=description]")!.GetAttribute("content")!;
        description.Length.ShouldBeInRange(140, 160);

        var canonical = Site + path.TrimEnd('/') + (path == "/en-ca/" ? "/" : "");
        doc.QuerySelector("link[rel=canonical]")!.GetAttribute("href").ShouldBe(canonical);
        doc.QuerySelector("link[rel=alternate][hreflang=en-CA]")!.GetAttribute("href").ShouldBe(canonical);
        doc.QuerySelector("link[rel=alternate][hreflang=x-default]")!.GetAttribute("href").ShouldBe(canonical);

        doc.QuerySelector("meta[property='og:title']")!.GetAttribute("content").ShouldBe(title);
        doc.QuerySelector("meta[property='og:url']")!.GetAttribute("content").ShouldBe(canonical);
        doc.QuerySelector("meta[property='og:image']")!.GetAttribute("content")!.ShouldStartWith(Site + "/img/");

        var jsonLd = doc.QuerySelector("script[type='application/ld+json']")!.TextContent;
        using var json = JsonDocument.Parse(jsonLd);
        json.RootElement.GetProperty("address").GetProperty("addressLocality").GetString().ShouldBe("Calgary");
        var hours = json.RootElement.GetProperty("openingHoursSpecification").EnumerateArray().ShouldHaveSingleItem();
        hours.GetProperty("dayOfWeek").EnumerateArray().Select(d => d.GetString())
            .ShouldBe(["Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday"]);
        hours.GetProperty("opens").GetString().ShouldBe("09:00");
        hours.GetProperty("closes").GetString().ShouldBe("17:00");

        // The showroom hours are in the footer of every page.
        var canada = System.Globalization.CultureInfo.GetCultureInfo("en-CA");
        var open = $"{new TimeOnly(9, 0).ToString("t", canada)} to {new TimeOnly(17, 0).ToString("t", canada)}";
        doc.QuerySelectorAll("footer .opening-hours > div").Select(line => line.TextContent)
            .ShouldBe(["Monday to Saturday" + open, "SundayClosed"]);

        // Indexing is on, so public pages carry no robots meta.
        doc.QuerySelector("meta[name=robots]").ShouldBeNull();
    }

    [Theory]
    [MemberData(nameof(PublicPageData.Pages), MemberType = typeof(PublicPageData))]
    public async Task Page_has_landmarks_alt_text_and_no_inline_styles_or_scripts(string path, string title)
    {
        _ = title;
        using var response = await factory.CreateSiteClient().GetAsync(path, TestContext.Current.CancellationToken);
        var doc = await SiteFactory.ParseAsync(response);

        doc.QuerySelector("header")!.ShouldNotBeNull();
        doc.QuerySelector("main#main")!.ShouldNotBeNull();
        doc.QuerySelector("footer")!.ShouldNotBeNull();
        doc.QuerySelector("a.skip-link[href='#main']")!.ShouldNotBeNull();
        doc.QuerySelectorAll("img").ShouldAllBe(img => img.HasAttribute("alt"));
        doc.QuerySelectorAll("[style]").ShouldBeEmpty();
        doc.QuerySelectorAll("script:not([src]):not([type='application/ld+json'])").ShouldBeEmpty();
        doc.QuerySelectorAll("a[href='']").ShouldBeEmpty();
    }

    [Theory]
    [MemberData(nameof(PublicPageData.Pages), MemberType = typeof(PublicPageData))]
    public async Task Page_does_not_use_the_bare_hidden_class(string path, string title)
    {
        _ = title;
        using var response = await factory.CreateSiteClient().GetAsync(path, TestContext.Current.CancellationToken);
        var doc = await SiteFactory.ParseAsync(response);

        // Browser extensions such as WordUp inject an unlayered `.hidden { display: none }`, which beats
        // Tailwind's layered `xl:block` and hid the whole desktop header (spec 015). Hide below a
        // breakpoint with `max-*:hidden` instead, so a foreign `.hidden` rule matches nothing.
        doc.QuerySelectorAll(".hidden").Select(e => e.OuterHtml[..Math.Min(e.OuterHtml.Length, 120)]).ShouldBeEmpty();
    }

    [Fact]
    public async Task Every_public_page_in_the_registry_is_reachable()
    {
        var client = factory.CreateSiteClient();
        foreach (var page in PublicPages.All)
        {
            using var response = await client.GetAsync(Web.Localization.CulturePath.Build(Web.Localization.CultureCatalog.Default, page.PagePath), TestContext.Current.CancellationToken);
            response.StatusCode.ShouldBe(HttpStatusCode.OK, page.PagePath);
        }
    }

    [Fact]
    public async Task Listing_pages_generate_a_tile_for_every_catalog_item()
    {
        foreach (var (path, category) in new[] { ("/en-ca/flooring", SiteCatalog.Flooring), ("/en-ca/interior", SiteCatalog.Interior) })
        {
            using var response = await factory.CreateSiteClient().GetAsync(path, TestContext.Current.CancellationToken);
            var doc = await SiteFactory.ParseAsync(response);

            var tiles = doc.QuerySelectorAll(".mat-row a").Select(a => a.GetAttribute("href")).ToList();
            tiles.ShouldBe(category.Items.Select(i => (string?)("#" + i.Anchor)).ToList());
            foreach (var item in category.Items)
            {
                doc.GetElementById(item.Anchor).ShouldNotBeNull($"{path} needs a section with id '{item.Anchor}'");
            }
        }
    }

    [Theory]
    [InlineData("/en-ca/faq/choosing")]
    [InlineData("/en-ca/faq/installation")]
    public async Task Faq_pages_show_every_answer_as_text_with_an_anchor_per_question(string path)
    {
        using var response = await factory.CreateSiteClient().GetAsync(path, TestContext.Current.CancellationToken);
        var doc = await SiteFactory.ParseAsync(response);

        var questions = doc.QuerySelectorAll("dl.faq dt");
        questions.Length.ShouldBeGreaterThanOrEqualTo(10);
        questions.ShouldAllBe(q => !string.IsNullOrEmpty(q.Id) && q.NextElementSibling!.LocalName == "dd"
            && q.NextElementSibling.TextContent.Trim().Length > 0);
        questions.Select(q => q.Id).Distinct().Count().ShouldBe(questions.Length);
        // Answers are plain text: no details/summary or hidden content to expand.
        doc.QuerySelectorAll("main details, main [hidden]").ShouldBeEmpty();
        doc.QuerySelector("nav[aria-label=Breadcrumb] a[href='/en-ca/#faq']").ShouldNotBeNull();
    }

    [Fact]
    public async Task Home_faq_section_links_to_both_faq_pages()
    {
        using var response = await factory.CreateSiteClient().GetAsync("/en-ca/", TestContext.Current.CancellationToken);
        var doc = await SiteFactory.ParseAsync(response);

        var links = doc.GetElementById("faq")!.QuerySelectorAll("a").Select(a => a.GetAttribute("href")).ToList();
        links.ShouldContain("/en-ca/faq/choosing");
        links.ShouldContain("/en-ca/faq/installation");
    }

    [Fact]
    public async Task Every_catalog_item_has_a_detail_page_linked_from_its_section_and_the_home_page()
    {
        var client = factory.CreateSiteClient();
        using var homeResponse = await client.GetAsync("/en-ca/", TestContext.Current.CancellationToken);
        var home = await SiteFactory.ParseAsync(homeResponse);
        var homeLinks = home.QuerySelectorAll("a").Select(a => a.GetAttribute("href")).ToHashSet();

        foreach (var (path, category) in new[] { ("/en-ca/flooring", SiteCatalog.Flooring), ("/en-ca/interior", SiteCatalog.Interior) })
        {
            using var response = await client.GetAsync(path, TestContext.Current.CancellationToken);
            var doc = await SiteFactory.ParseAsync(response);
            foreach (var item in category.Items)
            {
                item.DetailPage.ShouldNotBeNull($"'{item.Anchor}' needs a detail page");
                // "/Interior/WallPanelling" is served at "/interior/wall-panelling": compare without hyphens.
                var pagePath = PublicPages.All.Single(page => page.PagePath.Replace("-", "", StringComparison.Ordinal)
                    .Equals(item.DetailPage.ToLowerInvariant(), StringComparison.Ordinal)).PagePath;
                var detailPath = Web.Localization.CulturePath.Build(Web.Localization.CultureCatalog.Default, pagePath);

                doc.GetElementById(item.Anchor)!.QuerySelectorAll("a").Select(a => a.GetAttribute("href"))
                    .ShouldContain(detailPath, $"{path}#{item.Anchor} should link to {detailPath}");
                homeLinks.ShouldContain(detailPath);

                using var detail = await client.GetAsync(detailPath, TestContext.Current.CancellationToken);
                detail.StatusCode.ShouldBe(HttpStatusCode.OK, detailPath);
            }
        }
    }

    [Fact]
    public async Task Carpet_is_listed_under_interior_and_no_longer_under_flooring()
    {
        var client = factory.CreateSiteClient();
        using var flooringResponse = await client.GetAsync("/en-ca/flooring", TestContext.Current.CancellationToken);
        var flooring = await SiteFactory.ParseAsync(flooringResponse);
        flooring.GetElementById("carpet").ShouldBeNull();
        flooring.QuerySelectorAll("main a").Select(a => a.GetAttribute("href")).ShouldNotContain("/en-ca/interior/carpet");

        using var interiorResponse = await client.GetAsync("/en-ca/interior", TestContext.Current.CancellationToken);
        var interior = await SiteFactory.ParseAsync(interiorResponse);
        interior.GetElementById("carpet")!.QuerySelectorAll("a").Select(a => a.GetAttribute("href")).ShouldContain("/en-ca/interior/carpet");

        using var carpetResponse = await client.GetAsync("/en-ca/interior/carpet", TestContext.Current.CancellationToken);
        var carpet = await SiteFactory.ParseAsync(carpetResponse);
        carpet.QuerySelectorAll("nav[aria-label=Breadcrumb] a").Select(a => a.GetAttribute("href")).ShouldContain("/en-ca/interior");

        using var oldResponse = await client.GetAsync("/en-ca/flooring/carpet", TestContext.Current.CancellationToken);
        oldResponse.StatusCode.ShouldBe(HttpStatusCode.NotFound);
    }

    private static readonly string[] OurWorkLink = ["/en-ca/our-work"];

    [Fact]
    public async Task Header_links_are_culture_prefixed_and_mark_the_current_section()
    {
        using var response = await factory.CreateSiteClient().GetAsync("/en-ca/interior/wall-panelling", TestContext.Current.CancellationToken);
        var doc = await SiteFactory.ParseAsync(response);

        var nav = doc.QuerySelector("nav[aria-label=Main]")!;
        nav.QuerySelectorAll("a").Select(a => a.GetAttribute("href")).ShouldBe(
            [
                "/en-ca/flooring", "/en-ca/interior", "/en-ca/interior/carpet#stairs",
                .. (BowRiver.Web.Work.SiteWork.Projects.Count > 0 ? OurWorkLink : []),
                "/en-ca/#faq", "/en-ca/about",
            ]);
        nav.QuerySelector("a[aria-current=page]")!.TextContent.ShouldBe("Interior");
    }

    [Theory]
    [InlineData("dark", "dark")]
    [InlineData("light", "light")]
    [InlineData("system", null)]
    [InlineData("bogus", null)]
    public async Task Theme_cookie_is_rendered_on_the_server(string cookie, string? expected)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, "/en-ca/about");
        request.Headers.Add("Cookie", $"theme={cookie}");
        using var response = await factory.CreateSiteClient().SendAsync(request, TestContext.Current.CancellationToken);
        var doc = await SiteFactory.ParseAsync(response);

        doc.DocumentElement.GetAttribute("data-theme").ShouldBe(expected);
        var checkedValues = doc.QuerySelectorAll("input[data-theme-option]:checked").Select(i => i.GetAttribute("value")).Distinct();
        checkedValues.ShouldBe([expected ?? "system"]);
    }

    [Fact]
    public async Task Language_selector_is_hidden_while_there_is_one_language()
    {
        using var response = await factory.CreateSiteClient().GetAsync("/en-ca/", TestContext.Current.CancellationToken);
        var doc = await SiteFactory.ParseAsync(response);

        doc.QuerySelector("[aria-label=Language]").ShouldBeNull();
    }
}
