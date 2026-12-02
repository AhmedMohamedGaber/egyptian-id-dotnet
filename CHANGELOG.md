# Changelog

All notable changes to the EgyptianId packages are documented here.
The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/).

## [2.0.0] - 2026-12-02

Prerelease builds are published as `2.0.0-rc.N` (tag `v2.0.0-rc.N`); the version
is `VersionPrefix` in `Directory.Build.props` plus the tag's suffix.

See [MIGRATION.md](MIGRATION.md) for upgrade steps from 1.x.

### Breaking changes

- **Targets:** .NET 6 is dropped. All three packages now target .NET 8 and .NET 10
  (.NET 10 is the current LTS). Test projects target .NET 10 only.
- **Gender:** explicit values — `Unknown = 0`, `Male = 1`, `Female = 2`.
  Previously `Male` was implicitly `0`, so `default(Gender)` silently meant
  "male". `default(Gender)` is now `Unknown`.
- **Governorate:** added an explicit `Unknown = 0` member. Code `00` is still
  rejected as `InvalidGovernorate`.
- **FluentValidation:** upgraded from 11.11.0 to 12.2.0.
- **FluentValidation rule:** `IsValidEgyptianNationalId()` no longer reports
  null or empty values itself. Pair it with `NotEmpty()` for mandatory fields,
  so a missing value is reported exactly once instead of twice.
- **Default reference date:** `Validate`, `Age`, `IsAdult`, the JSON converter
  and the model binder now default to **today in Egypt (Africa/Cairo)** instead
  of UTC. A person born "today" in Cairo is no longer rejected near midnight.
  Pass an explicit `today` when your "today" is defined in another time zone.

### Added

- `NationalIdInfo.CheckDigit` / `CheckDigitValue`: digit 14, exposed for
  display only. It is deliberately **not** validated (see below).
- `NationalIdValidator.TodayInEgypt()`: today's date in Egypt.
- `NationalIdInfo.TryParse(string, out NationalIdInfo?, DateOnly?)` overload
  with an explicit reference date.
- `NationalIdInfoJsonConverter(DateOnly? today)` and
  `NationalIdInfoModelBinder(DateOnly? today)` /
  `NationalIdInfoModelBinderProvider(DateOnly? today)` /
  `MvcOptions.AddEgyptianId(options, today)` — the reference date can now be
  threaded through the JSON converter and model binding.
- `IsValidEgyptianNationalId()` overload for `NationalIdInfo`-typed properties.
- `EgyptianNationalIdAttribute` now accepts `NationalIdInfo` values and its
  framework validation result names the exact rejection reason.
- `CHANGELOG.md`, `CONTRIBUTING.md`, `SECURITY.md`.
- Per-package READMEs for `EgyptianId.AspNetCore` and
  `EgyptianId.FluentValidation`.
- `Directory.Build.props` (central `Version`/`Authors`/`LangVersion`,
  `TreatWarningsAsErrors`), `Directory.Build.targets` (restores the package
  icon from `assets/icon.base64` when `icon.png` is missing, so a local
  `dotnet pack` no longer produces a package with a silently missing icon),
  `global.json` (pins the .NET 10 SDK), `.editorconfig`, CodeQL and Dependabot.
- CI now checks formatting (`dotnet format --verify-no-changes`) and collects
  code coverage; the publish workflow verifies the git tag matches the package
  version before pushing to NuGet.

### Fixed

- `NationalIdFormatter.Mask` fully masks short inputs instead of returning
  them in the clear (`Mask("123")` is now `"***"`).
- `Normalize` now ignores all whitespace (tabs, line breaks) and all Unicode
  format characters (zero-width space U+200B, BOM U+FEFF, bidi marks), not just
  a hand-written list.
- `NationalIdGenerator.Generate` now rejects future birth dates with
  `ArgumentOutOfRangeException`, rejects `Gender.Unknown` /
  `Governorate.Unknown`, and never generates the `Unknown` governorate. The
  default random range (1960–2005) is now documented as a typical adult range.
- `Governorate.EnglishName()` no longer runs a regex on every call; it is an
  explicit switch like `ArabicName()`, with a defined result for `Unknown`.
- Model binder error for non-digits now reads "digits only" (was the informal
  "digits only, please"); `Describe` now covers `Empty`.
- `Validate` no longer uses `Enum.IsDefined` (reflection) for governorate
  codes; a switch also guarantees code `00` is rejected.
- The FluentValidation rule no longer double-reports a missing value when
  combined with `NotEmpty()`.

### Why digit 14 is not validated

No official algorithm for the check digit (digit 14) is published. Community
Mod-11 algorithms are unverified: one was tested against the example number
`29902140100115` and produced a different check digit than the number actually
carries, so implementing it would reject real numbers. Until an official source
is found, digit 14 is exposed as `CheckDigit` but never validated. If you know
an official source, please open an issue at
<https://github.com/AhmedMohamedGaber/egyptian-id-dotnet/issues>.

## [1.2.0] - 2026-11-30

- `System.Text.Json` converter registered on `NationalIdInfo` (round-trips as
  the 14-digit string), `NationalIdInfo.TryParse` for minimal API binding.
- New integration packages: `EgyptianId.AspNetCore` (model binding) and
  `EgyptianId.FluentValidation` (`IsValidEgyptianNationalId` rule).

## [1.0.0] - 2026-11-26

- Initial release: offline validation and parsing of the Egyptian national ID
  number, governorate names in Arabic and English, age helpers, formatting,
  test-number generator and the `EgyptianNationalId` attribute.
