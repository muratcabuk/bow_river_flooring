namespace BowRiver.Web.Localization;

/// <summary>Builds and splits culture-prefixed paths such as <c>/en-ca/flooring</c>.</summary>
public static class CulturePath
{
    /// <summary>Returns the public path of a page in a culture. The home page keeps its trailing slash.</summary>
    /// <param name="pagePath">The path without the culture, for example <c>/</c> or <c>/flooring</c>.</param>
    public static string Build(SiteCulture culture, string pagePath)
    {
        var normalised = NormalisePagePath(pagePath);
        return normalised == "/" ? $"/{culture.UrlSegment}/" : $"/{culture.UrlSegment}{normalised}";
    }

    /// <summary>Splits a request path into its culture (if the first segment names one) and the page path.</summary>
    public static (SiteCulture? Culture, string PagePath) Split(string? path)
    {
        if (string.IsNullOrEmpty(path) || path[0] != '/')
        {
            return (null, "/");
        }

        var end = path.IndexOf('/', 1);
        var first = end < 0 ? path[1..] : path[1..end];
        var culture = CultureCatalog.FindBySegment(first);
        if (culture is null)
        {
            return (null, NormalisePagePath(path));
        }

        return (culture, NormalisePagePath(end < 0 ? "/" : path[end..]));
    }

    /// <summary>Returns the first path segment, or null for the root.</summary>
    public static string? FirstSegment(string? path)
    {
        if (string.IsNullOrEmpty(path) || path.Length < 2 || path[0] != '/')
        {
            return null;
        }

        var end = path.IndexOf('/', 1);
        return end < 0 ? path[1..] : path[1..end];
    }

    private static string NormalisePagePath(string pagePath)
    {
        if (string.IsNullOrEmpty(pagePath) || pagePath == "/")
        {
            return "/";
        }

        var withSlash = pagePath[0] == '/' ? pagePath : "/" + pagePath;
        var trimmed = withSlash.TrimEnd('/');
        return trimmed.Length == 0 ? "/" : trimmed;
    }
}
