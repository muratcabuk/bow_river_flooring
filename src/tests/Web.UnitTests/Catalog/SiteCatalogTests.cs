using System.Text.RegularExpressions;
using BowRiver.Web.Catalog;

namespace BowRiver.Web.UnitTests.Catalog;

public sealed partial class SiteCatalogTests
{
    [Fact]
    public void Anchors_are_ascii_slugs_and_unique_per_category()
    {
        foreach (var category in SiteCatalog.All)
        {
            category.Items.ShouldAllBe(i => Slug().IsMatch(i.Anchor));
            category.Items.Select(i => i.Anchor).ShouldBeUnique();
        }
    }

    [Fact]
    public void Public_page_paths_are_ascii_and_unique()
    {
        PublicPages.All.ShouldAllBe(p => Path().IsMatch(p.PagePath));
        PublicPages.All.Select(p => p.PagePath).ShouldBeUnique();
        PublicPages.All.ShouldAllBe(p => p.LastModified.Offset == TimeSpan.Zero);
    }

    [GeneratedRegex("^[a-z0-9-]+$")]
    private static partial Regex Slug();

    [GeneratedRegex("^/([a-z0-9-]+(/[a-z0-9-]+)*)?$")]
    private static partial Regex Path();
}
