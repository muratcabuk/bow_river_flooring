using BowRiver.Web.Localization;
using Microsoft.Extensions.Options;

namespace BowRiver.Web.Seo;

public sealed record AlternateLink(string HrefLang, string Href);

/// <summary>Absolute URLs on the primary domain, independent of the host the request arrived on.</summary>
public sealed class SiteUrls(IOptions<SiteOptions> options)
{
    private readonly string _base = options.Value.BaseUrl.TrimEnd('/');

    public string BaseUrl => _base;

    public string Page(SiteCulture culture, string pagePath) => _base + CulturePath.Build(culture, pagePath);

    public string Asset(string path) => _base + (path.StartsWith('/') ? path : "/" + path);

    /// <summary>One link per published culture plus <c>x-default</c>, which points at the default culture.</summary>
    public IReadOnlyList<AlternateLink> Alternates(string pagePath)
    {
        var links = CultureCatalog.All.Select(c => new AlternateLink(c.Name, Page(c, pagePath))).ToList();
        links.Add(new AlternateLink("x-default", Page(CultureCatalog.Default, pagePath)));
        return links;
    }
}
