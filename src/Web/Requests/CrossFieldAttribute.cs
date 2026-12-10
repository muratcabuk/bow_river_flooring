using System.ComponentModel.DataAnnotations;

namespace BowRiver.Web.Requests;

/// <summary>Runs <see cref="MeasureRequestInput.CrossFieldError"/> for the property it is placed on.</summary>
[AttributeUsage(AttributeTargets.Property)]
public sealed class CrossFieldAttribute : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        ArgumentNullException.ThrowIfNull(validationContext);
        if (validationContext.ObjectInstance is not MeasureRequestInput input || validationContext.MemberName is not { } member)
        {
            return ValidationResult.Success;
        }

        return input.CrossFieldError(member) is { } error ? new ValidationResult(error, [member]) : ValidationResult.Success;
    }
}
