namespace BowRiver.Web.Requests;

public enum ContactMethod
{
    Phone,
    Text,
    Email,
}

public enum CallTime
{
    Any,
    Morning,
    Afternoon,
    Evening,
}

/// <summary>A validated request, ready to be passed on to the company.</summary>
/// <param name="Interests">Display names of the materials the visitor picked, in catalog order.</param>
public sealed record MeasureRequest(
    string Name,
    string? Phone,
    string? Email,
    ContactMethod ContactMethod,
    string Area,
    IReadOnlyList<string> Interests,
    string? Rooms,
    CallTime CallTime,
    string? Notes,
    DateTimeOffset RequestedAtUtc);
