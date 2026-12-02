using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Text;

namespace EgyptianId;

/// <summary>
/// Offline validation of the 14-digit Egyptian national ID number.
/// Layout: C YYMMDD GG SSSS K, where C is the century digit (2 = 1900s, 3 = 2000s),
/// GG is the governorate code, the last serial digit is odd for male and even for female,
/// and K is a check digit.
/// </summary>
/// <remarks>
/// The check digit (digit 14) is not validated: no official algorithm is published.
/// This library checks structure only. It cannot tell you that a number was actually issued.
/// See "Why digit 14 is not validated" in the README.
/// </remarks>
public static class NationalIdValidator
{
    private const int Length = 14;

    /// <summary>
    /// Today's date in Egypt (Africa/Cairo). This is the default reference date
    /// for the future-birth check, so a person born "today" in Cairo is never
    /// rejected just because it is still yesterday in UTC.
    /// </summary>
    public static DateOnly TodayInEgypt()
    {
        var zone = FindEgyptTimeZone();
        var now = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, zone);
        return DateOnly.FromDateTime(now);
    }

    private static TimeZoneInfo FindEgyptTimeZone()
    {
        foreach (var id in new[] { "Africa/Cairo", "Egypt Standard Time" })
        {
            try
            {
                return TimeZoneInfo.FindSystemTimeZoneById(id);
            }
            catch (TimeZoneNotFoundException)
            {
            }
            catch (InvalidTimeZoneException)
            {
            }
        }

        // Last resort: Egypt does not observe daylight saving time, so a fixed
        // UTC+2 offset is correct even when no system time-zone data is present.
        return TimeZoneInfo.CreateCustomTimeZone("Egypt (UTC+2)", TimeSpan.FromHours(2), "Egypt (UTC+2)", "Egypt (UTC+2)");
    }

    /// <summary>Validates a number and returns the decoded data or the reason it was rejected.</summary>
    /// <param name="input">The number. Arabic-Indic digits, spaces and hyphens are accepted.</param>
    /// <param name="today">
    /// Reference date for the future-birth check. Defaults to today in Egypt
    /// (see <see cref="TodayInEgypt"/>). Pass an explicit date in tests or when
    /// the caller's "today" is defined in another time zone.
    /// </param>
    public static NationalIdResult Validate(string? input, DateOnly? today = null)
    {
        if (string.IsNullOrWhiteSpace(input))
        {
            return Fail(NationalIdError.Empty);
        }

        var number = Normalize(input);

        foreach (var c in number)
        {
            if (c < '0' || c > '9')
            {
                return Fail(NationalIdError.NonDigit);
            }
        }

        if (number.Length != Length)
        {
            return Fail(NationalIdError.InvalidLength);
        }

        var century = number[0] switch
        {
            '2' => 1900,
            '3' => 2000,
            _ => 0
        };

        if (century == 0)
        {
            return Fail(NationalIdError.InvalidCentury);
        }

        var year = century + int.Parse(number.AsSpan(1, 2), CultureInfo.InvariantCulture);
        var month = int.Parse(number.AsSpan(3, 2), CultureInfo.InvariantCulture);
        var day = int.Parse(number.AsSpan(5, 2), CultureInfo.InvariantCulture);

        if (month < 1 || month > 12 || day < 1 || day > DateTime.DaysInMonth(year, month))
        {
            return Fail(NationalIdError.InvalidBirthDate);
        }

        var birthDate = new DateOnly(year, month, day);
        var reference = today ?? TodayInEgypt();

        if (birthDate > reference)
        {
            return Fail(NationalIdError.FutureBirthDate);
        }

        var governorateCode = int.Parse(number.AsSpan(7, 2), CultureInfo.InvariantCulture);

        if (!IsGovernorateCode(governorateCode))
        {
            return Fail(NationalIdError.InvalidGovernorate);
        }

        var governorate = (Governorate)governorateCode;
        var gender = (number[12] - '0') % 2 == 1 ? Gender.Male : Gender.Female;

        return new NationalIdResult(NationalIdError.None, new NationalIdInfo(number, birthDate, gender, governorate));
    }

    /// <summary>True when the number passes every structural check.</summary>
    public static bool IsValid(string? input, DateOnly? today = null) => Validate(input, today).IsValid;

    /// <summary>Tries to decode a number.</summary>
    public static bool TryParse(string? input, [NotNullWhen(true)] out NationalIdInfo? info, DateOnly? today = null)
    {
        info = Validate(input, today).Info;
        return info is not null;
    }

    /// <summary>Decodes a number or throws <see cref="FormatException"/> naming the reason it was rejected.</summary>
    public static NationalIdInfo Parse(string? input, DateOnly? today = null)
    {
        var result = Validate(input, today);
        return result.Info ?? throw new FormatException($"Not a valid Egyptian national ID number: {result.Error}.");
    }

    private static NationalIdResult Fail(NationalIdError error) => new(error, null);

    // Assigned governorate codes: 01-04, 11-19, 21-29, 31-35 and 88.
    // A plain switch is cheaper than Enum.IsDefined (no reflection) and, unlike
    // IsDefined, it never accepts the sentinel value Governorate.Unknown (0).
    private static bool IsGovernorateCode(int code) => code is 1 or 2 or 3 or 4
        or 11 or 12 or 13 or 14 or 15 or 16 or 17 or 18 or 19
        or 21 or 22 or 23 or 24 or 25 or 26 or 27 or 28 or 29
        or 31 or 32 or 33 or 34 or 35
        or 88;

    /// <summary>
    /// Converts Arabic-Indic and Persian digits to ASCII digits and removes
    /// whitespace and invisible formatting characters that appear when Arabic
    /// text is copied: spaces, hyphens, tabs, line breaks, non-breaking spaces,
    /// zero-width spaces, byte-order marks and bidi direction marks.
    /// </summary>
    public static string Normalize(string? input)
    {
        if (input is null)
        {
            return string.Empty;
        }

        var sb = new StringBuilder(input.Length);

        foreach (var c in input)
        {
            if (c >= '\u0660' && c <= '\u0669')
            {
                sb.Append((char)('0' + (c - '\u0660')));
            }
            else if (c >= '\u06F0' && c <= '\u06F9')
            {
                sb.Append((char)('0' + (c - '\u06F0')));
            }
            else if (char.IsWhiteSpace(c) || char.GetUnicodeCategory(c) == UnicodeCategory.Format)
            {
                continue;
            }
            else if (c == '-')
            {
                continue;
            }
            else
            {
                sb.Append(c);
            }
        }

        return sb.ToString();
    }
}
