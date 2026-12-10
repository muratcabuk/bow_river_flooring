using System.ComponentModel.DataAnnotations;
using BowRiver.Web.Requests;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.Extensions.Options;
using Shouldly;

namespace BowRiver.Web.UnitTests.Requests;

public sealed class CanadianPhoneTests
{
    [Theory]
    [InlineData("403 555 0100", "4035550100")]
    [InlineData("(403) 555-0100", "4035550100")]
    [InlineData("+1 403.555.0100", "4035550100")]
    [InlineData("1-877-314-1924", "8773141924")]
    public void Accepts_common_spellings(string value, string digits) => CanadianPhone.Normalize(value).ShouldBe(digits);

    [Theory]
    [InlineData("")]
    [InlineData("555 0100")]
    [InlineData("403 555 01000")]
    [InlineData("103 555 0100")]
    [InlineData("403 155 0100")]
    [InlineData("403-555-0100 ext 2")]
    public void Rejects_numbers_that_cannot_be_dialled(string value) => CanadianPhone.IsValid(value).ShouldBeFalse();
}

public sealed class MeasureRequestInputTests
{
    private static MeasureRequestInput Valid() => new()
    {
        Name = "Test Person",
        Phone = "403 555 0100",
        ContactMethod = ContactMethod.Phone,
        Area = "Bowness",
        Interests = ["carpet"],
    };

    private static List<ValidationResult> Validate(MeasureRequestInput input)
    {
        var results = new List<ValidationResult>();
        Validator.TryValidateObject(input, new ValidationContext(input), results, validateAllProperties: true);
        return results;
    }

    private static IEnumerable<string> ErrorFields(MeasureRequestInput input) => Validate(input).SelectMany(r => r.MemberNames);

    [Fact]
    public void A_complete_request_is_valid() => Validate(Valid()).ShouldBeEmpty();

    [Fact]
    public void Every_problem_is_reported_at_once()
    {
        var fields = ErrorFields(new MeasureRequestInput()).ToList();
        fields.ShouldBe(["Name", "Phone", "ContactMethod", "Area", "Interests"], ignoreOrder: true);
    }

    [Fact]
    public void Email_alone_is_enough_when_email_is_the_chosen_method()
    {
        var input = Valid();
        input.Phone = null;
        input.Email = "name@example.com";
        input.ContactMethod = ContactMethod.Email;
        Validate(input).ShouldBeEmpty();
    }

    [Fact]
    public void A_text_needs_a_phone_number()
    {
        var input = Valid();
        input.Phone = null;
        input.Email = "name@example.com";
        input.ContactMethod = ContactMethod.Text;
        ErrorFields(input).ShouldBe(["Phone"]);
    }

    [Fact]
    public void Email_as_the_method_needs_an_email_address()
    {
        var input = Valid();
        input.ContactMethod = ContactMethod.Email;
        ErrorFields(input).ShouldBe(["Email"]);
    }

    [Fact]
    public void Unknown_interests_are_rejected()
    {
        var input = Valid();
        input.Interests = ["carpet", "cork"];
        ErrorFields(input).ShouldBe(["Interests"]);
    }

    [Fact]
    public void The_request_carries_trimmed_values_and_material_names_in_catalog_order()
    {
        var input = Valid();
        input.Name = "  Test Person ";
        input.Interests = [MeasureInterests.NotSure, "carpet", "hardwood"];
        input.Notes = "   ";
        var at = new DateTimeOffset(2026, 12, 10, 18, 0, 0, TimeSpan.Zero);

        var request = input.ToRequest(at);

        request.Name.ShouldBe("Test Person");
        request.Interests.ShouldBe(["Hardwood", "Carpet", "Not sure yet"]);
        request.Notes.ShouldBeNull();
        request.RequestedAtUtc.ShouldBe(at);
    }
}

public sealed class FormStampTests
{
    private sealed class ManualTime(DateTimeOffset now) : TimeProvider
    {
        public DateTimeOffset Now { get; set; } = now;

        public override DateTimeOffset GetUtcNow() => Now;
    }

    private static readonly DateTimeOffset Start = new(2026, 12, 10, 18, 0, 0, TimeSpan.Zero);

    private static (FormStamp Stamp, ManualTime Time) Create()
    {
        var time = new ManualTime(Start);
        return (new FormStamp(new EphemeralDataProtectionProvider(), time, Options.Create(new MeasureRequestOptions { MinimumFillSeconds = 3 })), time);
    }

    [Fact]
    public void A_form_sent_after_the_minimum_time_passes()
    {
        var (stamp, time) = Create();
        var value = stamp.Create();
        time.Now = Start.AddSeconds(3);
        stamp.IsHumanPaced(value).ShouldBeTrue();
    }

    [Fact]
    public void A_form_sent_too_fast_is_flagged()
    {
        var (stamp, time) = Create();
        var value = stamp.Create();
        time.Now = Start.AddSeconds(1);
        stamp.IsHumanPaced(value).ShouldBeFalse();
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("1765389600000")]
    public void A_missing_or_forged_stamp_is_flagged(string? value) => Create().Stamp.IsHumanPaced(value).ShouldBeFalse();
}
