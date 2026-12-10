using System.Globalization;

namespace BowRiver.Web.Company;

/// <summary>One opening period, for example Monday to Saturday 09:00 to 17:00 (local showroom time).</summary>
public sealed class OpeningHoursOptions
{
    public IReadOnlyList<DayOfWeek> Days { get; set; } = [];

    public TimeOnly Opens { get; set; }

    public TimeOnly Closes { get; set; }
}

/// <summary>One line of the hours as shown on the page, for example "Monday to Saturday" and "9:00 a.m. to 5:00 p.m.".</summary>
public sealed record OpeningHoursLine(string Days, string Hours);

/// <summary>Turns the configured hours into display lines, formatted with the page culture.</summary>
public static class OpeningHoursText
{
    // Weeks are listed from Monday, as Canadian business hours usually are.
    private static readonly DayOfWeek[] Week =
        [DayOfWeek.Monday, DayOfWeek.Tuesday, DayOfWeek.Wednesday, DayOfWeek.Thursday, DayOfWeek.Friday, DayOfWeek.Saturday, DayOfWeek.Sunday];

    public static IReadOnlyList<OpeningHoursLine> Describe(IReadOnlyList<OpeningHoursOptions> hours, CultureInfo culture)
    {
        ArgumentNullException.ThrowIfNull(hours);
        ArgumentNullException.ThrowIfNull(culture);

        var lines = new List<OpeningHoursLine>();
        foreach (var period in hours.Where(period => period.Days.Count > 0))
        {
            var text = $"{period.Opens.ToString("t", culture)} to {period.Closes.ToString("t", culture)}";
            lines.AddRange(DayRanges(period.Days, culture).Select(days => new OpeningHoursLine(days, text)));
        }

        var open = hours.SelectMany(period => period.Days).ToHashSet();
        lines.AddRange(DayRanges([.. Week.Where(day => !open.Contains(day))], culture).Select(days => new OpeningHoursLine(days, "Closed")));
        return lines;
    }

    /// <summary>Groups days that follow each other in the week: Monday, Tuesday, Wednesday → "Monday to Wednesday".</summary>
    private static IEnumerable<string> DayRanges(IReadOnlyCollection<DayOfWeek> days, CultureInfo culture)
    {
        var ordered = Week.Where(days.Contains).ToList();
        var start = 0;
        for (var i = 1; i <= ordered.Count; i++)
        {
            if (i < ordered.Count && Array.IndexOf(Week, ordered[i]) == Array.IndexOf(Week, ordered[i - 1]) + 1)
            {
                continue;
            }

            var first = culture.DateTimeFormat.GetDayName(ordered[start]);
            var last = culture.DateTimeFormat.GetDayName(ordered[i - 1]);
            yield return start == i - 1 ? first : $"{first} to {last}";
            start = i;
        }
    }
}
