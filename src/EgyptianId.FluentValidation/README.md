# EgyptianId.FluentValidation

[![NuGet](https://img.shields.io/nuget/v/EgyptianId.FluentValidation.svg)](https://www.nuget.org/packages/EgyptianId.FluentValidation)
[![License: MIT](https://img.shields.io/badge/license-MIT-green.svg)](../../LICENSE)

FluentValidation rule for [EgyptianId](https://www.nuget.org/packages/EgyptianId):
one call validates the 14-digit Egyptian national ID number with a precise
message and a machine-readable error code per failure.

## Install

```bash
dotnet add package EgyptianId.FluentValidation
```

Targets .NET 8 and .NET 10. Requires FluentValidation 12.x. The core
`EgyptianId` package is included as a dependency.

## Usage

```csharp
using FluentValidation;

public class RegisterRequestValidator : AbstractValidator<RegisterRequest>
{
    public RegisterRequestValidator()
    {
        RuleFor(x => x.NationalId).NotEmpty().IsValidEgyptianNationalId();
    }
}
```

Pair the rule with `NotEmpty()` for mandatory fields: the rule itself skips
null and empty values, so a missing value is reported exactly once. For
optional fields, use the rule on its own — null and empty values pass.

```csharp
RuleFor(x => x.NationalId).IsValidEgyptianNationalId(); // optional field
```

## NationalIdInfo properties

The rule also works on already-decoded properties:

```csharp
RuleFor(x => x.Decoded).IsValidEgyptianNationalId();
```

## Error messages and codes

Each failure message names the exact reason ("must be exactly 14 digits",
"has an unknown governorate code", ...) and `ErrorCode` carries the
`NationalIdError` name (`InvalidLength`, `InvalidCentury`,
`InvalidBirthDate`, `FutureBirthDate`, `InvalidGovernorate`, `NonDigit`),
so an Arabic UI can map codes to its own wording.

## What it checks

The number must be 14 digits with a real birth date (not in the future), an
assigned governorate code, and the right gender digit. The check digit
(digit 14) is **not** validated — no official algorithm for it is published.
See the core [README](../../README.md) and [CHANGELOG](../../CHANGELOG.md)
for details and the v2.0.0 breaking changes.

## License

MIT
