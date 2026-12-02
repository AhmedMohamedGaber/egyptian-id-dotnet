using System.ComponentModel.DataAnnotations;
using System.Globalization;

namespace EgyptianId;

/// <summary>
/// DataAnnotations attribute for ASP.NET, Blazor and any model validation.
/// Null and empty values pass, so combine with <c>[Required]</c> when the field is mandatory.
/// Also accepts an already-decoded <see cref="NationalIdInfo"/> value.
/// </summary>
[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter)]
public sealed class EgyptianNationalIdAttribute : ValidationAttribute
{
    /// <summary>Creates the attribute with the default error message.</summary>
    public EgyptianNationalIdAttribute()
        : base("The {0} field is not a valid Egyptian national ID number.")
    {
    }

    /// <inheritdoc />
    public override bool IsValid(object? value)
    {
        if (value is null)
        {
            return true;
        }

        if (value is NationalIdInfo)
        {
            return true;
        }

        if (value is string text)
        {
            return text.Length == 0 || NationalIdValidator.IsValid(text);
        }

        return false;
    }

    /// <inheritdoc />
    public override string FormatErrorMessage(string name) =>
        string.Format(CultureInfo.InvariantCulture, "The {0} field is not a valid Egyptian national ID number.", name);

    /// <inheritdoc />
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        ArgumentNullException.ThrowIfNull(validationContext);

        if (value is null || value is NationalIdInfo)
        {
            return ValidationResult.Success;
        }

        if (value is string text)
        {
            if (text.Length == 0)
            {
                return ValidationResult.Success;
            }

            var result = NationalIdValidator.Validate(text);
            if (result.IsValid)
            {
                return ValidationResult.Success;
            }

            return new ValidationResult(
                $"{FormatErrorMessage(validationContext.DisplayName)} Reason: {result.Error}.",
                validationContext.MemberName is null ? null : new[] { validationContext.MemberName });
        }

        return new ValidationResult(
            FormatErrorMessage(validationContext.DisplayName),
            validationContext.MemberName is null ? null : new[] { validationContext.MemberName });
    }
}
