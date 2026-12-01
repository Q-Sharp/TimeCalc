---
status: proposed
created: 2026-12-01T21:50Z
summary: "UI tests use Avalonia.Headless directly, because its xUnit adapter fails with xunit.v3 4.0.3."
relates-to: ["ADR-9097"]
---

# UI tests use Avalonia.Headless without an xUnit adapter

## Context and Problem Statement

The headless UI tests need a dispatcher and an Avalonia app. The package `Avalonia.Headless.XUnit` is an adapter that
supplies both of them to xUnit tests. The project uses the latest stable version of each package. These versions are
12.2.1 for the adapter and 4.0.3 for `xunit.v3`. Version 12.2.1 of the adapter depends on
`xunit.v3.extensibility.core` 3.2.2. How must the tests start Avalonia?

## Considered Options

- Use `Avalonia.Headless` without an adapter
- Use `Avalonia.Headless.XUnit` 12.2.1 with `xunit.v3` 4.0.3
- Use `Avalonia.Headless.XUnit` 12.2.1 with an older version of `xunit.v3`

## Decision Outcome

Chosen option: "Use `Avalonia.Headless` without an adapter", because it works with the latest version of each package.

- A test project with the adapter and `xunit.v3` 4.0.3 compiled without warnings. But its UI test failed with
  `MissingMethodException`. A test without the adapter passed in the same project.
- An older version of `xunit.v3` does not agree with the requirement of the user.

### Consequences

- Good, because the tests do not depend on the internal methods of xUnit that the adapter uses.
- Bad, because the test project must manage the headless session. All the UI tests use one session and do not run in
  parallel. The session must stop with `DisposeAsync`, because `Dispose` blocked the test process.
- Bad, because the tests must send their UI code to `HeadlessUnitTestSession.Dispatch` as a lambda. If an asynchronous
  lambda returns no value, this method can hide a failed assertion. Each of these lambdas must return a value.
