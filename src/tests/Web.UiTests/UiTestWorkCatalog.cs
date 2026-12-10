using BowRiver.Web.Work;

namespace BowRiver.Web.UiTests;

/// <summary>The site's projects plus one test project that has a before and after pair.</summary>
public sealed class UiTestWorkCatalog : IWorkCatalog
{
    public const string BeforeAfterSlug = "ui-test-before-after";

    private static readonly WorkPhoto Photo = new("tuscany-basement-1", 960, 640, "A test photo of a finished basement floor.");

    public IReadOnlyList<WorkProject> Projects { get; } =
    [
        new(BeforeAfterSlug, "Test project with before and after photos", new string('d', 150), "Bowness", "Basement", ["vinyl"],
            500, null, "2 days", new DateOnly(2026, 12, 1), new DateTimeOffset(2026, 12, 10, 0, 0, 0, TimeSpan.Zero), ["What we did."],
            Photo, [], Before: Photo with { Alt = "Before: the basement floor." }, After: Photo with { Alt = "After: the basement floor." }),
        .. new WorkCatalog().Projects,
    ];
}
