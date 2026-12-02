# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project Overview

TimeCalc is a small Avalonia desktop app for `net11.0`. It has code for Linux, Windows and macOS, but only Linux is tested on this computer. `README.md` describes the functions and the limits. Its window has two tabs. One tab calculates the difference between two dates and times. The other tab is a countdown timer. Before mid-2026, the app used WinForms (see the Git history).

`TimeCalc.slnx` contains two projects:

- `src/TimeCalc/` is the app.
- `tests/TimeCalc.Tests/` contains unit tests, headless UI tests and process tests. They use xUnit v3 on Microsoft.Testing.Platform.

## Build, Run, Test & Publish

The .NET 11 SDK on this machine comes from Homebrew and is NOT on PATH in non-interactive shells. Use the full path. Run each command from the root of the repository:

- Build: `/home/linuxbrew/.linuxbrew/bin/dotnet build TimeCalc.slnx`
- Run: `/home/linuxbrew/.linuxbrew/bin/dotnet run --project src/TimeCalc/TimeCalc.csproj`
- Test: `/home/linuxbrew/.linuxbrew/bin/dotnet test --solution TimeCalc.slnx`
- Publish for `linux-x64`: `/home/linuxbrew/.linuxbrew/bin/dotnet publish src/TimeCalc/TimeCalc.csproj -c Release`
- Publish for `win-x64`: Add `-r win-x64` to the publish command.
- Keep `NetCoreTargetingPackRoot` (empty) and `AllowMissingPrunePackageData` in the publish properties. Without them, the Homebrew SDK uses its own .NET packs. The Linux app then needs files from Homebrew. This fault causes no warning and no test failure on this computer. (→ ADR-262e)
- After each change to the publish, check the loader: `readelf -l src/TimeCalc/bin/Release/net11.0/linux-x64/publish/TimeCalc | grep interpreter`. The result must contain `/lib64/ld-linux-x86-64.so.2`, and not `linuxbrew`.
- The publish removes unused code (`PublishTrimmed`) and ignores IL2104. The Ursa theme uses reflection bindings only in the templates of `NumericUpDown` and `RangeSlider`. Before you use one more Ursa control, publish one time with `-p:TrimmerSingleWarn=false -p:TreatWarningsAsErrors=false` and read the detailed IL warnings (→ ADR-5c16).
- Check the code style: `/home/linuxbrew/.linuxbrew/bin/dotnet format TimeCalc.slnx --verify-no-changes`. The build does not find each style fault.

`.github/workflows/ci.yml` builds and tests the app, checks the code style, publishes the app and starts it on Ubuntu. It does not check the loader and does not upload files. An upload or a release must include `THIRD-PARTY-NOTICES.md` and the folder `third-party-licenses`. After each package update, check this list and the licence texts again.

## Architecture

The paths in this section start at `src/TimeCalc/`.

- `Program.cs` — Avalonia entry point (`BuildAvaloniaApp().StartWithClassicDesktopLifetime`).
- `App.axaml(.cs)` — application bootstrap (Semi.Avalonia theme, `xmlns:semi="https://irihi.tech/semi"`), sets `MainWindow`.
- `MainWindow.axaml(.cs)` — main window. It has the language buttons `rbGerman` and `rbEnglish` and the theme button `btnTheme` at the top right. It applies and saves the language and the theme. It hosts a `TabControl` with two tabs, each filled by a UserControl from `Views/`:
  - `TimeCalcView` (tab "Calc") — computes the difference between two date/time pairs, or adds hours/minutes to the start time. It uses local clock times and full minutes.
  - `TimerView` (tab "Timer") — countdown from a start time plus hours and minutes. The Start button also shows the countdown.
    - The start follows the clock until the user changes it. A timer uses this start one time, and after a stop, the start follows the clock again. If the user changes the start during the countdown or the alarm, the next timer uses the new start. Thus, `StartTimer`, and not `StopTimer`, sets `_startFollowsClock` to `true`. While the countdown or the alarm operates, the clock does not change the start. `_updatingStart` shows that the view, and not the user, changes the pickers. (→ ADR-92bb)
    - If the start comes from the clock and the user changes only the time, `StartTime_Changed` sets the date picker to the current date. During a countdown, the date picker can still show the date of the day before.
    - The view calculates the end and the remaining time in UTC. Thus, a change to summer time or winter time does not change the duration. If the system clock changes, the remaining time also changes. (→ ADR-4332)
    - The start that the user selects is a local time. If a clock change skips this time, the timer uses the offset from before the change. If this time occurs two times, the timer uses the second time.
    - After the timer expires, the view plays the alarm sound. After each sound, the view waits for 10 seconds. The user presses Stop to stop the alarm. This cancels a `CancellationTokenSource`.
    - `RunAlarmAsync` creates this source and disposes of it after the last sound. Its code continues on the UI thread, where Stop cancels the source. The view writes each unexpected error to `Trace`. After the pause, the view plays the sound again.
    - The internal constructor gets the clock and the function that plays the sound. The app uses `AlertSound`. Each test must use a silent function, because no test can play a sound.
