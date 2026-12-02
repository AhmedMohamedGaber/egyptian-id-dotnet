using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;

namespace EgyptianId;

/// <summary>Why a national ID number was rejected.</summary>
public enum NationalIdError
{
    /// <summary>No error. The number is structurally valid.</summary>
    None,

    /// <summary>The input was null, empty or whitespace.</summary>
    Empty,

    /// <summary>The input contains a character that is not a digit.</summary>
    NonDigit,

    /// <summary>The input does not have exactly 14 digits.</summary>
    InvalidLength,

    /// <summary>The first digit is not 2 (1900s) or 3 (2000s).</summary>
    InvalidCentury,

    /// <summary>Digits 2 to 7 are not a real calendar date.</summary>
    InvalidBirthDate,

    /// <summary>The birth date is after the reference date.</summary>
    FutureBirthDate,

    /// <summary>Digits 8 and 9 are not an assigned governorate code.</summary>
    InvalidGovernorate
}

/// <summary>The data encoded in a structurally valid national ID number.</summary>
/// <param name="Number">The normalized 14-digit number (ASCII digits only).</param>
/// <param name="BirthDate">Date of birth.</param>
/// <param name="Gender">Gender from digit 13.</param>
/// <param name="BirthGovernorate">Governorate of birth registration.</param>
[JsonConverter(typeof(NationalIdInfoJsonConverter))]
public sealed record NationalIdInfo(string Number, DateOnly BirthDate, Gender Gender, Governorate BirthGovernorate)
{
    /// <summary>
    /// Digit 14, the check digit, exposed for display only. It is deliberately
    /// <b>not</b> validated: no official algorithm for it is published, so a
    /// value here says nothing about whether the number was actually issued.
    /// </summary>
    public char CheckDigit => Number.Length == Length ? Number[Length - 1] : '\0';

    /// <summary>Numeric value of <see cref="CheckDigit"/>, or -1 when there is no 14th digit.</summary>
    public int CheckDigitValue => CheckDigit is >= '0' and <= '9' ? CheckDigit - '0' : -1;

    private const int Length = 14;

    /// <summary>Completed years of age today in Egypt (Africa/Cairo).</summary>
    public int Age => AgeOn(NationalIdValidator.TodayInEgypt());

    /// <summary>True when the person is at least 18 on the given date (default today in Egypt).</summary>
    public bool IsAdult(DateOnly? today = null) => AgeOn(today ?? NationalIdValidator.TodayInEgypt()) >= 18;

    /// <summary>The number with all but the last four digits hidden, safe for logs and screens.</summary>
    public string Masked => NationalIdFormatter.Mask(Number);

    /// <summary>The number grouped by field: C YYMMDD GG SSSS K.</summary>
    public string Formatted => NationalIdFormatter.Format(Number);

    /// <summary>Completed years of age on the given date.</summary>
    public int AgeOn(DateOnly date)
    {
        var age = date.Year - BirthDate.Year;
        if (date < BirthDate.AddYears(age))
        {
            age--;
        }

        return age;
    }

    /// <summary>
    /// Parses a national ID number. This signature lets ASP.NET Core minimal APIs bind
    /// <see cref="NationalIdInfo"/> directly from route and query strings with no setup.
    /// The reference date defaults to today in Egypt.
    /// </summary>
    public static bool TryParse(string? value, [NotNullWhen(true)] out NationalIdInfo? info) =>
        NationalIdValidator.TryParse(value, out info);

    /// <summary>Parses a national ID number against an explicit reference date.</summary>
    public static bool TryParse(string? value, [NotNullWhen(true)] out NationalIdInfo? info, DateOnly? today) =>
        NationalIdValidator.TryParse(value, out info, today);
}

/// <summary>Outcome of validating a national ID number.</summary>
/// <param name="Error">The reason for rejection, or <see cref="NationalIdError.None"/>.</param>
/// <param name="Info">The decoded data when the number is valid, otherwise null.</param>
public sealed record NationalIdResult(NationalIdError Error, NationalIdInfo? Info)
{
    /// <summary>True when the number passed every structural check.</summary>
    public bool IsValid => Error == NationalIdError.None;
}
