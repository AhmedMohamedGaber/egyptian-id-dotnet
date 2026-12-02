# EgyptianId.AspNetCore

[![NuGet](https://img.shields.io/nuget/v/EgyptianId.AspNetCore.svg)](https://www.nuget.org/packages/EgyptianId.AspNetCore)
[![License: MIT](https://img.shields.io/badge/license-MIT-green.svg)](../../LICENSE)

ASP.NET Core integration for [EgyptianId](https://www.nuget.org/packages/EgyptianId):
bind the 14-digit Egyptian national ID number straight to a decoded
`NationalIdInfo` in controllers and minimal APIs.

## Install

```bash
dotnet add package EgyptianId.AspNetCore
```

Targets .NET 8 and .NET 10. The core `EgyptianId` package is included as a
dependency.

## Controllers

```csharp
builder.Services.AddControllers(options => options.AddEgyptianId());
```

Now an action can take the decoded value directly. An invalid number lands in
`ModelState` with the exact reason, and `[ApiController]` turns that into an
automatic 400:

```csharp
[HttpGet("/citizens/{id}")]
public IActionResult Get(NationalIdInfo id)
{
    return Ok(new { id.BirthDate, id.BirthGovernorate, age = id.Age });
}
```

Empty values bind to `null`, so `[Required]` keeps its usual meaning. When
several values are supplied for the same key, the first value wins.

## Reference date

The future-birth check defaults to today in Egypt (Africa/Cairo). Pass an
explicit date when your "today" is defined in another time zone, for example
in tests:

```csharp
builder.Services.AddControllers(options => options.AddEgyptianId(new DateOnly(2026, 11, 26)));
```

## Minimal APIs

Minimal APIs need no setup at all: `NationalIdInfo` implements the `TryParse`
shape that minimal APIs bind from route and query strings.

```csharp
app.MapGet("/citizens/{id}", (NationalIdInfo id) => Results.Ok(id.Age));
```

## What it checks

The number must be 14 digits with a real birth date (not in the future), an
assigned governorate code, and the right gender digit. The check digit
(digit 14) is **not** validated — no official algorithm for it is published.
See the core [README](../../README.md) and [CHANGELOG](../../CHANGELOG.md)
for details and the v2.0.0 breaking changes.

## License

MIT
