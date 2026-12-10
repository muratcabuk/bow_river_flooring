using BowRiver.Web.Localization;

namespace BowRiver.Web.Infrastructure;

/// <summary>Culture facts about the current request, for views rendered before the layout.</summary>
public static class SiteRequest
{
    public static SiteCulture Culture(HttpContext httpContext)
    {
        ArgumentNullException.ThrowIfNull(httpContext);
        return CulturePath.Split(httpContext.Request.Path.Value).Culture ?? CultureCatalog.Default;
    }

    public static string HomePath(HttpContext httpContext) => CulturePath.Build(Culture(httpContext), "/");
}
