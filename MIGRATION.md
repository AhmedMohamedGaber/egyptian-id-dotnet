# Migrating from 1.x to 2.0

2.0 is a breaking release. The core library, `EgyptianId.AspNetCore` and `EgyptianId.FluentValidation` are all versioned 2.0.0 together. Upgrade all three at once.

Most apps need two or three small changes. Go through the list below.

## 1. Target framework

.NET 6 is dropped. The packages target `net8.0` and `net10.0`.

- On .NET 8 or 10: nothing to do.
- On .NET 6 or 7: stay on 1.x, or move your app to .NET 8 or later.

## 2. `Gender` has a new default value

```csharp
// 1.x
enum Gender { Male = 0, Female = 1 }

// 2.0
enum Gender { Unknown = 0, Male = 1, Female = 2 }
```

`default(Gender)` used to mean `Male` silently. It is now `Unknown`. The validator never returns `Unknown`: it is only the unset value.

What to check:

- Code that stores `Gender` as an integer (database column, cache, JSON number): old `0` (Male) and `1` (Female) now mean `Unknown` and `Male`. Migrate stored numbers (`+1`) or store the enum name as a string.
- `switch` expressions over `Gender` may need an `Unknown` arm.
- `Enum.GetValues<Gender>()` now includes `Unknown`.

## 3. `Governorate` has `Unknown = 0`

`Governorate.Unknown = 0` was added as the default value. Code `00` in a number is still rejected with `InvalidGovernorate`. `Enum.GetValues<Governorate>()` now includes `Unknown`; filter it out when you build dropdowns. `EnglishName()` and `ArabicName()` return a defined value for it.

## 4. Default "today" is Cairo time

`Validate`, `TryParse`, `Age`, `IsAdult`, the JSON converter and the model binder used UTC for "today". They now use `Africa/Cairo` (see `NationalIdValidator.TodayInEgypt()`). This matters around midnight: a person born today in Cairo is no longer rejected as "future" while it is still yesterday in UTC.

If you need another reference date (tests, another time zone), pass it explicitly:

```csharp
NationalIdValidator.Validate(input, today: new DateOnly(2026, 12, 2));
NationalIdInfo.TryParse(input, out var info, today);
services.AddControllers(o => o.AddEgyptianId(today));
```

## 5. FluentValidation: the rule no longer reports empty values

`IsValidEgyptianNationalId()` now skips null and empty values, so a missing value is reported once, not twice. Add `NotEmpty()` for required fields:

```csharp
// 1.x: one rule reported both "required" and "invalid"
RuleFor(x => x.NationalId).IsValidEgyptianNationalId();

// 2.0
RuleFor(x => x.NationalId).NotEmpty().IsValidEgyptianNationalId();
```

FluentValidation itself moved from 11.x to 12.x. Check FluentValidation's own 12.0 upgrade notes if you use other rules.

## 6. Smaller behavior changes

- `NationalIdFormatter.Mask` fully masks input shorter than the visible count. It used to return it in the clear.
- `Normalize` and every method that calls it ignore all whitespace (tabs, line breaks) and Unicode format characters (zero-width space, BOM, bidi marks).
- `NationalIdGenerator.Generate` throws `ArgumentOutOfRangeException` for a future birth date and for `Gender.Unknown` or `Governorate.Unknown`.
- The ASP.NET Core binder's non-digit error message now reads "digits only".

## 7. New in 2.0 (optional)

- `NationalIdInfo.CheckDigit` and `CheckDigitValue`. Display only: digit 14 is not validated because no official algorithm is published.
- `NationalIdValidator.TodayInEgypt()`.
- Explicit reference date for the JSON converter, model binder and `TryParse`.
- An `IsValidEgyptianNationalId()` overload for `NationalIdInfo` properties.

## Trying a prerelease

Release candidates are published as `2.0.0-rc.N`:

```bash
dotnet add package EgyptianId --version 2.0.0-rc.1
```
