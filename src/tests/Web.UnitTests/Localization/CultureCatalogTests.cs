using System.Globalization;
using System.Text.RegularExpressions;
using BowRiver.Web.Localization;

namespace BowRiver.Web.UnitTests.Localization;

public sealed partial class CultureCatalogTests
{
    [Fact]
    public void Canadian_English_is_the_default_and_uses_the_en_ca_prefix()
    {
        CultureCatalog.Default.Name.ShouldBe("en-CA");
        CultureCatalog.Default.UrlSegment.ShouldBe("en-ca");
        CultureCatalog.Default.Direction.ShouldBe("ltr");
        CultureCatalog.Default.OpenGraphLocale.ShouldBe("en_CA");
    }

    [Fact]
    public void Url_segments_are_ascii_slugs() =>
        CultureCatalog.All.ShouldAllBe(c => Slug().IsMatch(c.UrlSegment));

    [Theory]
    [InlineData("en-ca")]
    [InlineData("EN-CA")]
    public void FindBySegment_ignores_case(string segment) =>
        CultureCatalog.FindBySegment(segment).ShouldBe(CultureCatalog.CanadianEnglish);

    [Theory]
    [InlineData("ca-en")]
    [InlineData("")]
    [InlineData(null)]
    public void FindBySegment_rejects_unknown_segments(string? segment) =>
        CultureCatalog.FindBySegment(segment).ShouldBeNull();

    [Fact]
    public void Culture_info_uses_western_digits_and_the_gregorian_calendar()
    {
        var info = CultureCatalog.GetCultureInfo(CultureCatalog.Default);

        info.IsReadOnly.ShouldBeTrue();
        info.UseUserOverride.ShouldBeFalse();
        info.DateTimeFormat.Calendar.ShouldBeOfType<GregorianCalendar>();
        info.NumberFormat.DigitSubstitution.ShouldBe(DigitShapes.None);
        info.NumberFormat.NativeDigits.ShouldBe(["0", "1", "2", "3", "4", "5", "6", "7", "8", "9"]);
    }

    [GeneratedRegex("^[a-z0-9-]+$")]
    private static partial Regex Slug();
}
