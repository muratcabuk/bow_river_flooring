using System.ComponentModel.DataAnnotations;

namespace BowRiver.Web.Company;

/// <summary>Company details shown across the site and in structured data (docs/COMPANY_CARD.md).</summary>
public sealed class CompanyOptions
{
    public const string Section = "Company";

    [Required] public string Name { get; set; } = string.Empty;
    [Required] public string StreetAddress { get; set; } = string.Empty;
    [Required] public string Locality { get; set; } = string.Empty;
    [Required] public string Region { get; set; } = string.Empty;
    [Required] public string PostalCode { get; set; } = string.Empty;
    [Required] public string CountryCode { get; set; } = string.Empty;
    [Required] public string Neighbourhood { get; set; } = string.Empty;

    /// <summary>The local number as people write it, for example <c>825 513 0961</c>.</summary>
    [Required] public string PhoneDisplay { get; set; } = string.Empty;

    /// <summary>The same number in E.164 for <c>tel:</c> links, for example <c>+18255130961</c>.</summary>
    [Required, RegularExpression(@"^\+[1-9][0-9]{6,14}$")] public string PhoneDial { get; set; } = string.Empty;

    [Required] public string TollFreeDisplay { get; set; } = string.Empty;
    [Required, RegularExpression(@"^\+[1-9][0-9]{6,14}$")] public string TollFreeDial { get; set; } = string.Empty;

    [Required, EmailAddress] public string Email { get; set; } = string.Empty;

    [Required, Url] public string MapUrl { get; set; } = string.Empty;

    /// <summary>Empty until the owner supplies the address; the link then renders as <c>#</c>.</summary>
    // RegularExpression accepts an empty value, unlike [Url].
    [RegularExpression("^https://.+$")] public string? FacebookUrl { get; set; }

    [RegularExpression("^https://.+$")] public string? InstagramUrl { get; set; }

    public IReadOnlyList<string> AreaServed { get; set; } = [];

    /// <summary>Showroom hours in local time; days not listed are closed.</summary>
    public IReadOnlyList<OpeningHoursOptions> OpeningHours { get; set; } = [];

    /// <summary>IANA zone of the showroom, for anything that compares the hours with a clock.</summary>
    [Required] public string TimeZone { get; set; } = "America/Edmonton";

    public string PhoneHref => "tel:" + PhoneDial;
    public string TollFreeHref => "tel:" + TollFreeDial;
    public string EmailHref => "mailto:" + Email;
    public string FacebookHref => string.IsNullOrWhiteSpace(FacebookUrl) ? "#" : FacebookUrl;
    public string InstagramHref => string.IsNullOrWhiteSpace(InstagramUrl) ? "#" : InstagramUrl;
}
