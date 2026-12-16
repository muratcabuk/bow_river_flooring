using BowRiver.Web.Infrastructure;
using BowRiver.Web.Requests;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.RateLimiting;

namespace BowRiver.Web.Pages;

/// <summary>"Book a free measure" (spec 008). Posts are rate limited; reads are not.</summary>
[EnableRateLimiting(MeasureRequestRateLimit.Policy)]
public sealed partial class BookAMeasureModel(FormStamp stamp, IMeasureRequestSender sender, TimeProvider time, ILogger<BookAMeasureModel> logger) : PageModel
{
    /// <summary>Field keys in the order the form shows them, with the element each error links to.</summary>
    private static readonly (string Key, string TargetId)[] FieldOrder =
    [
        ("Input.Name", "Input_Name"),
        ("Input.Phone", "Input_Phone"),
        ("Input.Email", "Input_Email"),
        ("Input.ContactMethod", "contact-phone"),
        ("Input.Area", "Input_Area"),
        ("Input.Interests", "interest-0"),
        ("Input.Rooms", "Input_Rooms"),
        ("Input.CallTime", "Input_CallTime"),
        ("Input.Notes", "Input_Notes"),
    ];

    [BindProperty]
    public MeasureRequestInput Input { get; set; } = new();

    public bool Sent { get; private set; }

    /// <summary>The request was valid but could not be passed on; the form is shown again with a notice.</summary>
    public bool SendFailed { get; private set; }

    public void OnGet(bool sent = false)
    {
        Sent = sent;
        Input.Stamp = stamp.Create();
    }

    public async Task<IActionResult> OnPostAsync(CancellationToken cancellationToken)
    {
        // Likely bots get the same thank-you page as people, so the response teaches them nothing.
        if (!string.IsNullOrEmpty(Input.Website) || !stamp.IsHumanPaced(Input.Stamp))
        {
            return SentRedirect();
        }

        if (!ModelState.IsValid)
        {
            return Page();
        }

        try
        {
            await sender.SendAsync(Input.ToRequest(time.GetUtcNow()), cancellationToken);
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            // Never claim "sent" when nothing went out: the visitor keeps the input and gets the phone number.
            // The sender has already logged the cause with its stack trace.
            LogSendFailed(logger, exception.GetType().Name);
            SendFailed = true;
            return Page();
        }

        return SentRedirect();
    }

    public bool HasError(string key) => ModelState.TryGetValue(key, out var entry) && entry.Errors.Count > 0;

    /// <summary>Errors for the summary at the top, in form order, each linking to its field.</summary>
    public IReadOnlyList<(string TargetId, string Message)> SummaryErrors() =>
    [
        .. FieldOrder
            .Where(field => HasError(field.Key))
            .Select(field => (field.TargetId, ModelState[field.Key]!.Errors[0].ErrorMessage)),
    ];

    // Post/Redirect/Get: a refresh never sends the form twice, and no visitor details go in the URL.
    private LocalRedirectResult SentRedirect() => LocalRedirect(Url.SitePage("/BookAMeasure") + "?sent=true");

    [LoggerMessage(Level = LogLevel.Warning, Message = "A valid measure request could not be passed on ({ErrorType}); the visitor was asked to call.")]
    private static partial void LogSendFailed(ILogger logger, string errorType);
}
