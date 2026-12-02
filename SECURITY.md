# Security Policy

## Supported versions

| Version | Supported |
| --- | --- |
| 2.x | ✅ |
| 1.x | ❌ (please upgrade; 1.x targets .NET versions that are out of support) |

## Reporting a vulnerability

If you find a security issue in EgyptianId, please open a GitHub issue in this
repository and label it `security`, or contact the maintainer through the
repository. Do not include real national ID numbers in any report — use
numbers from `NationalIdGenerator` instead.

## What this library does with your data

EgyptianId is fully offline: it makes no network calls and sends no data
anywhere. It only parses the number you pass it.

National ID numbers are personal data. Do not log them in full: use
`NationalIdInfo.Masked` (which hides all but the last four digits) in logs
and screens, and never store numbers you do not need.

## Scope

This library validates the *structure* of a national ID number. It is not
identity verification: a structurally valid number is not proof that the
number was issued to anyone, and the check digit (digit 14) is not validated
because no official algorithm for it is published.
