using System.Globalization;
using BowRiver.Web.Catalog;
using BowRiver.Web.Work;
using Shouldly;

namespace BowRiver.Web.UnitTests.Work;

public sealed class SiteWorkTests
{
    public static TheoryData<string> Slugs => [.. SiteWork.Projects.Select(project => project.Slug)];

    private static WorkProject Get(string slug) => SiteWork.Projects.Single(project => project.Slug == slug);

    [Fact]
    public void Slugs_are_unique() =>
        SiteWork.Projects.Select(project => project.Slug).ShouldBeUnique();

    [Theory]
    [MemberData(nameof(Slugs))]
    public void Every_project_is_complete_and_points_at_real_catalog_materials(string slug)
    {
        var project = Get(slug);
        slug.ShouldMatch("^[a-z0-9]+(-[a-z0-9]+)*$");
        project.Description.Length.ShouldBeInRange(140, 160);
        project.Materials.ShouldNotBeEmpty();
        project.MaterialItems.Count.ShouldBe(project.Materials.Count);
        (project.AreaSqFt is not null || project.Steps is not null).ShouldBeTrue("a project needs an area or a step count");
        project.Story.ShouldNotBeEmpty();
        new[] { project.Hero }.Concat(project.More).ShouldAllBe(photo => photo.Alt.Length > 20 && photo.Width == 960);
        (project.Before is null).ShouldBe(project.After is null, "before and after come as a pair");
    }

    [Fact]
    public void Sample_projects_say_so_in_their_alt_text() =>
        SiteWork.Projects.Where(project => project.IsSample)
            .SelectMany(project => project.More.Append(project.Hero))
            .ShouldAllBe(photo => photo.Alt.StartsWith("Sample photo:", StringComparison.Ordinal));
}

public sealed class WorkQueryTests
{
    private sealed class FixedCatalog(params WorkProject[] projects) : IWorkCatalog
    {
        public IReadOnlyList<WorkProject> Projects { get; } = projects;
    }

    private static readonly WorkPhoto Photo = new("p", 960, 640, "A test photo of a finished floor.");

    private static WorkProject Project(string slug, string[] materials, int? area = 500, int? steps = null, int month = 10) => new(
        slug, "Title " + slug, new string('d', 150), "Bowness", "Rooms", materials, area, steps, "2 days",
        new DateOnly(2026, month, 1), new DateTimeOffset(2026, 12, month, 0, 0, 0, TimeSpan.Zero), ["Story."], Photo, []);

    [Fact]
    public void Summary_lists_floors_size_and_time_with_culture_numbers()
    {
        var canada = CultureInfo.GetCultureInfo("en-CA");
        Project("a", ["lvp-lvt", "baseboards"], area: 1150).Summary(canada).ShouldBe("LVP & LVT and Baseboards · 1,150 sq ft · 2 days");
        Project("b", ["carpet"], area: null, steps: 14).Summary(canada).ShouldBe("Carpet · 14 steps · 2 days");
        Project("c", ["carpet"]).CompletedIso.ShouldBe("2026-10");
    }

    [Fact]
    public void Filters_offer_only_materials_with_projects_in_catalog_order()
    {
        var catalog = new FixedCatalog(Project("a", ["carpet"]), Project("b", ["hardwood", "baseboards"]));
        catalog.FilterMaterials().Select(item => item.Anchor).ShouldBe(["hardwood", "baseboards", "carpet"]);
        catalog.WithMaterial("carpet").Select(p => p.Slug).ShouldBe(["a"]);
        catalog.InCategory(SiteCatalog.Flooring).Select(p => p.Slug).ShouldBe(["b"]);
        catalog.Find("b").ShouldNotBeNull();
        catalog.Find("B").ShouldBeNull();
    }

    [Fact]
    public void Sitemap_entries_follow_the_projects_and_vanish_without_them()
    {
        new FixedCatalog().PublicPages().ShouldBeEmpty();
        var pages = new FixedCatalog(Project("a", ["carpet"], month: 9), Project("b", ["tile"], month: 11)).PublicPages().ToList();
        pages.Select(page => page.PagePath).ShouldBe(["/our-work", "/our-work/a", "/our-work/b"]);
        pages[0].LastModified.ShouldBe(new DateTimeOffset(2026, 12, 11, 0, 0, 0, TimeSpan.Zero));
    }

    [Fact]
    public void Photos_give_the_shared_photo_shape_for_their_orientation()
    {
        new WorkPhoto("wide", 960, 640, "alt").ToPhoto().ShouldBe(new BowRiver.Web.ViewModels.Photo("work/wide", 1440, 960, "alt"));
        new WorkPhoto("tall", 960, 1120, "alt").ToPhoto().ShouldBe(new BowRiver.Web.ViewModels.Photo("work/tall", 960, 1120, "alt", Widths: "480 960"));
    }
}