- Views use plain code-behind (no MVVM): named controls (`x:Name`) are accessed directly, event handlers are wired in the `.axaml` files.
- The date and time fields are the Ursa `DatePicker` and `TimePicker` (`xmlns:u="https://irihi.tech/ursa"`). `SelectedDate` is a `DateTime?`. The Ursa pickers have no change events. `Views/UrsaPickers.cs` connects a handler to the property changes of `SelectedDate` and `SelectedTime`, and sets the date format of the system.
- The views use `CheckedDatePicker` and `CheckedTimePicker` (`Views/CheckedPickers.cs`), and not the Ursa pickers directly. Ursa 2.3.1 stops the app when a user types a date near year 1 or 9999. Thus, `Parse` of `CheckedDatePicker` rejects each date outside `Limits`. A coercion keeps the last valid value instead of `null` or a date outside `Limits`. After Enter or focus loss, the field shows the last valid value and clears the error of Ursa. (→ ADR-fe36)
- The Ursa pickers have no minimum or maximum date, and Ursa 2.3.1 ignores `BlackoutDateRule`. `DateLimits.Around` calculates the range. Each view keeps it in `Limits` and gives it to its date pickers. Tests set `Limits`.
- `TimerView` shows the remaining time in `lblCountdown`. `btnStart` binds its text to the resource `Text.Start` or `Text.Stop`, so that a language change applies immediately.
- `Views/FormStyles.axaml` has the style classes `form`, `label`, `unit` and `error`.
- The UI texts are in `Localization/Strings.en.axaml` (`EnglishTexts`) and `Localization/Strings.de.axaml` (`GermanTexts`). Views use `{DynamicResource Text.*}`. Add each new text to both files. `UiTexts.Apply` writes the texts into `Application.Resources` and changes the locale of Semi and Ursa.
- Do not load XAML through a URI at run time (`AvaloniaXamlLoader.Load(Uri)`). The trimmed publish fails with IL2026. Give the XAML file an `x:Class` and create the class.
- `Settings/SettingsStore` reads and writes `settings.json` in `Environment.SpecialFolder.ApplicationData/TimeCalc`. A missing or invalid file gives the defaults. `null` in `AppSettings` means the default: the language of the system and the theme of the system.
- `SetPickers` in `TimeCalcView` changes the DatePicker and TimePicker controls. During these changes, `_ignorePickerEvents` is `true`, and the view ignores the picker events.
- `TextChanged` events occur later, so `_ignorePickerEvents` has no effect on them. `_handledDuration` holds the last duration texts that `TimeCalcView` processed. The view ignores a `TextChanged` event if the texts are the same as this value.
- `DateTimeCalculator.AddDuration` counts empty text as 0. It returns `null` if different text is not a whole number. It also returns `null` if the result is outside the range of the date picker. The view then shows `Invalid duration`. Calc keeps its last end time, and the timer does not start.
- `AlertSound.cs` plays the alarm sound one time. `SelectCommands` returns the players and their files in sequence. The first player that is successful ends the sequence. If no player is successful, there is no sound. After a cancellation, `PlayFirstAsync` kills the player process and does not start a different player. Its tests start only `sleep`, or `ping` on Windows.
  - Windows: PowerShell plays `chimes.wav`. Both have a full path in the Windows directory.
  - Linux and macOS: All the players have a full path in `/usr/bin`. Without a path, .NET searches the app directory and the current directory before `PATH`.
  - macOS: `afplay` plays `Glass.aiff`.
  - Linux: `paplay` and `pw-play` use each sound file that exists. `aplay` is last and uses only the `.wav` file, because it can play an `.oga` file as noise.
- Avalonia 12: `TextBox` placeholder property is `PlaceholderText` (the old `Watermark` name is obsolete).
- `Assets/TimeCalc.svg` is the source of `Assets/TimeCalc.ico`. The executable and the main window use the `.ico` file.

## Tests

- Use unit tests by default. Use a headless UI test only for a fault between controls. This includes a control that uses the clock or the alarm. (→ ADR-9097)
- Process tests check the sequence of the players, the errors and the stop of a player process.
- All headless UI tests are in one xUnit collection and use one `HeadlessUnitTestSession`. Parallel sessions fail, because they share the global dispatcher.
- Start `Avalonia.Headless` directly. Do not use the package `Avalonia.Headless.XUnit` (→ ADR-6964).
- Stop the session with `DisposeAsync`. `Dispose` can block the test process.
- An asynchronous `Dispatch` lambda must return a value. If it does not, a failed assertion can stay hidden. Put the assertions after the `Dispatch` call.
- Use `TestClock` for the time and `SilentAlarm` for the alarm.
- A test must not click Start in a `MainWindow`, because that window uses the real alarm.
- The tests start in English. A test that changes the language or the theme sets it back in `finally`. A test that creates a `MainWindow` gives it a `SettingsStore` with a temporary path.

## Technical Decisions

- `docs/adr/` holds records of important technical decisions. Each record contains one decision. Not each decision has a record. Before you change the architecture, the target framework, a dependency or the build and test setup, check the records. `docs/adr/README.md` gives the commands that list them.
- Use the `adr` skill to write, change or supersede a record. A record stays `proposed` until the user approves it.
- Use the `asd-ste100` skill in Strict mode for each record. `.claude/settings.json` pins its plugin to a commit. This pin needs Claude Code 2.1.324 or later.
