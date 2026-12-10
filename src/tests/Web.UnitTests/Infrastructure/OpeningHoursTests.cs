using System.Globalization;
using BowRiver.Web.Company;
using Shouldly;

namespace BowRiver.Web.UnitTests.Infrastructure;

public sealed class OpeningHoursTests
{
    private static readonly CultureInfo Canada = CultureInfo.GetCultureInfo("en-CA");

    // The time format comes from the culture data (ICU puts a narrow no-break space before "a.m."),
    // so the expected text is built the same way rather than typed in.
    private static string Span(int from, int to) =>
        $"{new TimeOnly(from, 0).ToString("t", Canada)} to {new TimeOnly(to, 0).ToString("t", Canada)}";

    private static OpeningHoursOptions Period(TimeOnly opens, TimeOnly closes, params DayOfWeek[] days) =>
        new() { Days = days, Opens = opens, Closes = closes };

    [Fact]
    public void Monday_to_Saturday_with_Sunday_closed()
    {
        var lines = OpeningHoursText.Describe(
            [Period(new(9, 0), new(17, 0), DayOfWeek.Monday, DayOfWeek.Tuesday, DayOfWeek.Wednesday, DayOfWeek.Thursday, DayOfWeek.Friday, DayOfWeek.Saturday)],
            Canada);

        lines.ShouldBe([new("Monday to Saturday", Span(9, 17)), new("Sunday", "Closed")]);
    }

    [Fact]
    public void Separate_periods_and_gaps_in_the_week()
    {
        var lines = OpeningHoursText.Describe(
            [
                Period(new(9, 0), new(17, 0), DayOfWeek.Monday, DayOfWeek.Tuesday, DayOfWeek.Thursday, DayOfWeek.Friday),
                Period(new(10, 0), new(14, 0), DayOfWeek.Saturday),
            ],
            Canada);

        lines.ShouldBe([
            new("Monday to Tuesday", Span(9, 17)),
            new("Thursday to Friday", Span(9, 17)),
            new("Saturday", Span(10, 14)),
            new("Wednesday", "Closed"),
            new("Sunday", "Closed"),
        ]);
    }

    [Fact]
    public void No_hours_means_every_day_closed() =>
        OpeningHoursText.Describe([], Canada).ShouldBe([new("Monday to Sunday", "Closed")]);
}
