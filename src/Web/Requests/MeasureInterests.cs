using BowRiver.Web.Catalog;

namespace BowRiver.Web.Requests;

/// <summary>The checkbox choices on the form: every catalog material plus "Not sure yet".</summary>
public static class MeasureInterests
{
    public const string NotSure = "not-sure";

    public sealed record Choice(string Value, string Label, string Group);

    public static IReadOnlyList<Choice> All { get; } =
    [
        .. SiteCatalog.All.SelectMany(category => category.Items.Select(item => new Choice(item.Anchor, item.TileName, category.Name))),
        new(NotSure, "Not sure yet", ""),
    ];

    public static bool IsKnown(string value) => All.Any(choice => choice.Value.Equals(value, StringComparison.Ordinal));

    /// <summary>Labels for the picked values, in the order the form shows them.</summary>
    public static IReadOnlyList<string> LabelsFor(IEnumerable<string> values)
    {
        var picked = values.ToHashSet(StringComparer.Ordinal);
        return [.. All.Where(choice => picked.Contains(choice.Value)).Select(choice => choice.Label)];
    }
}
