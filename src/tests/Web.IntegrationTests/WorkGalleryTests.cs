using System.Net;
using BowRiver.Web.Work;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Shouldly;

namespace BowRiver.Web.IntegrationTests;

/// <summary>"Our work" (spec 010): visible only with projects, and linked from the product pages.</summary>
public sealed class WorkGalleryTests(SiteFactory factory) : IClassFixture<SiteFactory>
{
    private sealed class FixedCatalog(params WorkProject[] projects) : IWorkCatalog
    {
        public IReadOnlyList<WorkProject> Projects { get; } = projects;
    }

    private static readonly WorkPhoto Wide = new("tuscany-basement-1", 960, 640, "A test photo of a finished basement floor.");

    private static WorkProject Project(string slug, string[] materials, bool withBeforeAfter = false) => new(
        slug, "Test project " + slug, new string('d', 150), "Bowness", "Basement", materials, 500, null, "2 days",
        new DateOnly(2026, 10, 1), new DateTimeOffset(2026, 12, 10, 0, 0, 0, TimeSpan.Zero), ["What we did."], Wide, [],
        Before: withBeforeAfter ? Wide with { Alt = "Before: the bare concrete slab." } : null,
        After: withBeforeAfter ? Wide with { Alt = "After: wood-look vinyl on the same slab." } : null);

    private HttpClient Client(IWorkCatalog catalog) =>
        factory.WithWebHostBuilder(builder => builder.ConfigureTestServices(services => services.AddSingleton(catalog)))
            .CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false, BaseAddress = new Uri(SiteFactory.HttpsBase) });

    private static async Task<AngleSharp.Dom.IDocument> GetAsync(HttpClient client, string path)
    {
        using var response = await client.GetAsync(path, TestContext.Current.CancellationToken);
        response.StatusCode.ShouldBe(HttpStatusCode.OK, path);
        return await SiteFactory.ParseAsync(response);
    }

    [Fact]
    public async Task Without_projects_the_gallery_is_gone_everywhere()
    {
        var client = Client(new FixedCatalog());

        (await client.GetAsync("/en-ca/our-work", TestContext.Current.CancellationToken)).StatusCode.ShouldBe(HttpStatusCode.NotFound);
        (await client.GetAsync("/en-ca/our-work/anything", TestContext.Current.CancellationToken)).StatusCode.ShouldBe(HttpStatusCode.NotFound);
        foreach (var path in new[] { "/en-ca/", "/en-ca/flooring", "/en-ca/flooring/hardwood" })
        {
            var doc = await GetAsync(client, path);
            doc.QuerySelectorAll("a[href^='/en-ca/our-work']").ShouldBeEmpty(path);
            doc.GetElementById("recent-work-title").ShouldBeNull(path);
        }

        var sitemap = await client.GetStringAsync("/sitemap.xml", TestContext.Current.CancellationToken);
        sitemap.ShouldNotContain("our-work");
    }

    [Fact]
    public async Task With_projects_the_menu_home_and_matching_product_pages_link_to_them()
    {
        var client = Client(new FixedCatalog(Project("bowness-basement", ["vinyl"]), Project("bowness-stairs", ["carpet"])));

        var home = await GetAsync(client, "/en-ca/");
        home.QuerySelector("nav[aria-label=Main] a[href='/en-ca/our-work']")!.TextContent.ShouldBe("Our work");
        home.QuerySelectorAll("#recent-work-title ~ * a, section[aria-labelledby=recent-work-title] .work-card a")
            .Select(a => a.GetAttribute("href")).ShouldContain("/en-ca/our-work/bowness-basement");

        var vinyl = await GetAsync(client, "/en-ca/flooring/vinyl");
        vinyl.QuerySelectorAll(".work-card a").Select(a => a.GetAttribute("href")).ShouldBe(["/en-ca/our-work/bowness-basement"]);
        vinyl.QuerySelector("a[href='/en-ca/our-work?material=vinyl']").ShouldNotBeNull();

        // A material without projects still points to the gallery.
        var tile = await GetAsync(client, "/en-ca/flooring/tile");
        tile.QuerySelectorAll(".work-card").ShouldBeEmpty();
        tile.QuerySelector("main a[href='/en-ca/our-work']").ShouldNotBeNull();
    }

    [Fact]
    public async Task The_filter_narrows_the_list_and_rejects_materials_without_projects()
    {
        var client = Client(new FixedCatalog(Project("bowness-basement", ["vinyl"]), Project("bowness-stairs", ["carpet"])));

        var all = await GetAsync(client, "/en-ca/our-work");
        all.QuerySelectorAll("nav[aria-label='Filter projects by floor'] a").Select(a => a.TextContent).ShouldBe(["All", "Vinyl", "Carpet"]);
        all.QuerySelectorAll(".work-card").Length.ShouldBe(2);

        var carpet = await GetAsync(client, "/en-ca/our-work?material=carpet");
        carpet.QuerySelectorAll(".work-card a").Select(a => a.GetAttribute("href")).ShouldBe(["/en-ca/our-work/bowness-stairs"]);
        carpet.QuerySelector("a.chip[aria-current=page]")!.TextContent.ShouldBe("Carpet");

        (await client.GetAsync("/en-ca/our-work?material=tile", TestContext.Current.CancellationToken)).StatusCode.ShouldBe(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Before_and_after_renders_both_photos_and_a_labelled_hidden_slider()
    {
        var client = Client(new FixedCatalog(Project("bowness-basement", ["vinyl"], withBeforeAfter: true), Project("plain", ["carpet"])));

        var doc = await GetAsync(client, "/en-ca/our-work/bowness-basement");
        var figure = doc.QuerySelector("figure[data-compare]")!;
        figure.QuerySelectorAll("img").Select(img => img.GetAttribute("alt"))
            .ShouldBe(["After: wood-look vinyl on the same slab.", "Before: the bare concrete slab."]);
        var control = figure.QuerySelector("label.compare-control")!;
        control.HasAttribute("hidden").ShouldBeTrue("without JavaScript the photos sit side by side");
        control.TextContent.ShouldContain("Slide to compare before and after");
        control.QuerySelector("input[type=range]").ShouldNotBeNull();

        (await GetAsync(client, "/en-ca/our-work/plain")).QuerySelector("figure[data-compare]").ShouldBeNull();
    }

    [Fact]
    public async Task Every_photo_on_the_site_projects_is_served()
    {
        var client = factory.CreateSiteClient();
        foreach (var project in SiteWork.Projects)
        {
            var doc = await GetAsync(client, "/en-ca/our-work/" + project.Slug);
            var sources = doc.QuerySelectorAll("main img").SelectMany(img => img.GetAttribute("srcset")!.Split(',').Select(part => part.Trim().Split(' ')[0]));
            foreach (var src in sources)
            {
                using var image = await client.GetAsync(src, TestContext.Current.CancellationToken);
                image.StatusCode.ShouldBe(HttpStatusCode.OK, src);
            }
        }
    }
}
