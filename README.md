# EgyptianId

**English** · [العربية](README.ar.md)

[![NuGet](https://img.shields.io/nuget/v/EgyptianId.svg)](https://www.nuget.org/packages/EgyptianId)
[![Downloads](https://img.shields.io/nuget/dt/EgyptianId.svg)](https://www.nuget.org/packages/EgyptianId)
[![CI](https://github.com/AhmedMohamedGaber/egyptian-id-dotnet/actions/workflows/ci.yml/badge.svg)](https://github.com/AhmedMohamedGaber/egyptian-id-dotnet/actions/workflows/ci.yml)
[![License: MIT](https://img.shields.io/badge/license-MIT-green.svg)](LICENSE)

Offline validation and parsing of the 14-digit Egyptian national ID number (الرقم القومي) for .NET.

Give it a number. Get back the birth date, gender and governorate, or the exact reason it was rejected. No network calls, no dependencies.

> **Upgrading from 1.x?** 2.0 is a breaking release: .NET 6 is dropped, `Gender` and `Governorate` gain `Unknown = 0`, the FluentValidation rule no longer reports empty values, and the default "today" is now Cairo time instead of UTC. See [MIGRATION.md](MIGRATION.md).

## Packages

| Package | NuGet | What it adds |
| --- | --- | --- |
| [EgyptianId](https://www.nuget.org/packages/EgyptianId) | [![NuGet](https://img.shields.io/nuget/v/EgyptianId.svg)](https://www.nuget.org/packages/EgyptianId) | The core: validation, parsing, age, governorates, formatting, JSON converter, test-number generator. Zero dependencies. |
| [EgyptianId.AspNetCore](https://www.nuget.org/packages/EgyptianId.AspNetCore) | [![NuGet](https://img.shields.io/nuget/v/EgyptianId.AspNetCore.svg)](https://www.nuget.org/packages/EgyptianId.AspNetCore) | Model binding for controllers and minimal APIs: bind a request value straight to a decoded `NationalIdInfo`. |
| [EgyptianId.FluentValidation](https://www.nuget.org/packages/EgyptianId.FluentValidation) | [![NuGet](https://img.shields.io/nuget/v/EgyptianId.FluentValidation.svg)](https://www.nuget.org/packages/EgyptianId.FluentValidation) | `IsValidEgyptianNationalId()` rule with a precise message and machine-readable error code per failure. |

All three target .NET 8 and .NET 10.

## Install

```bash
dotnet add package EgyptianId                  # core: validation and parsing
dotnet add package EgyptianId.AspNetCore       # optional: ASP.NET Core model binding
dotnet add package EgyptianId.FluentValidation # optional: FluentValidation rule
```

The integration packages depend on the core, so add only what you use.

## Quick start

```csharp
using EgyptianId;

var result = NationalIdValidator.Validate("29902140100115");

if (result.IsValid)
{
    var info = result.Info!;
    Console.WriteLine(info.BirthDate);                      // 1999-02-14
    Console.WriteLine(info.Gender);                         // Male
    Console.WriteLine(info.BirthGovernorate.ArabicName());  // القاهرة
    Console.WriteLine(info.BirthGovernorate.EnglishName()); // Cairo
    Console.WriteLine(info.Age);                            // completed years today
    Console.WriteLine(info.IsAdult());                      // true
    Console.WriteLine(info.Masked);                         // **********0115
    Console.WriteLine(info.Formatted);                      // 2 990214 01 0011 5
}
else
{
    Console.WriteLine(result.Error); // Empty, NonDigit, InvalidLength, InvalidCentury, ...
}
```

## Features

- **Arabic and Persian digits.** `٢٩٩٠٢١٤٠١٠٠١١٥` works as is. Spaces, hyphens, non-breaking spaces and the invisible direction marks that come with copied Arabic text are ignored.
- **Exact error reasons.** `Empty`, `NonDigit`, `InvalidLength`, `InvalidCentury`, `InvalidBirthDate`, `FutureBirthDate`, `InvalidGovernorate`.
- **Decoded data.** Birth date, gender, governorate (Arabic and English names), age on any date, `IsAdult`.
- **Safe to log.** `Masked` hides all but the last four digits.
- **Validation attribute.** `[EgyptianNationalId]` for ASP.NET, Blazor and any DataAnnotations model.
- **ASP.NET Core model binding.** Controllers and minimal APIs can take `NationalIdInfo` directly.
- **FluentValidation rule.** One call, precise messages, error codes you can localize.
- **System.Text.Json built in.** `NationalIdInfo` round-trips as the plain 14-digit string, no setup.
- **Test data generator.** `NationalIdGenerator` makes valid random numbers, repeatable with a seed.
- **Output helpers.** `NationalIdFormatter.ToArabicIndicDigits`, `Mask`, `Format`.
- **Tested.** Unit tests cover every error, leap days, age edges, Arabic input, the generator and every integration. CI runs on every push.

## ASP.NET and DataAnnotations

```csharp
public class RegisterRequest
{
    [Required]
    [EgyptianNationalId]
    public string? NationalId { get; set; }
}
```

Null and empty values pass the attribute, so add `[Required]` when the field is mandatory.

## ASP.NET Core model binding

Package `EgyptianId.AspNetCore`.

```csharp
builder.Services.AddControllers(options => options.AddEgyptianId());
```

Now an action can take the decoded value directly. An invalid number lands in `ModelState` with the exact reason, and `[ApiController]` turns that into an automatic 400:

```csharp
[HttpGet("/citizens/{id}")]
public IActionResult Get(NationalIdInfo id)
{
    return Ok(new { id.BirthDate, id.BirthGovernorate, age = id.Age });
}
```

Minimal APIs need no setup at all: `NationalIdInfo` implements the `TryParse` shape that minimal APIs bind from route and query strings.

```csharp
app.MapGet("/citizens/{id}", (NationalIdInfo id) => Results.Ok(id.Age));
```

## FluentValidation

Package `EgyptianId.FluentValidation`.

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

Each failure message names the exact reason ("must be exactly 14 digits", "has an unknown governorate code", ...) and `ErrorCode` carries the `NationalIdError` name, so an Arabic UI can map codes to its own wording. Pass `allowNullOrEmpty: true` for optional fields.

## JSON

No setup. `NationalIdInfo` carries its converter, so `System.Text.Json` serializes it as the 14-digit string and reads it back, validated:

```csharp
var json = JsonSerializer.Serialize(info);                    // "29902140100115"
var back = JsonSerializer.Deserialize<NationalIdInfo>(json);  // throws JsonException when invalid
```

## Generate test numbers

```csharp
var number = NationalIdGenerator.Generate();
var seeded = NationalIdGenerator.Generate(new Random(42), Gender.Female, Governorate.Giza, new DateOnly(2001, 9, 5));
```

These numbers are random. They are not issued to anyone.

## What it checks

| Digits | Meaning | Rule |
| --- | --- | --- |
| 1 | Century | `2` = 1900s, `3` = 2000s |
| 2-7 | Birth date (YYMMDD) | Must be a real calendar date, not in the future |
| 8-9 | Governorate | Must be an assigned code (01-04, 11-19, 21-29, 31-35, 88) |
| 10-13 | Serial | Digit 13 is odd for male, even for female |
| 14 | Check digit | **Not checked** |

## Limits

- The check digit has no officially published algorithm, so this library does not validate it. A number that passes here has the right structure. It is not proof the number was issued to anyone.

### Why digit 14 is not validated

No official algorithm for the check digit (digit 14) is published. Community
Mod-11 algorithms are unverified: one was tested against the example number
`29902140100115` and produced a different check digit than the number actually
carries, so implementing it would reject real numbers. Until an official
source is found, digit 14 is exposed as `NationalIdInfo.CheckDigit` for
display only and is never validated. If you know an official source, please
open an issue at <https://github.com/AhmedMohamedGaber/egyptian-id-dotnet/issues>.

- The default reference date for the future-birth check is **today in Egypt
  (Africa/Cairo)**, not UTC, so a person born "today" in Cairo is never
  rejected just because it is still yesterday in UTC. Pass an explicit `today`
  to `Validate` (or to the JSON converter / model binder) when your "today"
  is defined in another time zone.
- Do not use this as identity verification. Use it to catch typos early in forms and imports.
- Treat national ID numbers as personal data. Mask them in logs.

## API

- `NationalIdValidator.Validate(string?, DateOnly? today = null)` returns `NationalIdResult` (`IsValid`, `Error`, `Info`). The default `today` is today in Egypt (Africa/Cairo); see `NationalIdValidator.TodayInEgypt()`.
- `NationalIdValidator.IsValid`, `TryParse`, `Parse` (throws `FormatException`), `Normalize`, `TodayInEgypt`.
- `NationalIdInfo`: `Number`, `BirthDate`, `Gender`, `BirthGovernorate`, `CheckDigit` (digit 14, exposed only — not validated), `Age`, `AgeOn(DateOnly)`, `IsAdult(DateOnly?)`, `Masked`, `Formatted`, plus `NationalIdInfo.TryParse` for minimal API binding.
- `Governorate.ArabicName()`, `Governorate.EnglishName()`.
- `NationalIdFormatter.Mask`, `Format`, `ToArabicIndicDigits`.
- `NationalIdGenerator.Generate`.
- `EgyptianNationalIdAttribute`.
- `NationalIdInfoJsonConverter` (already registered on `NationalIdInfo`).
- `EgyptianId.AspNetCore`: `NationalIdInfoModelBinder`, `NationalIdInfoModelBinderProvider`, `MvcOptions.AddEgyptianId()`.
- `EgyptianId.FluentValidation`: `IsValidEgyptianNationalId(allowNullOrEmpty: false)` — pair with `NotEmpty()` for mandatory fields; the rule itself skips null/empty values. Also available for `NationalIdInfo`-typed properties.

## Build and test

```bash
dotnet test EgyptianId.sln
```

See [CHANGELOG.md](CHANGELOG.md) for the v2.0.0 breaking changes, and
[CONTRIBUTING.md](CONTRIBUTING.md) for how to contribute.

## Contributing

Issues and PRs are welcome. If you know of an official source for the check digit, please open an issue with the link.

## License

MIT
