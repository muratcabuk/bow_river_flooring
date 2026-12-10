namespace BowRiver.Web.Requests;

/// <summary>Passes a request on to the company. The email transport is configured later (decision 0004).</summary>
public interface IMeasureRequestSender
{
    Task SendAsync(MeasureRequest request, CancellationToken cancellationToken);
}

/// <summary>
/// Used until an email transport is configured: accepts the request without sending it. It logs no
/// visitor details, because logs go to Log Analytics.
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
