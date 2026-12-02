using EgyptianId;
using FluentValidation;

namespace EgyptianId.Integrations.Tests;

public class FluentValidationTests
{
    private const string Valid = "29902140100115";

    private sealed class Person
    {
        public string? NationalId { get; set; }
        public NationalIdInfo? Decoded { get; set; }
    }

    private sealed class PersonValidator : AbstractValidator<Person>
    {
        public PersonValidator(bool allowNullOrEmpty = false)
        {
            if (allowNullOrEmpty)
            {
                RuleFor(x => x.NationalId).IsValidEgyptianNationalId(allowNullOrEmpty);
            }
            else
            {
                // v2: the rule skips null/empty, so NotEmpty owns the missing-value
                // error and a mandatory field reports it exactly once.
                RuleFor(x => x.NationalId).NotEmpty().IsValidEgyptianNationalId(allowNullOrEmpty);
            }
        }
    }

    private sealed class RuleOnlyValidator : AbstractValidator<Person>
    {
        public RuleOnlyValidator()
        {
            RuleFor(x => x.NationalId).IsValidEgyptianNationalId();
        }
    }

    private sealed class DecodedValidator : AbstractValidator<Person>
    {
        public DecodedValidator()
        {
            RuleFor(x => x.Decoded).IsValidEgyptianNationalId();
        }
    }

    [Fact]
    public void A_valid_number_passes()
    {
        var result = new PersonValidator().Validate(new Person { NationalId = Valid });

        Assert.True(result.IsValid);
    }

    [Fact]
    public void Arabic_indic_digits_pass()
    {
        var result = new PersonValidator().Validate(new Person { NationalId = "٢٩٩٠٢١٤٠١٠٠١١٥" });

        Assert.True(result.IsValid);
    }

    [Theory]
    [InlineData("2990214010011", "InvalidLength", "exactly 14 digits")]
    [InlineData("49902140100115", "InvalidCentury", "must start with 2")]
    [InlineData("29902320100115", "InvalidBirthDate", "real birth date")]
    [InlineData("29902149900115", "InvalidGovernorate", "unknown governorate code")]
    [InlineData("2990214010011x", "NonDigit", "digits only")]
    public void An_invalid_number_fails_with_a_precise_message_and_error_code(
        string number, string expectedCode, string expectedMessagePart)
    {
        var result = new PersonValidator().Validate(new Person { NationalId = number });

        var failure = Assert.Single(result.Errors);
        Assert.Equal(expectedCode, failure.ErrorCode);
        Assert.Equal(nameof(Person.NationalId), failure.PropertyName);
        Assert.DoesNotContain("{PropertyName}", failure.ErrorMessage);
        Assert.Contains(expectedMessagePart, failure.ErrorMessage);
    }

    [Fact]
    public void Null_and_empty_fail_by_default_with_exactly_one_error_each()
    {
        var validator = new PersonValidator();

        foreach (var value in new string?[] { null, "", "   " })
        {
            var result = validator.Validate(new Person { NationalId = value });

            Assert.False(result.IsValid);
            Assert.Single(result.Errors);
        }
    }

    [Fact]
    public void The_rule_alone_skips_null_and_empty_and_leaves_them_to_NotEmpty()
    {
        var validator = new RuleOnlyValidator();

        Assert.True(validator.Validate(new Person { NationalId = null }).IsValid);
        Assert.True(validator.Validate(new Person { NationalId = "" }).IsValid);
        Assert.False(validator.Validate(new Person { NationalId = "123" }).IsValid);
    }

    [Fact]
    public void NationalIdInfo_typed_properties_are_supported()
    {
        var validator = new DecodedValidator();
        var valid = NationalIdValidator.Parse(Valid);

        Assert.True(validator.Validate(new Person { Decoded = valid }).IsValid);
        Assert.True(validator.Validate(new Person { Decoded = null }).IsValid);

        var invalid = new NationalIdInfo("123", new DateOnly(1999, 2, 14), Gender.Male, Governorate.Cairo);
        var result = validator.Validate(new Person { Decoded = invalid });

        Assert.False(result.IsValid);
        Assert.Equal("InvalidLength", Assert.Single(result.Errors).ErrorCode);
    }

    [Fact]
    public void Null_and_empty_pass_when_allowed()
    {
        var validator = new PersonValidator(allowNullOrEmpty: true);

        Assert.True(validator.Validate(new Person { NationalId = null }).IsValid);
        Assert.True(validator.Validate(new Person { NationalId = "" }).IsValid);
        Assert.False(validator.Validate(new Person { NationalId = "123" }).IsValid);
    }

    [Fact]
    public void The_display_name_is_used_in_the_message()
    {
        var validator = new InlineValidator<Person>();
        validator.RuleFor(x => x.NationalId)
            .NotEmpty().WithName("الرقم القومي")
            .IsValidEgyptianNationalId();

        var result = validator.Validate(new Person { NationalId = "123" });

        Assert.Contains("الرقم القومي", Assert.Single(result.Errors).ErrorMessage);
    }

    [Fact]
    public void A_future_birth_date_is_reported()
    {
        // 2099-01-01, Cairo
        var result = new PersonValidator().Validate(new Person { NationalId = "39901010100115" });

        var failure = Assert.Single(result.Errors);
        Assert.Equal("FutureBirthDate", failure.ErrorCode);
    }
}
