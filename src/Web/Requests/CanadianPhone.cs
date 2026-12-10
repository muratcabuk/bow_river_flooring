namespace BowRiver.Web.Requests;

/// <summary>Accepts North American numbers in any common spacing: "403 555 0100", "(403) 555-0100", "+1 403.555.0100".</summary>
public static class CanadianPhone
{
    public static bool IsValid(string? value) => Normalize(value) is not null;

    /// <summary>Returns the ten digits, or null when the value is not a valid number.</summary>
    public static string? Normalize(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return null;
        }

        var digits = new string([.. value.Where(char.IsAsciiDigit)]);
        if (digits.Length == 11 && digits[0] == '1')
        {
            digits = digits[1..];
        }

        // Area codes and exchanges never start with 0 or 1 in the North American plan.
        var allowed = value.All(c => char.IsAsciiDigit(c) || c is ' ' or '-' or '.' or '(' or ')' or '+');
        return allowed && digits.Length == 10 && digits[0] >= '2' && digits[3] >= '2' ? digits : null;
    }
}
