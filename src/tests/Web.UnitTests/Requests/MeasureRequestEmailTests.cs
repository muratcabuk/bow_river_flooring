using System.ComponentModel.DataAnnotations;
using BowRiver.Web.Requests;
using MimeKit;
using Shouldly;

namespace BowRiver.Web.UnitTests.Requests;

public sealed class MeasureRequestEmailTests
{
    private static readonly SmtpOptions Smtp = new()
    {
        Host = "smtp.example.test",
        Username = "info@example.test",
        From = "info@example.test",
        To = "office@example.test",
    };

    private static MeasureRequest Request(string? email = "pat@example.test", string name = "Pat Lee", string? notes = "Two dogs.") => new(
        Name: name,
        Phone: "4035550100",
        Email: email,
        ContactMethod: ContactMethod.Text,
        Area: "Bowness",
        Interests: ["Carpet", "LVP & LVT"],
        Rooms: "Stairs and hallway",
        CallTime: CallTime.Morning,
        Notes: notes,
        RequestedAtUtc: new DateTimeOffset(2026, 12, 15, 18, 30, 0, TimeSpan.Zero));

    private static MimeMessage Build(MeasureRequest request) =>
        MeasureRequestEmail.Build(request, Smtp, "Bow River Flooring & Decor", "America/Edmonton");

    [Fact]
    public void Goes_from_the_company_mailbox_to_the_configured_address()
    {
        var message = Build(Request());

        message.From.Mailboxes.ShouldHaveSingleItem().Address.ShouldBe("info@example.test");
        message.From.Mailboxes.Single().Name.ShouldBe("Bow River Flooring & Decor website");
        message.To.Mailboxes.ShouldHaveSingleItem().Address.ShouldBe("office@example.test");
        message.Subject.ShouldBe("Measure request: Pat Lee, Bowness");
    }

    [Fact]
    public void Replies_go_to_the_visitor_when_they_gave_an_email()
    {
        var reply = Build(Request()).ReplyTo.Mailboxes.ShouldHaveSingleItem();

        reply.Address.ShouldBe("pat@example.test");
        reply.Name.ShouldBe("Pat Lee");
    }

    [Fact]
    public void Has_no_reply_to_without_a_visitor_email() =>
        Build(Request(email: null)).ReplyTo.Count.ShouldBe(0);

    [Fact]
    public void Body_lists_every_answer_and_the_time_in_calgary()
    {
        var body = Build(Request()).TextBody.ShouldNotBeNull();

        body.ShouldContain("Name: Pat Lee");
        body.ShouldContain("Phone: 4035550100");
        body.ShouldContain("Email: pat@example.test");
        body.ShouldContain("Contact by: Text message");
        body.ShouldContain("Best time to call: Morning");
        body.ShouldContain("Neighbourhood or postal code: Bowness");
        body.ShouldContain("Interested in: Carpet, LVP & LVT");
        body.ShouldContain("Rooms or stairs: Stairs and hallway");
        // The offset comes from the tz database, which owns Alberta's clock rules; it is not hardcoded.
        var culture = Web.Localization.CultureCatalog.GetCultureInfo(Web.Localization.CultureCatalog.Default);
        var calgary = TimeZoneInfo.ConvertTime(Request().RequestedAtUtc, TimeZoneInfo.FindSystemTimeZoneById("America/Edmonton"));
        body.ShouldContain("Sent: " + calgary.ToString("f", culture) + " (America/Edmonton)");
        body.ShouldContain("(America/Edmonton)");
        body.ShouldContain("2026-12-15 18:30:00Z");
        body.ShouldContain("Notes:" + Environment.NewLine + "Two dogs.");
    }

    [Fact]
    public void Leaves_out_empty_answers()
    {
        var body = Build(Request(email: null, notes: null)).TextBody.ShouldNotBeNull();

        body.ShouldNotContain("Email:");
        body.ShouldNotContain("Notes:");
    }

    [Fact]
    public void Line_breaks_in_the_name_never_reach_a_header()
    {
        var message = Build(Request(name: "Pat\r\nBcc: someone@example.test"));

        message.Subject.ShouldBe("Measure request: Pat Bcc: someone@example.test, Bowness");
        message.Bcc.Count.ShouldBe(0);
        message.ReplyTo.Mailboxes.Single().Name.ShouldNotBeNull().ShouldNotContain("\n");
    }

    [Theory]
    [InlineData(null, false)]
    [InlineData("", false)]
    [InlineData("secret", true)]
    public void Smtp_counts_as_configured_only_with_a_client_secret(string? secret, bool configured) =>
        new SmtpOptions { ClientSecret = secret }.IsConfigured.ShouldBe(configured);

    [Fact]
    public void A_client_secret_needs_the_tenant_and_client_ids()
    {
        var options = ValidOptions();
        options.ClientSecret = "secret";
        options.TenantId = null;
        options.ClientId = "not a guid";
        var errors = new List<ValidationResult>();

        Validator.TryValidateObject(options, new ValidationContext(options), errors, validateAllProperties: true).ShouldBeFalse();
        errors.SelectMany(error => error.MemberNames).ShouldBe(["TenantId", "ClientId"], ignoreOrder: true);
    }

    [Fact]
    public void Without_a_client_secret_the_ids_are_not_required()
    {
        var options = ValidOptions();

        Validator.TryValidateObject(options, new ValidationContext(options), [], validateAllProperties: true).ShouldBeTrue();
    }

    [Fact]
    public void A_client_secret_with_both_ids_is_valid()
    {
        var options = ValidOptions();
        options.ClientSecret = "secret";
        options.TenantId = "5d3f2c1b-0a9e-4b8c-9d7e-6f5a4b3c2d1e";
        options.ClientId = "1a2b3c4d-5e6f-4a8b-9c0d-1e2f3a4b5c6d";

        Validator.TryValidateObject(options, new ValidationContext(options), [], validateAllProperties: true).ShouldBeTrue();
    }

    private static SmtpOptions ValidOptions() => new()
    {
        Host = "smtp.example.test",
        Username = "info@example.test",
        From = "info@example.test",
        To = "office@example.test",
    };

    [Fact]
    public void Smtp_settings_need_a_host_and_valid_addresses()
    {
        var options = new SmtpOptions { Host = "", Username = "info@example.test", From = "not an address", To = "office@example.test" };
        var errors = new List<ValidationResult>();

        Validator.TryValidateObject(options, new ValidationContext(options), errors, validateAllProperties: true).ShouldBeFalse();
        errors.SelectMany(error => error.MemberNames).ShouldBe(["Host", "From"], ignoreOrder: true);
    }
}
