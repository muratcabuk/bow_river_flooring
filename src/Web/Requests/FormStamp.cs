using System.Globalization;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.Extensions.Options;

namespace BowRiver.Web.Requests;

/// <summary>
/// Puts the render time into the form, protected so it cannot be forged, and checks on post that a
/// person could have typed the form in that time. Bots usually post instantly.
/// </summary>
public sealed class FormStamp(IDataProtectionProvider protection, TimeProvider time, IOptions<MeasureRequestOptions> options)
{
    private readonly IDataProtector protector = protection.CreateProtector("BowRiver.MeasureRequest.Stamp");

    public string Create() =>
        protector.Protect(time.GetUtcNow().ToUnixTimeMilliseconds().ToString(CultureInfo.InvariantCulture));

    /// <summary>True when the stamp is genuine and old enough.</summary>
    public bool IsHumanPaced(string? stamp)
    {
        if (string.IsNullOrEmpty(stamp))
        {
            return false;
        }

        try
        {
            var millis = long.Parse(protector.Unprotect(stamp), NumberStyles.None, CultureInfo.InvariantCulture);
            var elapsed = time.GetUtcNow() - DateTimeOffset.FromUnixTimeMilliseconds(millis);
            return elapsed >= TimeSpan.FromSeconds(options.Value.MinimumFillSeconds);
        }
        catch (Exception ex) when (ex is System.Security.Cryptography.CryptographicException or FormatException or OverflowException)
        {
            return false;
        }
    }
}
