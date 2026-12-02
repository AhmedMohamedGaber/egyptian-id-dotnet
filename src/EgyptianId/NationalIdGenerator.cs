namespace EgyptianId;

/// <summary>
/// Generates structurally valid national ID numbers for tests and demos.
/// The numbers are random. They are not issued to anyone and the check digit is arbitrary.
/// </summary>
public static class NationalIdGenerator
{
    /// <summary>Generates one number. Pass a seeded <see cref="Random"/> for repeatable output.</summary>
    /// <param name="random">Random source. Defaults to <see cref="Random.Shared"/>.</param>
    /// <param name="gender">Gender to encode. Random when null. <see cref="Gender.Unknown"/> is not accepted.</param>
    /// <param name="governorate">Governorate to encode. Random when null. <see cref="Governorate.Unknown"/> is not accepted.</param>
    /// <param name="birthDate">
    /// Birth date (years 1900 to 2099, and never in the future). Random between
    /// 1960 and 2005 when null — a typical adult range, chosen so generated
    /// numbers are usually adults; pass an explicit date when you need otherwise.
    /// </param>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Thrown when <paramref name="birthDate"/> is outside 1900-2099, is in the
    /// future, or when <paramref name="gender"/> or <paramref name="governorate"/>
    /// is <c>Unknown</c>.
    /// </exception>
    public static string Generate(Random? random = null, Gender? gender = null, Governorate? governorate = null, DateOnly? birthDate = null)
    {
        random ??= Random.Shared;

        if (gender == Gender.Unknown)
        {
            throw new ArgumentOutOfRangeException(nameof(gender), "Gender must be Male or Female, not Unknown.");
        }

        if (governorate == Governorate.Unknown)
        {
            throw new ArgumentOutOfRangeException(nameof(governorate), "Governorate must be an assigned code, not Unknown.");
        }

        var start = new DateOnly(1960, 1, 1);
        var span = new DateOnly(2005, 12, 31).DayNumber - start.DayNumber + 1;
        var date = birthDate ?? start.AddDays(random.Next(span));

        if (date.Year < 1900 || date.Year > 2099)
        {
            throw new ArgumentOutOfRangeException(nameof(birthDate), "Birth year must be between 1900 and 2099.");
        }

        if (date > NationalIdValidator.TodayInEgypt())
        {
            throw new ArgumentOutOfRangeException(nameof(birthDate), "Birth date must not be in the future.");
        }

        var all = Enum.GetValues<Governorate>().Where(g => g != Governorate.Unknown).ToArray();
        var gov = governorate ?? all[random.Next(all.Length)];
        var isMale = (gender ?? (random.Next(2) == 0 ? Gender.Male : Gender.Female)) == Gender.Male;

        var century = date.Year >= 2000 ? 3 : 2;
        var serial = random.Next(1000);
        var genderDigit = random.Next(5) * 2 + (isMale ? 1 : 0);
        var check = random.Next(10);

        return $"{century}{date.Year % 100:D2}{date.Month:D2}{date.Day:D2}{(int)gov:D2}{serial:D3}{genderDigit}{check}";
    }
}
