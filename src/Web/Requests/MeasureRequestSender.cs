using BowRiver.Web.Company;
using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;

namespace BowRiver.Web.Requests;

/// <summary>Passes a request on to the company (decision 0004). Throws when it could not be sent.</summary>
public interface IMeasureRequestSender
{
    Task SendAsync(MeasureRequest request, CancellationToken cancellationToken);
}

/// <summary>
/// Used when no SMTP password is set (local runs and tests): accepts the request without sending it.
/// It logs no visitor details, because logs go to Log Analytics.
/// </summary>
public sealed partial class NotConfiguredMeasureRequestSender(ILogger<NotConfiguredMeasureRequestSender> logger) : IMeasureRequestSender
{
    public Task SendAsync(MeasureRequest request, CancellationToken cancellationToken)
    {
        LogAccepted(logger);
        return Task.CompletedTask;
    }

    [LoggerMessage(Level = LogLevel.Warning, Message = "Measure request accepted, but no email transport is configured; it was not sent.")]
    private static partial void LogAccepted(ILogger logger);
}

/// <summary>
/// Sends each request as an email through the company mailbox over SMTP with STARTTLS (spec 012).
/// One short connection per request: requests are rare, so a pooled connection would only go stale.
/// </summary>
public sealed partial class SmtpMeasureRequestSender(
    IOptions<SmtpOptions> smtp,
    IOptions<CompanyOptions> company,
    ILogger<SmtpMeasureRequestSender> logger) : IMeasureRequestSender
{
    public async Task SendAsync(MeasureRequest request, CancellationToken cancellationToken)
    {
        var options = smtp.Value;
        var message = MeasureRequestEmail.Build(request, options, company.Value.Name, company.Value.TimeZone);

        using var client = new SmtpClient { Timeout = options.TimeoutSeconds * 1000 };
        try
        {
            await client.ConnectAsync(options.Host, options.Port, SecureSocketOptions.StartTls, cancellationToken);
            // Only registered when IsConfigured, so the password is set here.
            await client.AuthenticateAsync(options.Username, options.Password!, cancellationToken);
            await client.SendAsync(message, cancellationToken);
            await client.DisconnectAsync(quit: true, cancellationToken);
            LogSent(logger);
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            // The exception names the server and the SMTP step; it carries no visitor details.
            LogFailed(logger, exception);
            throw;
        }
    }

    [LoggerMessage(Level = LogLevel.Information, Message = "Measure request sent by email.")]
    private static partial void LogSent(ILogger logger);

    [LoggerMessage(Level = LogLevel.Error, Message = "Measure request could not be sent by email.")]
    private static partial void LogFailed(ILogger logger, Exception exception);
}
