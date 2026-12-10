namespace BowRiver.Web.Localization;

/// <summary>Logic behind the language switch endpoint: the cookie and the page to return to.</summary>
public static class CultureSwitch
{
    public const string CookieName = "culture";

    /// <summary>
    /// Returns the same page in the target culture. Anything that is not a local path falls back to
    /// the target culture's home page, so the endpoint cannot be used as an open redirect.
    /// </summary>
    public static string BuildReturnUrl(string? returnUrl, SiteCulture target)
    {
        var home = CulturePath.Build(target, "/");
        if (!IsLocalUrl(returnUrl))
        {
            return home;
        }

        var cut = returnUrl!.IndexOfAny(['?', '#']);
        var path = cut < 0 ? returnUrl : returnUrl[..cut];
        var suffix = cut < 0 ? string.Empty : returnUrl[cut..];

        var (culture, pagePath) = CulturePath.Split(path);
        return culture is null ? home : CulturePath.Build(target, pagePath) + suffix;
    }

    public static bool IsLocalUrl(string? url)
    {
        if (string.IsNullOrEmpty(url) || url[0] != '/')
        {
            return false;
        }

        if (url.Length > 1 && (url[1] == '/' || url[1] == '\\'))
        {
            return false;
        }

        return !url.Any(char.IsControl);
    }
}
