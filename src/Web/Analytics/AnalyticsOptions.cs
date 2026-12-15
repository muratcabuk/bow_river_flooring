using System.ComponentModel.DataAnnotations;

namespace BowRiver.Web.Analytics;

/// <summary>Google Analytics through the company's Google tag container (spec 013).</summary>
public sealed class AnalyticsOptions
{
    public const string Section = "Analytics";

    /// <summary>The container id, for example <c>GTM-XXXXXXX</c>. Empty turns analytics and the cookie banner off.</summary>
    [RegularExpression("^(GTM|GT|G)-[A-Z0-9]+$")]
    public string? GoogleTagId { get; set; }

    public bool IsEnabled => !string.IsNullOrWhiteSpace(GoogleTagId);
}
