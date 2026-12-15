using System.Globalization;
using System.Text;
using BowRiver.Web.Localization;
using MimeKit;

namespace BowRiver.Web.Requests;

/// <summary>Builds the email the company receives for a measure request (spec 012).</summary>
public static class MeasureRequestEmail
{
    /// <param name="timeZone">IANA id of the showroom's time zone; the request time is shown in it, with UTC next to it.</param>
    public static MimeMessage Build(MeasureRequest request, SmtpOptions smtp, string companyName, string timeZone)
    {
        ArgumentNullException.ThrowIfNull(request);
        ArgumentNullException.ThrowIfNull(smtp);

        var message = new MimeMessage();
        message.From.Add(new MailboxAddress(companyName + " website", smtp.From));
        message.To.Add(MailboxAddress.Parse(smtp.To));

        // "Reply" in the mailbox goes straight to the visitor when they gave an email address.
        if (!string.IsNullOrWhiteSpace(request.Email))
        {
            message.ReplyTo.Add(new MailboxAddress(OneLine(request.Name), request.Email));
        }

        message.Subject = $"Measure request: {OneLine(request.Name)}, {OneLine(request.Area)}";
        message.Body = new TextPart("plain") { Text = Body(request, timeZone) };
        return message;
    }

    internal static string Body(MeasureRequest request, string timeZone)
    {
        var culture = CultureCatalog.GetCultureInfo(CultureCatalog.Default);
        var local = TimeZoneInfo.ConvertTime(request.RequestedAtUtc, TimeZoneInfo.FindSystemTimeZoneById(timeZone));

        var body = new StringBuilder();
        void Line(string label, string? value)
        {
            if (!string.IsNullOrWhiteSpace(value))
            {
                body.Append(label).Append(": ").AppendLine(value.Trim());
            }
        }

        body.AppendLine("A new request from the \"Book a free measure\" form.").AppendLine();
        Line("Name", request.Name);
        Line("Phone", request.Phone);
        Line("Email", request.Email);
        Line("Contact by", ContactMethodText(request.ContactMethod));
        Line("Best time to call", CallTimeText(request.CallTime));
        Line("Neighbourhood or postal code", request.Area);
        Line("Interested in", string.Join(", ", request.Interests));
        Line("Rooms or stairs", request.Rooms);
        Line(
            "Sent",
            string.Create(culture, $"{local.ToString("f", culture)} ({timeZone}), {request.RequestedAtUtc.UtcDateTime.ToString("u", CultureInfo.InvariantCulture)}"));

        if (!string.IsNullOrWhiteSpace(request.Notes))
        {
            body.AppendLine().AppendLine("Notes:").AppendLine(request.Notes.Trim());
        }

        return body.ToString();
    }

    internal static string ContactMethodText(ContactMethod method) => method switch
    {
        ContactMethod.Text => "Text message",
        ContactMethod.Email => "Email",
        _ => "Phone call",
    };

    internal static string CallTimeText(CallTime time) => time switch
    {
        CallTime.Morning => "Morning",
        CallTime.Afternoon => "Afternoon",
        CallTime.Evening => "Evening",
        _ => "Any time",
    };

    // Header values stay on one line, whatever the visitor typed.
    private static string OneLine(string value) =>
        string.Join(' ', value.Split(['\r', '\n', '\t'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries));
}
