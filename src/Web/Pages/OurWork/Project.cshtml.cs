using BowRiver.Web.Work;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BowRiver.Web.Pages.OurWork;

/// <summary>One project in "Our work" (spec 010).</summary>
public sealed class ProjectModel(IWorkCatalog work) : PageModel
{
    public WorkProject Project { get; private set; } = default!;

    public WorkProject? Newer { get; private set; }

    public WorkProject? Older { get; private set; }

    public IActionResult OnGet(string slug)
    {
        if (work.Find(slug) is not { } project)
        {
            return NotFound();
        }

        Project = project;
        var index = work.Projects.ToList().IndexOf(project);
        Newer = index > 0 ? work.Projects[index - 1] : null;
        Older = index < work.Projects.Count - 1 ? work.Projects[index + 1] : null;
        return Page();
    }
}
