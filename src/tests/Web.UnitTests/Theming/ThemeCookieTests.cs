using BowRiver.Web.Theming;

namespace BowRiver.Web.UnitTests.Theming;

public sealed class ThemeCookieTests
{
    [Theory]
    [InlineData("light", ThemePreference.Light)]
    [InlineData("DARK", ThemePreference.Dark)]
    [InlineData("system", ThemePreference.System)]
    [InlineData(null, ThemePreference.System)]
    [InlineData("<script>", ThemePreference.System)]
    public void Parse_accepts_only_known_values(string? value, ThemePreference expected) =>
        ThemeCookie.Parse(value).ShouldBe(expected);

    [Theory]
    [InlineData(ThemePreference.Light, "light")]
    [InlineData(ThemePreference.Dark, "dark")]
    [InlineData(ThemePreference.System, null)]
    public void ToAttribute_is_empty_when_following_the_system(ThemePreference preference, string? expected) =>
        ThemeCookie.ToAttribute(preference).ShouldBe(expected);
}
