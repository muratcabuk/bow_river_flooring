using System.Globalization;
using BowRiver.Web.Catalog;
using BowRiver.Web.ViewModels;

namespace BowRiver.Web.Work;

/// <summary>A project photo under <c>wwwroot/img/photos/work/</c>, stored at 480, 960 and (for landscape) 1440 px.</summary>
/// <param name="Name">File stem inside the work folder, for example <c>tuscany-basement-1</c>.</param>
/// <param name="Width">Width of the 960 px file.</param>
/// <param name="Height">Height of the 960 px file.</param>
public sealed record WorkPhoto(string Name, int Width, int Height, string Alt)
{
    public bool IsLandscape => Width >= Height;

    /// <summary>The same photo in the shape the shared partials take, using its largest file as <c>src</c>.</summary>
    public Photo ToPhoto() => IsLandscape
        ? new Photo("work/" + Name, 1440, Height * 1440 / Width, Alt)
        : new Photo("work/" + Name, 960, Height, Alt, Widths: "480 960");
}

/// <summary>One finished job in the "Our work" gallery (spec 010).</summary>
/// <param name="Slug">URL slug: ASCII <c>a-z</c>, <c>0-9</c> and <c>-</c>.</param>
/// <param name="Description">Meta description, 140 to 160 characters.</param>
/// <param name="Materials">Catalog anchors of the materials used, for example <c>lvp-lvt</c>.</param>
/// <param name="AreaSqFt">Floor area in square feet, when the job is measured by area.</param>
/// <param name="Steps">Number of steps, when the job is a staircase.</param>
/// <param name="CompletedOn">The month the job was finished (the day is ignored).</param>
/// <param name="Story">A few short plain-text paragraphs.</param>
/// <param name="Before">A photo taken before the job, from the same angle as <paramref name="After"/>.</param>
/// <param name="IsSample">Placeholder content for review; shown with a visible "Sample project" label.</param>
public sealed record WorkProject(
    string Slug,
    string Title,
    string Description,
    string Neighbourhood,
    string Rooms,
    IReadOnlyList<string> Materials,
    int? AreaSqFt,
    int? Steps,
    string Duration,
    DateOnly CompletedOn,
    DateTimeOffset PublishedAtUtc,
    IReadOnlyList<string> Story,
    WorkPhoto Hero,
    IReadOnlyList<WorkPhoto> More,
    WorkPhoto? Before = null,
    WorkPhoto? After = null,
    bool IsSample = false)
{
    public bool HasBeforeAfter => Before is not null && After is not null;

    /// <summary>The catalog items for <see cref="Materials"/>, in the order given.</summary>
    public IReadOnlyList<CatalogItem> MaterialItems =>
    [
        .. Materials.Select(anchor => SiteCatalog.All.SelectMany(category => category.Items)
            .Single(item => item.Anchor.Equals(anchor, StringComparison.Ordinal))),
    ];

    /// <summary>"Hardwood · 820 sq ft · 3 days", with numbers in the page culture.</summary>
    public string Summary(CultureInfo culture)
    {
        ArgumentNullException.ThrowIfNull(culture);
        var parts = new List<string> { string.Join(" and ", MaterialItems.Select(item => item.TileName)) };
        if (AreaSqFt is { } area)
        {
            parts.Add(area.ToString("N0", culture) + " sq ft");
        }

        if (Steps is { } steps)
        {
            parts.Add(steps.ToString("N0", culture) + " steps");
        }

        parts.Add(Duration);
        return string.Join(" · ", parts);
    }

    /// <summary>The month of completion, for example "October 2026", in the culture's own year-month pattern.</summary>
    public string CompletedLabel(CultureInfo culture) => CompletedOn.ToString("Y", culture);

    /// <summary>Machine-readable month for <c>&lt;time datetime&gt;</c>.</summary>
    public string CompletedIso => CompletedOn.ToString("yyyy-MM", CultureInfo.InvariantCulture);
}
