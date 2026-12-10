using BowRiver.Web.Localization;

namespace BowRiver.Web.UnitTests.Localization;

public sealed class InitialCultureSelectorTests
{
    [Fact]
    public void Cookie_choice_wins_over_the_header() =>
        InitialCultureSelector.Select("en-CA", "fr-FR").ShouldBe(CultureCatalog.CanadianEnglish);

    [Theory]
    [InlineData("en-CA")]
    [InlineData("en-GB,en;q=0.9")]
    [InlineData("fr-CA, en;q=0.8")]
    [InlineData("EN")]
    public void Header_matches_exactly_or_by_language(string header) =>
        InitialCultureSelector.Select(null, header).ShouldBe(CultureCatalog.CanadianEnglish);

    [Theory]
    [InlineData(null, null)]
    [InlineData("xx-XX", "")]
    [InlineData("not a culture", "de-DE,tr;q=0.5")]
    [InlineData(null, "*")]
    [InlineData(null, "en;q=0")]
    [InlineData(null, ";;;garbage")]
    public void Anything_else_falls_back_to_the_default(string? cookie, string? header) =>
        InitialCultureSelector.Select(cookie, header).ShouldBe(CultureCatalog.Default);
}
