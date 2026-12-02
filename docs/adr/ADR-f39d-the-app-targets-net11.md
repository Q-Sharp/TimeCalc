---
status: accepted
created: 2026-12-01T21:48Z
summary: "The app and its tests target net11.0, so that they use the same major .NET version."
---

# The app targets .NET 11

## Context and Problem Statement

The app targeted `net10.0`. The development computer has only the SDK and the runtime of .NET 11. A `net10.0` build
that does not contain its runtime needs the .NET 10 runtime. By default, it does not use a runtime with a later major
version. Local builds and tests use the installed runtime. The published app contains its own runtime. Which version
must the app and its tests target?

## Considered Options

- Target `net11.0`
- Keep `net10.0` and set `RollForward` to `Major`
- Keep `net10.0` and also install .NET 10

## Decision Outcome

Chosen option: "Target `net11.0`", because the tests and the published app then use the same major version of .NET.

- With `RollForward` set to `Major`, the tests use .NET 11 on this computer. But the published app contains the
  .NET 10 runtime. The tests then do not use the runtime of the published app.
- A second .NET installation makes the setup of the development computer larger.
- .NET 10 is a release with long-term support (LTS), and .NET 11 has standard-term support (STS). But the support for
  both versions ends on 2028-11-14 ([source][releases]). Thus, the support for .NET 10 does
  not end later than the support for .NET 11.

### Consequences

- Good, because one SDK is sufficient to build, test and publish the app.
- Bad, because a computer that has only the .NET 10 SDK cannot build the app.

[releases]: https://builds.dotnet.microsoft.com/dotnet/release-metadata/releases-index.json
