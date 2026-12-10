using BowRiver.Web.Catalog;
using BowRiver.Web.Seo;

namespace BowRiver.Web.Work;

/// <summary>The projects shown in "Our work". A service, so tests can supply their own projects.</summary>
public interface IWorkCatalog
{
    /// <summary>Newest first.</summary>
    IReadOnlyList<WorkProject> Projects { get; }
}

/// <summary>The site's projects: the list in <see cref="SiteWork"/>.</summary>
public sealed class WorkCatalog : IWorkCatalog
{
    public IReadOnlyList<WorkProject> Projects { get; } = [.. SiteWork.Projects.OrderByDescending(project => project.CompletedOn)];
}

/// <summary>Lookups the gallery pages and the product pages share.</summary>
public static class WorkQueries
{
    public static bool HasProjects(this IWorkCatalog catalog) => catalog.Projects.Count > 0;

    public static WorkProject? Find(this IWorkCatalog catalog, string slug) =>
        catalog.Projects.FirstOrDefault(project => project.Slug.Equals(slug, StringComparison.Ordinal));

    public static IReadOnlyList<WorkProject> WithMaterial(this IWorkCatalog catalog, string anchor) =>
        [.. catalog.Projects.Where(project => project.Materials.Contains(anchor, StringComparer.Ordinal))];

    public static IReadOnlyList<WorkProject> InCategory(this IWorkCatalog catalog, CatalogCategory category) =>
        [.. catalog.Projects.Where(project => project.Materials.Any(anchor => category.Items.Any(item => item.Anchor.Equals(anchor, StringComparison.Ordinal))))];

    /// <summary>Filter choices: only materials that have at least one project, in catalog order.</summary>
    public static IReadOnlyList<CatalogItem> FilterMaterials(this IWorkCatalog catalog) =>
        [.. SiteCatalog.All.SelectMany(category => category.Items).Where(item => catalog.WithMaterial(item.Anchor).Count > 0)];

    /// <summary>Sitemap entries: the listing and every project, empty while there are no projects.</summary>
    public static IEnumerable<PublicPage> PublicPages(this IWorkCatalog catalog)
    {
        if (!catalog.HasProjects())
        {
            yield break;
        }

        yield return new PublicPage("/our-work", catalog.Projects.Max(project => project.PublishedAtUtc));
        foreach (var project in catalog.Projects)
        {
            yield return new PublicPage("/our-work/" + project.Slug, project.PublishedAtUtc);
        }
    }
}
