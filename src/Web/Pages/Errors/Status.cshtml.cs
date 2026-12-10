using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BowRiver.Web.Pages.Errors;

/// <summary>
/// Renders 404 and other error statuses inside the site layout. Reached by status code re-execution
/// or directly; either way the response keeps the error status, so search engines never index it.
/// </summary>
public sealed class StatusModel : PageModel
{
    public int Code { get; private set; }

    public bool IsNotFound => Code == StatusCodes.Status404NotFound;

    public void OnGet(int code)
    {
        Code = code is >= 400 and <= 599 ? code : StatusCodes.Status404NotFound;
        Response.StatusCode = Code;
    }
}
