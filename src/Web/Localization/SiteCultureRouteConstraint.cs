namespace BowRiver.Web.Localization;

/// <summary>Matches only the URL segments of published cultures, so unknown prefixes return 404.</summary>
public sealed class SiteCultureRouteConstraint : IRouteConstraint
{
    public const string Name = "siteculture";

    public bool Match(HttpContext? httpContext, IRouter? route, string routeKey, RouteValueDictionary values, RouteDirection routeDirection)
    {
        ArgumentNullException.ThrowIfNull(values);
        return values.TryGetValue(routeKey, out var value)
               && CultureCatalog.FindBySegment(Convert.ToString(value, System.Globalization.CultureInfo.InvariantCulture)) is not null;
    }
}
