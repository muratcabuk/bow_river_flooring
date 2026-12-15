namespace BowRiver.Web.Analytics;

public enum ConsentChoice
{
    /// <summary>The visitor has not answered the cookie banner yet.</summary>
    Unset,
    Granted,
    Denied,
}

/// <summary>
/// Reads the visitor's answer to the cookie banner, which consent.js writes. It is a necessary cookie
/// (no consent needed). The server uses it to load the Google tag in &lt;head&gt; on later pages and to
/// render the banner hidden once it is answered, so it never flashes.
/// </summary>
public static class ConsentCookie
{
    public const string Name = "consent";

    public static ConsentChoice Parse(string? value) => value switch
    {
        _ when string.Equals(value, "granted", StringComparison.Ordinal) => ConsentChoice.Granted,
        _ when string.Equals(value, "denied", StringComparison.Ordinal) => ConsentChoice.Denied,
        _ => ConsentChoice.Unset,
    };
}
