using System.ComponentModel.DataAnnotations;

namespace BowRiver.Web.Requests;

/// <summary>The form as posted. Validation messages are shown next to the fields and in the summary.</summary>
public sealed class MeasureRequestInput
{
    [Required(ErrorMessage = "Enter your name.")]
    [StringLength(100, ErrorMessage = "Keep your name under 100 characters.")]
    [Display(Name = "Name")]
    public string? Name { get; set; }

    [StringLength(30, ErrorMessage = "Enter a phone number like 403 555 0100.")]
    [CrossField]
    [Display(Name = "Phone")]
    public string? Phone { get; set; }

    [EmailAddress(ErrorMessage = "Enter an email address like name@example.com.")]
    [StringLength(254, ErrorMessage = "Keep the email address under 254 characters.")]
    [CrossField]
    [Display(Name = "Email")]
    public string? Email { get; set; }

    [Required(ErrorMessage = "Choose how we should reach you.")]
    [CrossField]
    [Display(Name = "Best way to reach you")]
    public ContactMethod? ContactMethod { get; set; }

    [Required(ErrorMessage = "Enter your neighbourhood or postal code.")]
    [StringLength(60, ErrorMessage = "Keep this under 60 characters.")]
    [Display(Name = "Neighbourhood or postal code")]
    public string? Area { get; set; }

    [CrossField]
    [Display(Name = "What are you thinking about?")]
    public List<string> Interests { get; set; } = [];

    [StringLength(200, ErrorMessage = "Keep this under 200 characters.")]
    [Display(Name = "Rooms or stairs")]
    public string? Rooms { get; set; }

    [CrossField]
    [Display(Name = "Best time to call")]
    public CallTime CallTime { get; set; } = CallTime.Any;

    [StringLength(1000, ErrorMessage = "Keep your notes under 1,000 characters.")]
    [Display(Name = "Notes")]
    public string? Notes { get; set; }

    /// <summary>Honeypot: hidden from people, often filled in by bots.</summary>
    public string? Website { get; set; }

    /// <summary>Protected render time, used to spot forms sent too fast to be typed.</summary>
    public string? Stamp { get; set; }

    /// <summary>
    /// Rules that look at more than one field. They run as property validators (see
    /// <see cref="CrossFieldAttribute"/>), because MVC skips object-level validation while any
    /// property is invalid, and the visitor should see every problem at once.
    /// </summary>
    public string? CrossFieldError(string field)
    {
        var hasPhone = !string.IsNullOrWhiteSpace(Phone);
        var hasEmail = !string.IsNullOrWhiteSpace(Email);

        return field switch
        {
            nameof(Phone) when !hasPhone && !hasEmail => "Enter a phone number or an email address.",
            nameof(Phone) when hasPhone && !CanadianPhone.IsValid(Phone) => "Enter a phone number like 403 555 0100.",
            nameof(Phone) when ContactMethod is Requests.ContactMethod.Phone or Requests.ContactMethod.Text && !hasPhone && hasEmail
                => "Enter a phone number, or choose email.",
            nameof(Email) when ContactMethod is Requests.ContactMethod.Email && !hasEmail && hasPhone
                => "Enter an email address, or choose a call or text.",
            nameof(ContactMethod) when ContactMethod is { } method && !Enum.IsDefined(method) => "Choose how we should reach you.",
            nameof(Interests) when Interests.Count == 0 => "Choose at least one, or \"Not sure yet\".",
            nameof(Interests) when !Interests.All(MeasureInterests.IsKnown) => "Choose from the list.",
            nameof(CallTime) when !Enum.IsDefined(CallTime) => "Choose a time from the list.",
            _ => null,
        };
    }

    /// <summary>Builds the request to send. Call only after validation passed.</summary>
    public MeasureRequest ToRequest(DateTimeOffset requestedAtUtc) => new(
        Name!.Trim(),
        string.IsNullOrWhiteSpace(Phone) ? null : Phone.Trim(),
        string.IsNullOrWhiteSpace(Email) ? null : Email.Trim(),
        ContactMethod!.Value,
        Area!.Trim(),
        MeasureInterests.LabelsFor(Interests),
        string.IsNullOrWhiteSpace(Rooms) ? null : Rooms.Trim(),
        CallTime,
        string.IsNullOrWhiteSpace(Notes) ? null : Notes.Trim(),
        requestedAtUtc);
}
