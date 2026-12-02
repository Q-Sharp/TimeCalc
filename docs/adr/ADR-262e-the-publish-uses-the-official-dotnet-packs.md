---
status: accepted
created: 2026-12-01T23:09Z
summary: "The publish uses the official .NET packs, so the Linux app does not need files from Homebrew."
---

# The publish uses the official .NET packs

## Context and Problem Statement

The published app contains the .NET runtime. The SDK gets this runtime and the host of the app from packs. A Homebrew
SDK contains its own packs for `linux-x64`. An app that uses these packs has the loader
`/home/linuxbrew/.linuxbrew/lib/ld.so` and library paths of Homebrew. It probably does not start on a computer without
Homebrew. Which packs must the publish use?

The original project already had two publish properties that select the official packs. Nobody wrote the reason for
them. The publish also gives no warnings without them. Thus, an earlier change deleted them. Until a later change
added them again, the Linux app had the Homebrew loader.

## Considered Options

- Use the official packs from NuGet, with an empty `NetCoreTargetingPackRoot` and with
  `AllowMissingPrunePackageData` set to `true`
- Use the packs of the installed SDK

## Decision Outcome

Chosen option: "Use the official packs from NuGet", because the Linux app then has the loader
`/lib64/ld-linux-x86-64.so.2`. In a check of this app, it contained no Homebrew path.

- With the packs of the Homebrew SDK, the Linux app has the Homebrew loader.
- `NetCoreTargetingPackRoot` and `AllowMissingPrunePackageData` are both necessary. With only `NetCoreTargetingPackRoot`, the publish failed with `NETSDK1226`. With only
  `AllowMissingPrunePackageData`, the app had the Homebrew loader.

### Consequences

- Good, because the Linux app does not need files from Homebrew. Nobody started it on a computer without Homebrew.
- Bad, because the properties also apply to an official SDK. The publish then downloads the packs. It also has no data
  to exclude packages that .NET already contains. In a check with the Homebrew SDK, the restore contained one more
  package (`System.IO.Pipelines`). The published app did not contain the DLL of this package.
- Bad, because the build and the tests cannot find the fault. The development computer has Homebrew. Thus, an app
  with the Homebrew loader also starts there. The CI does not use the Homebrew SDK, so it cannot show this fault. After each change to the publish, use `readelf -l` to check the loader.
