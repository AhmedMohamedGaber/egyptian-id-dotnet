# Contributing

Thanks for helping improve EgyptianId. Issues and pull requests are welcome.

## Getting started

```bash
dotnet test EgyptianId.sln
```

The solution targets .NET 8 and .NET 10 (tests run on .NET 10). The SDK version
is pinned in `global.json`.

## Rules for pull requests

- **Do not change public API casually.** The core package is a library: adding
  members is fine, changing or removing them is a breaking change and needs a
  major version bump and a CHANGELOG entry.
- **Add a test for every fix.** A bug fix without a failing-then-passing test
  will be asked for one.
- **Keep the core dependency-free.** `EgyptianId` must stay zero-dependency.
  Integrations go in their own packages (`EgyptianId.AspNetCore`,
  `EgyptianId.FluentValidation`).
- **Run the checks CI runs before pushing:**
  ```bash
  dotnet format --verify-no-changes EgyptianId.sln
  dotnet test EgyptianId.sln --configuration Release
  ```
- **Update the CHANGELOG.** Add your change under an `Unreleased` section at
  the top of `CHANGELOG.md`.
- **Never commit real national ID numbers.** Use `NationalIdGenerator` for
  test data, and mask numbers in logs and screenshots.

## The check digit (digit 14)

Do **not** submit a PR implementing a check-digit algorithm unless you can link
an official published source for it. Community Mod-11 algorithms are
unverified: one was tested against the example number `29902140100115` and
produced a different check digit than the number actually carries. See
"Why digit 14 is not validated" in `CHANGELOG.md` and the README.

## Releasing

Releases are made by tagging `main` with `v<version>` (for example `v2.0.0`).
The version in `Directory.Build.props` must match the tag exactly — the
publish workflow checks this and refuses to publish on a mismatch. The
workflow then runs the tests, packs all three packages and pushes them to
NuGet via OIDC trusted publishing.
