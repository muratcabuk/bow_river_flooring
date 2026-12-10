using System.Globalization;
using System.Xml;
using System.Xml.Linq;
using BowRiver.Web.Localization;

namespace BowRiver.Web.Seo;

/// <summary>A public, indexable page: its path without the culture and when its content last changed (UTC).</summary>
public sealed record PublicPage(string PagePath, DateTimeOffset LastModified);

public static class Sitemap
{
    private static readonly XNamespace Ns = "http://www.sitemaps.org/schemas/sitemap/0.9";
    private static readonly XNamespace Xhtml = "http://www.w3.org/1999/xhtml";

    /// <summary>One <c>url</c> per page and culture, each listing every language version as alternates.</summary>
    public static string Build(IEnumerable<PublicPage> pages, SiteUrls urls)
    {
        ArgumentNullException.ThrowIfNull(pages);
        ArgumentNullException.ThrowIfNull(urls);

        var set = new XElement(Ns + "urlset", new XAttribute(XNamespace.Xmlns + "xhtml", Xhtml));
        foreach (var page in pages)
        {
            var alternates = urls.Alternates(page.PagePath);
            foreach (var culture in CultureCatalog.All)
            {
                var url = new XElement(Ns + "url",
                    new XElement(Ns + "loc", urls.Page(culture, page.PagePath)),
                    new XElement(Ns + "lastmod", FormatLastModified(page.LastModified)));
                foreach (var alternate in alternates)
                {
                    url.Add(new XElement(Xhtml + "link",
                        new XAttribute("rel", "alternate"),
                        new XAttribute("hreflang", alternate.HrefLang),
                        new XAttribute("href", alternate.Href)));
                }

                set.Add(url);
            }
        }

        var document = new XDocument(new XDeclaration("1.0", "utf-8", null), set);
        using var writer = new Utf8StringWriter();
        using (var xml = XmlWriter.Create(writer, new XmlWriterSettings { Indent = true, Encoding = writer.Encoding }))
        {
            document.Save(xml);
        }

        return writer.ToString();
    }

    /// <summary>W3C datetime in UTC, for example <c>2026-12-09T00:00:00Z</c>.</summary>
    public static string FormatLastModified(DateTimeOffset value) =>
        value.ToUniversalTime().ToString("yyyy-MM-dd'T'HH:mm:ss'Z'", CultureInfo.InvariantCulture);

    private sealed class Utf8StringWriter : StringWriter
    {
        public Utf8StringWriter() : base(CultureInfo.InvariantCulture)
        {
        }

        public override System.Text.Encoding Encoding => new System.Text.UTF8Encoding(false);
    }
}

public static class Robots
{
    public static string Build(bool allowIndexing, SiteUrls urls)
    {
        ArgumentNullException.ThrowIfNull(urls);
        return allowIndexing
            ? $"User-agent: *\nAllow: /\n\nSitemap: {urls.Asset("sitemap.xml")}\n"
            : "User-agent: *\nDisallow: /\n";
    }
}
