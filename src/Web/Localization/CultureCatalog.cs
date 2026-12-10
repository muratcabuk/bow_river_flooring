using System.Collections.Frozen;
using System.Globalization;

namespace BowRiver.Web.Localization;

/// <summary>
/// The cultures the site is published in. There is one today; every mechanism that uses this list
/// (routing, hreflang, sitemap, language selector) is written for several.
/// </summary>
public static class CultureCatalog
{
    public static readonly SiteCulture CanadianEnglish = new("en-ca", "en-CA", IsRightToLeft: false);

    public static IReadOnlyList<SiteCulture> All { get; } = [CanadianEnglish];

    public static SiteCulture Default => CanadianEnglish;

    private static readonly FrozenDictionary<string, CultureInfo> CultureInfos =
        All.ToFrozenDictionary(c => c.Name, Build, StringComparer.OrdinalIgnoreCase);

    public static SiteCulture? FindBySegment(string? segment) =>
        string.IsNullOrEmpty(segment)
            ? null
            : All.FirstOrDefault(c => string.Equals(c.UrlSegment, segment, StringComparison.OrdinalIgnoreCase));

    public static SiteCulture? FindByName(string? name) =>
        string.IsNullOrEmpty(name)
            ? null
            : All.FirstOrDefault(c => string.Equals(c.Name, name, StringComparison.OrdinalIgnoreCase));

    public static CultureInfo GetCultureInfo(SiteCulture culture) => CultureInfos[culture.Name];

    // Western digits and the Gregorian calendar are set explicitly, so formatting never depends on
    // the host's ICU data or user overrides.
    private static CultureInfo Build(SiteCulture culture)
    {
        var info = new CultureInfo(culture.Name, useUserOverride: false);
        info.DateTimeFormat.Calendar = new GregorianCalendar(GregorianCalendarTypes.Localized);
        info.NumberFormat.DigitSubstitution = DigitShapes.None;
        info.NumberFormat.NativeDigits = ["0", "1", "2", "3", "4", "5", "6", "7", "8", "9"];
        return CultureInfo.ReadOnly(info);
    }
}
