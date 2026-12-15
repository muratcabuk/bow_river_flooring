using BowRiver.Web.Infrastructure;
using BowRiver.Web.Seo;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Primitives;
using NSubstitute;

namespace BowRiver.Web.UnitTests.Infrastructure;

public sealed class InfrastructureTests
{
    [Fact]
    public void Versioned_static_files_are_cached_for_a_year()
    {
        var query = new QueryCollection(new Dictionary<string, StringValues> { ["v"] = "abc" });

        StaticFileCaching.CacheControlFor(query).ShouldBe(StaticFileCaching.Versioned);
        StaticFileCaching.CacheControlFor(QueryCollection.Empty).ShouldBe(StaticFileCaching.Unversioned);
    }

    [Fact]
    public void Shell_builds_head_data_from_the_request_and_the_injected_clock()
    {
        var shell = CreateShell(new DateTimeOffset(2027, 1, 1, 3, 0, 0, TimeSpan.Zero), allowIndexing: true);
        var context = new DefaultHttpContext();
        context.Request.Path = "/en-ca/flooring";
        context.Request.Headers.Cookie = "theme=dark";

        var model = shell.Build(context, new PageMeta { Title = "Flooring", Description = "d" });

        model.FullTitle.ShouldBe("Flooring | Bow River Flooring & Decor");
        model.Canonical.ShouldBe("https://bowriverflooringdecor.ca/en-ca/flooring");
        model.ThemeAttribute.ShouldBe("dark");
        model.NoIndex.ShouldBeFalse();
        model.Year.ShouldBe(2027);
        model.HomePath.ShouldBe("/en-ca/");
    }

    [Fact]
    public void Shell_marks_unprefixed_and_error_pages_noindex_without_canonical()
    {
        var shell = CreateShell(DateTimeOffset.UnixEpoch, allowIndexing: true);
        var context = new DefaultHttpContext();
        context.Request.Path = "/errors/404";

        var model = shell.Build(context, new PageMeta { Title = "x", Description = "d", Indexable = false });

        model.NoIndex.ShouldBeTrue();
        model.Canonical.ShouldBeNull();
        model.Alternates.ShouldBeEmpty();
    }

    [Fact]
    public void Shell_passes_the_google_tag_and_the_consent_answer_to_the_layout()
    {
        var shell = CreateShell(DateTimeOffset.UnixEpoch, allowIndexing: true, googleTagId: "GTM-TEST1");
        var context = new DefaultHttpContext();
        context.Request.Path = "/en-ca/";
        context.Request.Headers.Cookie = "consent=granted";

        var model = shell.Build(context, new PageMeta { Title = "x", Description = "d" });

        model.GoogleTagId.ShouldBe("GTM-TEST1");
        model.Consent.ShouldBe(Web.Analytics.ConsentChoice.Granted);
    }

    [Fact]
    public void Shell_has_no_google_tag_when_analytics_is_off()
    {
        var shell = CreateShell(DateTimeOffset.UnixEpoch, allowIndexing: true, googleTagId: "");
        var context = new DefaultHttpContext();
        context.Request.Path = "/en-ca/";

        shell.Build(context, new PageMeta { Title = "x", Description = "d" }).GoogleTagId.ShouldBeNull();
    }

    private static SiteShell CreateShell(DateTimeOffset now, bool allowIndexing, string? googleTagId = null)
    {
        var site = Microsoft.Extensions.Options.Options.Create(new SiteOptions { BaseUrl = "https://bowriverflooringdecor.ca", AllowIndexing = allowIndexing });
        var company = Microsoft.Extensions.Options.Options.Create(new Web.Company.CompanyOptions { Name = "Bow River Flooring & Decor" });
        var clock = Substitute.For<TimeProvider>();
        clock.GetUtcNow().Returns(now);
        var analytics = Microsoft.Extensions.Options.Options.Create(new Web.Analytics.AnalyticsOptions { GoogleTagId = googleTagId });
        return new SiteShell(new SiteUrls(site), company, site, analytics, clock);
    }
}
