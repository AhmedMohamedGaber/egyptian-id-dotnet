namespace EgyptianId.Tests;

/// <summary>Tests added for the v2.0.0 fixes.</summary>
public class V2FixesTests
{
    private const string Sample = "29902140100115";
    private static readonly DateOnly Today = new(2026, 11, 26);

    [Fact]
    public void Mask_fully_masks_a_short_input_instead_of_leaking_it()
    {
        Assert.Equal("***", NationalIdFormatter.Mask("123"));
        Assert.Equal("**", NationalIdFormatter.Mask("12"));
        Assert.Equal("*2345", NationalIdFormatter.Mask("12345"));
        Assert.Equal(string.Empty, NationalIdFormatter.Mask(null));
        Assert.Equal("**********0115", NationalIdFormatter.Mask(Sample));
    }

    [Theory]
    [InlineData("2990214\t0100115")]
    [InlineData("2990214\r\n0100115")]
    [InlineData("2990214\u200B0100115")]
    [InlineData("\uFEFF29902140100115")]
    [InlineData("2990214\u00A00100115")]
    public void Normalize_ignores_tab_line_breaks_zero_width_space_bom_and_nbsp(string input)
    {
        Assert.Equal(Sample, NationalIdValidator.Normalize(input));
        Assert.True(NationalIdValidator.IsValid(input, Today));
    }

    [Fact]
    public void Generator_rejects_a_future_birth_date()
    {
        var tomorrow = NationalIdValidator.TodayInEgypt().AddDays(1);

        Assert.Throws<ArgumentOutOfRangeException>(() =>
            NationalIdGenerator.Generate(birthDate: tomorrow));
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            NationalIdGenerator.Generate(birthDate: new DateOnly(2099, 1, 1)));
    }

    [Fact]
    public void Generator_rejects_unknown_gender_and_governorate()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            NationalIdGenerator.Generate(gender: Gender.Unknown));
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            NationalIdGenerator.Generate(governorate: Governorate.Unknown));
    }

    [Fact]
    public void AgeOn_handles_a_leap_day_birthday()
    {
        var info = NationalIdValidator.Parse("30002290100115", Today);

        Assert.Equal(new DateOnly(2000, 2, 29), info.BirthDate);
        Assert.Equal(23, info.AgeOn(new DateOnly(2024, 2, 28)));
        Assert.Equal(24, info.AgeOn(new DateOnly(2024, 2, 29)));
        Assert.Equal(24, info.AgeOn(new DateOnly(2025, 2, 27)));
        Assert.Equal(25, info.AgeOn(new DateOnly(2025, 2, 28)));
    }

    [Fact]
    public void TodayInEgypt_is_close_to_the_utc_date()
    {
        var egypt = NationalIdValidator.TodayInEgypt();
        var utc = DateOnly.FromDateTime(DateTime.UtcNow);

        Assert.True(Math.Abs(egypt.DayNumber - utc.DayNumber) <= 1);
    }

    [Fact]
    public void A_birth_date_of_today_in_cairo_is_valid_by_default()
    {
        var today = NationalIdValidator.TodayInEgypt();
        var number = $"3{today:yyMMdd}01" + "001" + "1" + "5";

        Assert.Equal(14, number.Length);
        Assert.True(NationalIdValidator.IsValid(number));
    }

    [Fact]
    public void A_birth_date_of_tomorrow_in_cairo_is_rejected_by_default()
    {
        var tomorrow = NationalIdValidator.TodayInEgypt().AddDays(1);
        var number = $"3{tomorrow:yyMMdd}01" + "001" + "1" + "5";

        Assert.Equal(NationalIdError.FutureBirthDate, NationalIdValidator.Validate(number).Error);
    }

    [Fact]
    public void Gender_has_explicit_values_and_unknown_is_the_default()
    {
        Assert.Equal(0, (int)Gender.Unknown);
        Assert.Equal(1, (int)Gender.Male);
        Assert.Equal(2, (int)Gender.Female);
        Assert.Equal(Gender.Unknown, default(Gender));
    }

    [Fact]
    public void Governorate_code_zero_is_rejected()
    {
        var result = NationalIdValidator.Validate("29902140000115", Today);

        Assert.Equal(NationalIdError.InvalidGovernorate, result.Error);
        Assert.Equal(Governorate.Unknown, default(Governorate));
        Assert.Equal("Unknown", Governorate.Unknown.EnglishName());
        Assert.Equal("غير معروف", Governorate.Unknown.ArabicName());
    }

    [Fact]
    public void EnglishName_is_explicit_for_every_governorate()
    {
        Assert.Equal("Cairo", Governorate.Cairo.EnglishName());
        Assert.Equal("Kafr El Sheikh", Governorate.KafrElSheikh.EnglishName());
        Assert.Equal("Beni Suef", Governorate.BeniSuef.EnglishName());
        Assert.Equal("North Sinai", Governorate.NorthSinai.EnglishName());
        Assert.Equal("Outside Egypt", Governorate.OutsideRepublic.EnglishName());

        foreach (var g in Enum.GetValues<Governorate>())
        {
            if (g == Governorate.Unknown)
            {
                continue;
            }

            Assert.NotEmpty(g.EnglishName());
        }
    }

    [Fact]
    public void CheckDigit_is_exposed_but_not_validated()
    {
        var info = NationalIdValidator.Parse(Sample, Today);

        Assert.Equal('5', info.CheckDigit);
        Assert.Equal(5, info.CheckDigitValue);

        // Same number with a different 14th digit still passes: digit 14 is
        // not validated because no official algorithm is published.
        Assert.True(NationalIdValidator.IsValid("29902140100119", Today));
    }

    [Fact]
    public void IsAdult_without_a_date_uses_today_in_egypt()
    {
        var adult = NationalIdValidator.Parse("30506302100227", Today);

        Assert.True(adult.IsAdult());
    }
}
