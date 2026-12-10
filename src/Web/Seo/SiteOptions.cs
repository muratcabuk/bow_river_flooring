using System.ComponentModel.DataAnnotations;

namespace BowRiver.Web.Seo;

public sealed class SiteOptions
{
    public const string Section = "Site";

    /// <summary>The primary domain from the company card. Canonical, hreflang and sitemap URLs use it.</summary>
    [Required, Url] public string BaseUrl { get; set; } = string.Empty;

    /// <summary>
    /// False until launch: pages carry <c>noindex</c> and robots.txt disallows crawling, so sample photos
    /// and unconfirmed claims are not indexed (spec 003).
    /// </summary>
    public bool AllowIndexing { get; set; }
}
