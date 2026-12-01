# TimeCalc

[![CI](https://github.com/Q-Sharp/TimeCalc/actions/workflows/ci.yml/badge.svg)](https://github.com/Q-Sharp/TimeCalc/actions/workflows/ci.yml)

TimeCalc is a small desktop app with two tools. One tool calculates with dates and times. The other tool is a countdown timer with an alarm. The app uses C#, .NET 11 and [Avalonia](https://avaloniaui.net).

| Calc | Timer |
| --- | --- |
| ![The Calc tab shows a start, a duration of 8 hours and 30 minutes, and an end](docs/images/calc.png) | ![The Timer tab shows a start, a duration of 1 hour and 30 minutes, and the Start button](docs/images/timer.png) |

## Functions

### Calc

- Select a start and an end. Calc shows the difference in hours and minutes, without a sign.
- Type the hours and the minutes. Calc adds them to the start and changes the end.
- Calc uses local clock times and full minutes. It ignores the change between summer time and winter time.

### Timer

- The start follows the clock until you change it. The timer then keeps your start until you close the app.
- Type the hours and the minutes, and press **Start**. The button shows the remaining time. If the start follows the clock, the countdown starts at the exact time of the click.
- When the time is over, the app plays the alarm sound. After each sound, there is a pause of 10 seconds. Press **Stop** to stop the alarm immediately.
- The change between summer time and winter time does not change the duration of the timer. If the system clock changes, the remaining time also changes.
- If you select a start that a clock change skips, the timer uses the offset of winter time. If the selected time occurs two times, the timer uses the second time (winter time).

### Limits

- The result must be in the range of the date picker. This range starts 100 years before the current year and ends 100 years after it. If the result is out of range, the app shows `Duration out of range`. Calc then keeps its last end, and the timer does not start.
- Text that is not a whole number has no effect.
- If you open a picker before midnight and accept its old value after midnight, the start can have the wrong date. Check the date before you press **Start**.

## Requirements

To build the app, you need the .NET SDK 11.0.100 or a later .NET SDK 11.0. `global.json` selects the SDK.

The alarm uses a sound player and a sound file of the operating system:

| Operating system | Player | Sound file |
| --- | --- | --- |
| Linux | `paplay` or `pw-play` | `complete.oga` or `bell.oga` in `/usr/share/sounds/freedesktop/stereo`, or `/usr/share/sounds/alsa/Front_Center.wav` |
| Linux, if the other players fail | `aplay` | `/usr/share/sounds/alsa/Front_Center.wav` |
| Windows | Windows PowerShell | `Media\chimes.wav` in the Windows directory |
| macOS | `afplay` | `/System/Library/Sounds/Glass.aiff` |

If no player is successful, the alarm has no sound. The button still shows **Stop**.

## Build, run and test

Run these commands from the root of the repository:

```bash
dotnet build TimeCalc.slnx
dotnet run --project src/TimeCalc/TimeCalc.csproj
dotnet test --solution TimeCalc.slnx
dotnet format TimeCalc.slnx --verify-no-changes
```

The last command checks the code style. The tests do not play a sound.

## Publish

```bash
dotnet publish src/TimeCalc/TimeCalc.csproj -c Release -r linux-x64
dotnet publish src/TimeCalc/TimeCalc.csproj -c Release -r win-x64
```

Without `-r`, the command publishes for `linux-x64`. The app is in `src/TimeCalc/bin/Release/net11.0/<runtime>/publish/`. It is one executable file that contains the .NET runtime. The directory can also contain `.pdb` files. The app does not need them.

| System | Tests before the first CI run |
| --- | --- |
| Linux | All tests passed. The published app operated for 5 seconds on a virtual screen. |
| Windows | The publish on Linux was successful. Nobody ran the tests or started the app. |
| macOS | Nobody ran the tests, published the app or started it. |

## Structure

```text
src/TimeCalc/
  Views/                  Calc and Timer, each with its code-behind
  DateTimeCalculator.cs   Calculations with dates, times and time zones
  Countdown.cs            Expiry and text of the countdown
  AlertSound.cs           Selection and control of the sound player
tests/TimeCalc.Tests/     Unit tests, headless UI tests and process tests
docs/adr/                 Records of the technical decisions
```

The app has only two small views. Thus, it uses code-behind, and not MVVM or a dependency injection container. The date, countdown and sound code is in classes that do not use Avalonia, so unit tests can call it directly. The constructor of the timer view gets the clock (`TimeProvider`) and the function that plays the alarm. Thus, the tests control the time and use a silent alarm.

There are three types of tests:

- Unit tests check the calculations, the countdown and the selection of the sound player. They are the default.
- Headless UI tests check the interaction between the controls. For example, Avalonia sends a `TextChanged` event later than a picker event.
- Process tests check that a stop kills the player process. They start only `sleep`, or `ping` on Windows.

The [decision records](docs/adr/README.md) give the reasons for the important technical decisions.

## CI

[GitHub Actions](.github/workflows/ci.yml) runs for each pull request and each push to `master`:

- It builds and tests the app on Ubuntu, Windows and macOS. On Ubuntu, it also checks the code style.
- It publishes the app for `linux-x64` and `win-x64`. On Ubuntu, it starts the published app for 5 seconds. It does not start the app on Windows or macOS.

The CI does not upload files. Dependabot checks the NuGet packages and the GitHub Actions each week.

## Licence

Copyright (c) 2026 Q-Sharp

The licence of TimeCalc is the GNU Affero General Public License, version 3 only (SPDX: `AGPL-3.0-only`). [LICENSE](LICENSE) contains the full text with all the conditions. It also states that there is no warranty.

The NuGet packages have their own licences. This repository contains no compiled versions of the app. Before you distribute a compiled version, check the licences and the necessary notices of all the packages. This includes the native libraries, for example SkiaSharp.
