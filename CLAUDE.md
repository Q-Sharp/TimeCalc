# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project Overview

TimeCalc is a small cross-platform Avalonia desktop app (`net10.0`, single project, no tests). It provides two tools in a tabbed window: a date/time difference calculator and a countdown timer. It was ported from WinForms (git history before mid-2026) and runs on Linux, Windows, and macOS.

## Build & Run

The .NET 10 SDK on this machine comes from Homebrew and is NOT on PATH in non-interactive shells — use the full path:

- Build: `/home/linuxbrew/.linuxbrew/bin/dotnet build`
- Run: `/home/linuxbrew/.linuxbrew/bin/dotnet run`

## Architecture

- `Program.cs` — Avalonia entry point (`BuildAvaloniaApp().StartWithClassicDesktopLifetime`).
- `App.axaml(.cs)` — application bootstrap (Semi.Avalonia theme, `xmlns:semi="https://irihi.tech/semi"`), sets `MainWindow`.
- `MainWindow.axaml(.cs)` — main window; only hosts a `TabControl` with two tabs, each filled by a UserControl from `Views/`:
  - `TimeCalcView` (tab "Calc") — computes the difference between two date/time pairs, or adds hours/minutes to the start time.
  - `TimerView` (tab "Timer") — countdown from a start time plus hours/minutes; the Start button doubles as the countdown display. When expired, `AlertSound.Play()` loops every 10 s until the user presses Stop (cancellation via `CancellationTokenSource`, not UI state).
- Views use plain code-behind (no MVVM): named controls (`x:Name`) are accessed directly, event handlers are wired in the `.axaml` files.
- `TimeCalcView` uses a `_lock` flag to prevent re-entrancy, since the `Init`/`Result` property setters themselves update the DatePicker/TimePicker controls and would otherwise re-trigger the change handlers.
- `AlertSound.cs` — platform-dependent alarm playback: PowerShell + `chimes.wav` on Windows, `afplay` on macOS, `paplay`/`pw-play`/`aplay` with freedesktop system sounds on Linux; silently no-ops if nothing is available.
- Avalonia 12: `TextBox` placeholder property is `PlaceholderText` (the old `Watermark` name is obsolete).

## Technical Decisions

- `docs/adr/` holds one record per technical decision. Before you change the architecture, the target framework, a dependency or the build and test setup, check the records. `docs/adr/README.md` gives the commands that list them.
- Use the `adr` skill to write, change or supersede a record. A record stays `proposed` until the user approves it.
- Use the `asd-ste100` skill in Strict mode for each record.
