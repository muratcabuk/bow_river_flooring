using Microsoft.Extensions.Primitives;

namespace BowRiver.Web.Infrastructure;

/// <summary>
/// Fingerprinted URLs (<c>?v=</c> from asp-append-version) never change content, so they are cached for
/// a year. Unversioned files (fonts referenced from CSS, favicons) get a shorter lifetime.
/// </summary>
public static class StaticFileCaching
{
    public const string Versioned = "public, max-age=31536000, immutable";
    public const string Unversioned = "public, max-age=604800";

    public static string CacheControlFor(IQueryCollection query)
    {
        ArgumentNullException.ThrowIfNull(query);
        return query.TryGetValue("v", out var version) && !StringValues.IsNullOrEmpty(version) ? Versioned : Unversioned;
    }
}
