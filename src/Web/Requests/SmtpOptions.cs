using System.ComponentModel.DataAnnotations;

namespace BowRiver.Web.Requests;

/// <summary>
/// The mailbox that sends measure requests to the company (spec 012). Plain SMTP with a username and
/// password, so the provider can change without code changes. The password comes only from the
/// environment (<c>Smtp__Password</c>, a Container App secret), never from a settings file.
/// </summary>
public sealed class SmtpOptions
{
    public const string Section = "Smtp";

    [Required]
    public string Host { get; set; } = string.Empty;

    /// <summary>The submission port; the connection is upgraded with STARTTLS and fails without it.</summary>
    [Range(1, 65535)]
    public int Port { get; set; } = 587;

    [Required]
    public string Username { get; set; } = string.Empty;

    public string? Password { get; set; }

    /// <summary>The sender address. Most providers only accept the signed-in mailbox here.</summary>
    [Required, EmailAddress]
    public string From { get; set; } = string.Empty;

    [Required, EmailAddress]
    public string To { get; set; } = string.Empty;

    [Range(5, 120)]
    public int TimeoutSeconds { get; set; } = 30;

    /// <summary>Without a password (local runs, tests) requests are accepted but not sent.</summary>
    public bool IsConfigured => !string.IsNullOrWhiteSpace(Password);
}
