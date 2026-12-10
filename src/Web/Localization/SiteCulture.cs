namespace BowRiver.Web.Localization;

/// <summary>A culture the public site is published in, with its public URL segment.</summary>
/// <param name="UrlSegment">The first path segment, for example <c>en-ca</c>. ASCII only.</param>
/// <param name="Name">The .NET/BCP 47 culture name, for example <c>en-CA</c>.</param>
/// <param name="IsRightToLeft">Whether the culture is written right to left.</param>
public sealed record SiteCulture(string UrlSegment, string Name, bool IsRightToLeft)
{
    public string Direction => IsRightToLeft ? "rtl" : "ltr";

    /// <summary>Open Graph wants an underscore, for example <c>en_CA</c>.</summary>
    public string OpenGraphLocale => Name.Replace('-', '_');
}
