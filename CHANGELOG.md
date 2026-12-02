# Changelog

All notable changes to the EgyptianId packages are documented here.
The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/).

## [2.0.0] - 2026-12-02

### Breaking changes

- **Targets:** .NET 6 is dropped. All three packages now target .NET 8 and .NET 10
  (.NET 10 is the current LTS). Test projects target .NET 10 only.
- **Gender:** explicit values — `Unknown = 0`, `Male = 1`, `Female = 2`.
- **Governorate:** added an explicit `Unknown = 0` member. Code `00` is still
  rejected as `InvalidGovernorate`.
- **FluentValidation:** upgraded from 11.11.0 to 12.2.0.
- **Default reference date:** `Validate`, `Age`, `IsAdult`, the JSON converter
  and the model binder now default to **today in Egypt (Africa/Cairo)** instead
  of UTC.

### Added

- `NationalIdInfo.CheckDigit` / `CheckDigitValue`: digit 14, exposed for
  display only. It is deliberately **not** validated.
- `NationalIdValidator.TodayInEgypt()`: today's date in Egypt.
- `CHANGELOG.md`, `CONTRIBUTING.md`, `SECURITY.md`.
- Per-package READMEs for `EgyptianId.AspNetCore` and
  `EgyptianId.FluentValidation`.
- `Directory.Build.props`, `Directory.Build.targets`, `global.json`,
  `.editorconfig`, CodeQL and Dependabot.

### Fixed

- `NationalIdFormatter.Mask` fully masks short inputs instead of returning
  them in the clear (`Mask("123")` is now `"***"`).
- `Normalize` now ignores all whitespace and all Unicode format characters.
- `NationalIdGenerator.Generate` now rejects future birth dates.
- `Governorate.EnglishName()` is an explicit switch, no per-call regex.
- Model binder error for non-digits now reads "digits only".
