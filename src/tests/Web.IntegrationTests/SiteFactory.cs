using AngleSharp;
using AngleSharp.Dom;
using Microsoft.AspNetCore.Mvc.Testing;

namespace BowRiver.Web.IntegrationTests;

/// <summary>The real application on the in-memory test server, reached over https like production.</summary>
public sealed class SiteFactory : WebApplicationFactory<Program>
{
    // Not localhost: HSTS is deliberately never sent for localhost, and production is never localhost.
    public const string HttpsBase = "https://site.test";
    public const string HttpBase = "http://site.test";

    public HttpClient CreateSiteClient(bool followRedirects = false) => CreateClient(new WebApplicationFactoryClientOptions
    {
        AllowAutoRedirect = followRedirects,
        BaseAddress = new Uri(SiteFactory.HttpsBase),
        HandleCookies = false,
    });

    public static async Task<IDocument> ParseAsync(HttpResponseMessage response)
    {
        var html = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);
        var context = BrowsingContext.New(Configuration.Default);
        return await context.OpenAsync(req => req.Content(html), TestContext.Current.CancellationToken);
    }
}

public static class PublicPageData
{
    /// <summary>Every public page with its expected title.</summary>
    public static TheoryData<string, string> Pages => WithWork(new()
    {
        { "/en-ca/", "Flooring and Decor in Bowness, Calgary | Bow River Flooring & Decor" },
        { "/en-ca/flooring", "Flooring | Bow River Flooring & Decor" },
        { "/en-ca/flooring/hardwood", "Hardwood and Engineered Flooring | Bow River Flooring & Decor" },
        { "/en-ca/flooring/laminate", "Laminate Flooring | Bow River Flooring & Decor" },
        { "/en-ca/flooring/vinyl", "Luxury Vinyl Plank and Tile | Bow River Flooring & Decor" },
        { "/en-ca/flooring/lvp-lvt", "LVP and LVT: Luxury Vinyl Plank and Tile | Bow River Flooring & Decor" },
        { "/en-ca/flooring/tile", "Porcelain and Ceramic Tile | Bow River Flooring & Decor" },
        { "/en-ca/interior", "Interior Finishing | Bow River Flooring & Decor" },
        { "/en-ca/interior/wall-panelling", "Wall Panelling | Bow River Flooring & Decor" },
        { "/en-ca/interior/baseboards", "Baseboards and Mouldings | Bow River Flooring & Decor" },
        { "/en-ca/interior/carpet", "Carpet and Stair Runners | Bow River Flooring & Decor" },
        { "/en-ca/interior/area-rugs", "Area Rugs and Runners | Bow River Flooring & Decor" },
        { "/en-ca/about", "About Us | Bow River Flooring & Decor" },
        { "/en-ca/book-a-measure", "Book a Free Measure | Bow River Flooring & Decor" },
        { "/en-ca/privacy", "Privacy Notice | Bow River Flooring & Decor" },
        { "/en-ca/faq/choosing", "Choosing a Floor: Questions and Answers | Bow River Flooring & Decor" },
        { "/en-ca/faq/installation", "Installation and Care: Questions and Answers | Bow River Flooring & Decor" },
    });

    /// <summary>The "Our work" pages exist only while there are projects (spec 010).</summary>
    private static TheoryData<string, string> WithWork(TheoryData<string, string> pages)
    {
        if (BowRiver.Web.Work.SiteWork.Projects.Count > 0)
        {
            pages.Add("/en-ca/our-work", "Our Work | Bow River Flooring & Decor");
            foreach (var project in BowRiver.Web.Work.SiteWork.Projects)
            {
                pages.Add("/en-ca/our-work/" + project.Slug, project.Title + " | Bow River Flooring & Decor");
            }
        }

        return pages;
    }
}
