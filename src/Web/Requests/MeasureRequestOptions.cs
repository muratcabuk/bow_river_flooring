using System.ComponentModel.DataAnnotations;

namespace BowRiver.Web.Requests;

/// <summary>Settings for the "Book a free measure" form (decision 0004).</summary>
public sealed class MeasureRequestOptions
{
    public const string Section = "MeasureRequest";

    /// <summary>Forms sent faster than this after the page was rendered are treated as bots.</summary>
    [Range(0, 60)]
    public int MinimumFillSeconds { get; set; } = 3;

    /// <summary>How many requests one client address may send per window.</summary>
    [Range(1, 1000)]
    public int PermitLimit { get; set; } = 5;

    [Range(1, 1440)]
    public int WindowMinutes { get; set; } = 10;
}
