namespace BowRiver.Web.Theming;

public enum ThemePreference
{
    System,
    Light,
    Dark,
}

/// <summary>
/// Reads the theme cookie that site.js writes. It is a necessary cookie (no consent needed). The
/// server renders the choice into <c>&lt;html data-theme&gt;</c> so the wrong theme never flashes.
/// </summary>
public static class ThemeCookie
{
    public const string Name = "theme";

    public static ThemePreference Parse(string? value) => value switch
    {
        _ when string.Equals(value, "light", StringComparison.OrdinalIgnoreCase) => ThemePreference.Light,
        _ when string.Equals(value, "dark", StringComparison.OrdinalIgnoreCase) => ThemePreference.Dark,
        _ => ThemePreference.System,
    };

    /// <summary>The <c>data-theme</c> value, or null when CSS should follow the system setting.</summary>
    public static string? ToAttribute(ThemePreference preference) => preference switch
    {
        ThemePreference.Light => "light",
        ThemePreference.Dark => "dark",
        _ => null,
    };

    public static string ToValue(ThemePreference preference) => preference switch
    {
        ThemePreference.Light => "light",
        ThemePreference.Dark => "dark",
        _ => "system",
    };
}
