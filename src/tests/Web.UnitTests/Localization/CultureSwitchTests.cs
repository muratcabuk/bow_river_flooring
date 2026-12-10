using BowRiver.Web.Localization;

namespace BowRiver.Web.UnitTests.Localization;

public sealed class CultureSwitchTests
{
    private static readonly SiteCulture English = CultureCatalog.CanadianEnglish;

    [Theory]
    [InlineData("/en-ca/flooring/carpet", "/en-ca/flooring/carpet")]
    [InlineData("/en-ca/flooring?x=1#stairs", "/en-ca/flooring?x=1#stairs")]
    [InlineData("/en-ca/", "/en-ca/")]
    public void Returns_to_the_same_page_in_the_target_culture(string returnUrl, string expected) =>
        CultureSwitch.BuildReturnUrl(returnUrl, English).ShouldBe(expected);

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("https://evil.example/")]
    [InlineData("//evil.example/")]
    [InlineData("/\\evil.example/")]
    [InlineData("flooring")]
    [InlineData("/errors/404")]
    public void Falls_back_to_the_home_page_for_non_local_or_unprefixed_urls(string? returnUrl) =>
        CultureSwitch.BuildReturnUrl(returnUrl, English).ShouldBe("/en-ca/");

    [Theory]
    [InlineData("/en-ca/", true)]
    [InlineData("/", true)]
    [InlineData("//host", false)]
    [InlineData("/\\host", false)]
    [InlineData("/en-ca/\r\nLocation: x", false)]
    [InlineData("http://host", false)]
    public void IsLocalUrl_accepts_only_rooted_local_paths(string url, bool expected) =>
        CultureSwitch.IsLocalUrl(url).ShouldBe(expected);
}
