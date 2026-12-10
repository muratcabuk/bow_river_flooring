using BowRiver.Web.Catalog;
using BowRiver.Web.Work;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BowRiver.Web.Pages.OurWork;

/// <summary>The "Our work" listing (spec 010). It exists only while there are projects to show.</summary>
public sealed class IndexModel(IWorkCatalog work) : PageModel
{
    public IReadOnlyList<WorkProject> Projects { get; private set; } = [];

    public IReadOnlyList<CatalogItem> Filters { get; private set; } = [];

    public string? Material { get; private set; }

    public bool HasSamples => Projects.Any(project => project.IsSample);

    public IActionResult OnGet(string? material)
    {
        Filters = work.FilterMaterials();
        if (!work.HasProjects() || (material is not null && !Filters.Any(item => item.Anchor.Equals(material, StringComparison.Ordinal))))
        {
            return NotFound();
        }

        Material = material;
        Projects = material is null ? work.Projects : work.WithMaterial(material);
        return Page();
    }
}
