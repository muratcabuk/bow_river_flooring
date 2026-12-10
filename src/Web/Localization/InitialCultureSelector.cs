using Microsoft.Net.Http.Headers;

namespace BowRiver.Web.Localization;

/// <summary>
/// Chooses the culture for a visitor arriving at the bare <c>/</c>: explicit choice (cookie), then the
/// browser's Accept-Language header, then <c>en-CA</c>. Culture-prefixed URLs never use this.
/// </summary>
public static class InitialCultureSelector
{
    public static SiteCulture Select(string? cookieValue, string? acceptLanguage)
    {
        if (CultureCatalog.FindByName(cookieValue) is { } chosen)
        {
            return chosen;
        }

        return FromAcceptLanguage(acceptLanguage) ?? CultureCatalog.Default;
    }

    private static SiteCulture? FromAcceptLanguage(string? header)
    {
        if (string.IsNullOrWhiteSpace(header)
            || !StringWithQualityHeaderValue.TryParseList(header.Split(','), out var values))
        {
            return null;
        }

        // OrderByDescending is stable, so equal weights keep the browser's order.
        var ranked = values
            .Where(v => v.Quality is null or > 0)
            .OrderByDescending(v => v.Quality ?? 1);

        foreach (var value in ranked)
        {
            var tag = value.Value.Value;
            if (string.IsNullOrEmpty(tag) || tag == "*")
            {
                continue;
            }

            if (CultureCatalog.FindByName(tag) is { } exact)
            {
                return exact;
            }

            // "en" or "en-GB" falls back to the first published culture with the same language.
            var language = tag.Split('-')[0];
            var sameLanguage = CultureCatalog.All.FirstOrDefault(c =>
                c.Name.StartsWith(language + "-", StringComparison.OrdinalIgnoreCase)
                || string.Equals(c.Name, language, StringComparison.OrdinalIgnoreCase));
            if (sameLanguage is not null)
            {
                return sameLanguage;
            }
        }

        return null;
    }
}
