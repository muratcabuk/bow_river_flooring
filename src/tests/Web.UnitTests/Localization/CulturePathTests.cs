using BowRiver.Web.Localization;

namespace BowRiver.Web.UnitTests.Localization;

public sealed class CulturePathTests
{
    private static readonly SiteCulture English = CultureCatalog.CanadianEnglish;

    [Theory]
    [InlineData("/", "/en-ca/")]
    [InlineData("", "/en-ca/")]
    [InlineData("/flooring", "/en-ca/flooring")]
    [InlineData("flooring/carpet", "/en-ca/flooring/carpet")]
    [InlineData("/interior/", "/en-ca/interior")]
    public void Build_prefixes_the_culture_and_keeps_the_home_slash(string pagePath, string expected) =>
        CulturePath.Build(English, pagePath).ShouldBe(expected);

    [Theory]
    [InlineData("/en-ca/", "/")]
    [InlineData("/en-ca", "/")]
    [InlineData("/en-ca/flooring/carpet", "/flooring/carpet")]
    [InlineData("/EN-CA/flooring", "/flooring")]
    public void Split_finds_a_known_culture(string path, string expectedPagePath)
    {
        var (culture, pagePath) = CulturePath.Split(path);

        culture.ShouldBe(English);
        pagePath.ShouldBe(expectedPagePath);
    }

    [Theory]
    [InlineData("/errors/404")]
    [InlineData("/xx-yy/flooring")]
    [InlineData("/")]
    [InlineData(null)]
    public void Split_returns_no_culture_for_unprefixed_paths(string? path) =>
        CulturePath.Split(path).Culture.ShouldBeNull();

    [Theory]
    [InlineData("/en-ca/flooring", "en-ca")]
    [InlineData("/en-ca", "en-ca")]
    [InlineData("/", null)]
    [InlineData("", null)]
    public void FirstSegment_reads_the_first_path_segment(string path, string? expected) =>
        CulturePath.FirstSegment(path).ShouldBe(expected);
}
