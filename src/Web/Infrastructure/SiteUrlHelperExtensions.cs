using Microsoft.AspNetCore.Mvc;

namespace BowRiver.Web.Infrastructure;

public static class SiteUrlHelperExtensions
{
    /// <summary>
    /// Link to a Razor page in the current request's culture. Endpoint routing does not reuse the
    /// ambient culture value when linking to a different page, so it is passed explicitly here.
    /// </summary>
    public static string SitePage(this IUrlHelper url, string pageName, string? fragment = null)
    {
        ArgumentNullException.ThrowIfNull(url);
        var culture = SiteRequest.Culture(url.ActionContext.HttpContext);
        return url.Page(pageName, pageHandler: null, values: new { culture = culture.UrlSegment }, protocol: null, host: null, fragment: fragment)
               ?? throw new InvalidOperationException($"No route found for page '{pageName}'.");
    }

    /// <summary>Link to one project in "Our work", in the current request's culture.</summary>
    public static string ProjectPage(this IUrlHelper url, string slug)
    {
        ArgumentNullException.ThrowIfNull(url);
        var culture = SiteRequest.Culture(url.ActionContext.HttpContext);
        return url.Page("/OurWork/Project", pageHandler: null, values: new { culture = culture.UrlSegment, slug }, protocol: null, host: null)
               ?? throw new InvalidOperationException($"No route found for project '{slug}'.");
    }

    /// <summary>The "Our work" listing, optionally filtered to one catalog material.</summary>
    public static string WorkListing(this IUrlHelper url, string? material = null) =>
        url.SitePage("/OurWork/Index") + (material is null ? "" : "?material=" + Uri.EscapeDataString(material));
}
