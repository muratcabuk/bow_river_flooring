using BowRiver.Web.Analytics;
using BowRiver.Web.Company;
using BowRiver.Web.Localization;
using BowRiver.Web.Seo;
using BowRiver.Web.Theming;
using Microsoft.Extensions.Options;

namespace BowRiver.Web.Infrastructure;

/// <summary>Everything the root layout needs for the current request, built in one place.</summary>
public sealed record SiteShellModel(
    SiteCulture Culture,
    ThemePreference Theme,
    string FullTitle,
    string Description,
    string? Canonical,
    IReadOnlyList<AlternateLink> Alternates,
    bool NoIndex,
    string OgImageUrl,
    string JsonLd,
    string PagePath,
    int Year,
    string? GoogleTagId,
    ConsentChoice Consent)
{
    public string HomePath => CulturePath.Build(Culture, "/");

    public string? ThemeAttribute => ThemeCookie.ToAttribute(Theme);
}

public sealed class SiteShell(
    SiteUrls urls,
    IOptions<CompanyOptions> company,
    IOptions<SiteOptions> site,
    IOptions<AnalyticsOptions> analytics,
    TimeProvider time)
{
    public CompanyOptions Company => company.Value;

    public SiteShellModel Build(HttpContext httpContext, PageMeta meta)
    {
        ArgumentNullException.ThrowIfNull(httpContext);
        ArgumentNullException.ThrowIfNull(meta);

        var (routeCulture, pagePath) = CulturePath.Split(httpContext.Request.Path.Value);
        var culture = routeCulture ?? CultureCatalog.Default;
        var indexable = meta.Indexable && routeCulture is not null;

        return new SiteShellModel(
            Culture: culture,
            Theme: ThemeCookie.Parse(httpContext.Request.Cookies[ThemeCookie.Name]),
            FullTitle: $"{meta.Title} | {company.Value.Name}",
            Description: meta.Description,
            Canonical: indexable ? urls.Page(culture, pagePath) : null,
            Alternates: indexable ? urls.Alternates(pagePath) : [],
            NoIndex: !indexable || !site.Value.AllowIndexing,
            OgImageUrl: urls.Asset(meta.OgImage),
            JsonLd: StructuredData.LocalBusiness(company.Value, urls, urls.Page(culture, "/")),
            PagePath: pagePath,
            // The footer year comes from the injected clock in UTC, never the host's local time.
            Year: time.GetUtcNow().Year,
            GoogleTagId: analytics.Value.IsEnabled ? analytics.Value.GoogleTagId : null,
            Consent: ConsentCookie.Parse(httpContext.Request.Cookies[ConsentCookie.Name]));
    }
}
