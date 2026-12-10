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
}
