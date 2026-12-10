using Microsoft.AspNetCore.Localization;

namespace BowRiver.Web.Localization;

/// <summary>
/// Takes the request culture from the first URL segment (<c>/en-ca/...</c>). Headers and cookies are
/// never consulted for a prefixed URL; unprefixed requests (errors, health) use the default culture.
/// </summary>
public sealed class RouteSegmentCultureProvider : RequestCultureProvider
{
    public override Task<ProviderCultureResult?> DetermineProviderCultureResult(HttpContext httpContext)
    {
        ArgumentNullException.ThrowIfNull(httpContext);
        var culture = CultureCatalog.FindBySegment(CulturePath.FirstSegment(httpContext.Request.Path.Value))
                      ?? CultureCatalog.Default;
        return Task.FromResult<ProviderCultureResult?>(new ProviderCultureResult(culture.Name));
    }
}
