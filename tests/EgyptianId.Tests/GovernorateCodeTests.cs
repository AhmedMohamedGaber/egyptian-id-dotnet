namespace EgyptianId.Tests;

public class GovernorateCodeTests
{
    private static readonly DateOnly Today = new(2026, 11, 26);

    [Fact]
    public void Validator_accepts_exactly_the_codes_the_Governorate_enum_defines()
    {
        var defined = Enum.GetValues<Governorate>()
            .Where(g => g != Governorate.Unknown)
            .Select(g => (int)g)
            .ToHashSet();

        for (var code = 0; code <= 99; code++)
        {
            var result = NationalIdValidator.Validate($"2990214{code:D2}00115", Today);

            if (defined.Contains(code))
            {
                Assert.True(result.IsValid, $"Code {code:D2} is in the enum but was rejected: {result.Error}.");
                Assert.Equal((Governorate)code, result.Info!.BirthGovernorate);
            }
            else
            {
                Assert.Equal(NationalIdError.InvalidGovernorate, result.Error);
            }
        }
    }
}
