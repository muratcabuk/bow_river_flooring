using Microsoft.Extensions.Options;
using Microsoft.Identity.Client;

namespace BowRiver.Web.Requests;

/// <summary>Gets an OAuth 2.0 access token for the SMTP sign-in (spec 014).</summary>
public interface ISmtpAccessTokenProvider
{
    Task<string> GetAccessTokenAsync(CancellationToken cancellationToken);
}

/// <summary>
/// App-only (client credentials) tokens from the Microsoft identity platform. Registered as a singleton:
/// MSAL keeps the token in memory and reuses it until shortly before it expires, so most requests make
/// no token call. Nothing is written to disk; the container file system is ephemeral.
/// </summary>
public sealed class MsalSmtpAccessTokenProvider : ISmtpAccessTokenProvider
{
    // Exchange Online's resource; ".default" asks for the application permissions granted to the app
    // (SMTP.SendAsApp).
    private static readonly string[] Scopes = ["https://outlook.office365.com/.default"];

    private readonly IConfidentialClientApplication application;

    public MsalSmtpAccessTokenProvider(IOptions<SmtpOptions> options)
    {
        // Only registered when IsConfigured, and validation then requires both IDs.
        var smtp = options.Value;
        application = ConfidentialClientApplicationBuilder.Create(smtp.ClientId)
            .WithTenantId(smtp.TenantId)
            .WithClientSecret(smtp.ClientSecret)
            .Build();
    }

    public async Task<string> GetAccessTokenAsync(CancellationToken cancellationToken)
    {
        var result = await application.AcquireTokenForClient(Scopes).ExecuteAsync(cancellationToken);
        return result.AccessToken;
    }
}
