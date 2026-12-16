using System.ComponentModel.DataAnnotations;
using BowRiver.Web.Analytics;
using Shouldly;

namespace BowRiver.Web.UnitTests.Analytics;

public sealed class AnalyticsTests
{
    [Theory]
    [InlineData("granted", ConsentChoice.Granted)]
    [InlineData("denied", ConsentChoice.Denied)]
    [InlineData(null, ConsentChoice.Unset)]
    [InlineData("", ConsentChoice.Unset)]
    [InlineData("GRANTED", ConsentChoice.Unset)]
    [InlineData("yes", ConsentChoice.Unset)]
    public void Consent_cookie_accepts_only_the_two_answers_the_banner_writes(string? value, ConsentChoice expected) =>
        ConsentCookie.Parse(value).ShouldBe(expected);

    [Theory]
    [InlineData("GTM-WBR44S8B", true)]
    [InlineData("G-FBMTC1D4VZ", true)]
    [InlineData("GT-ABC123", true)]
    [InlineData("gtm-wbr44s8b", false)]
    [InlineData("GTM-X\"><script>", false)]
    [InlineData("UA-12345-1", false)]
    public void Google_tag_id_must_look_like_a_tag_id(string id, bool valid)
    {
        var options = new AnalyticsOptions { GoogleTagId = id };
        Validator.TryValidateObject(options, new ValidationContext(options), null, validateAllProperties: true).ShouldBe(valid);
    }

    [Theory]
    [InlineData(null, false)]
    [InlineData("", false)]
    [InlineData("  ", false)]
    [InlineData("GTM-WBR44S8B", true)]
    public void Analytics_is_on_only_with_a_tag_id(string? id, bool enabled) =>
        new AnalyticsOptions { GoogleTagId = id }.IsEnabled.ShouldBe(enabled);
}
