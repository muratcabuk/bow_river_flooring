using System.ComponentModel.DataAnnotations;

namespace BowRiver.Web.Requests;

/// <summary>
/// The mailbox that sends measure requests to the company (specs 012 and 014). SMTP with an OAuth 2.0
/// app-only sign-in: Microsoft 365 blocks password sign-ins under security defaults and is removing them.
/// The client secret comes only from the environment (<c>Smtp__ClientSecret</c>, a Container App secret),
/// never from a settings file.
/// </summary>
public sealed class SmtpOptions : IValidatableObject
{
    public const string Section = "Smtp";

    [Required]
    public string Host { get; set; } = string.Empty;

    /// <summary>The submission port; the connection is upgraded with STARTTLS and fails without it.</summary>
    [Range(1, 65535)]
    public int Port { get; set; } = 587;

    /// <summary>The mailbox the app signs in to; the app has permission for this mailbox only.</summary>
    [Required, EmailAddress]
    public string Username { get; set; } = string.Empty;

    /// <summary>The Microsoft 365 (Entra ID) tenant that holds the mailbox.</summary>
    public string? TenantId { get; set; }

    /// <summary>The app registration's application (client) ID.</summary>
    public string? ClientId { get; set; }

    public string? ClientSecret { get; set; }

    /// <summary>The sender address. Most providers only accept the signed-in mailbox here.</summary>
    [Required, EmailAddress]
    public string From { get; set; } = string.Empty;

    [Required, EmailAddress]
    public string To { get; set; } = string.Empty;

    [Range(5, 120)]
    public int TimeoutSeconds { get; set; } = 30;

    /// <summary>Without a client secret (local runs, tests) requests are accepted but not sent.</summary>
    public bool IsConfigured => !string.IsNullOrWhiteSpace(ClientSecret);

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        // A secret without the IDs would only fail at the first real request; fail at startup instead.
        if (!IsConfigured)
        {
            yield break;
        }

        if (!Guid.TryParse(TenantId, out _))
        {
            yield return new ValidationResult("Smtp:TenantId must be the tenant's GUID when a client secret is set.", [nameof(TenantId)]);
        }

        if (!Guid.TryParse(ClientId, out _))
        {
            yield return new ValidationResult("Smtp:ClientId must be the app's GUID when a client secret is set.", [nameof(ClientId)]);
        }
    }
}
