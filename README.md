# TimeCalc

[![CI](https://github.com/Q-Sharp/TimeCalc/actions/workflows/ci.yml/badge.svg)](https://github.com/Q-Sharp/TimeCalc/actions/workflows/ci.yml)

TimeCalc is a small desktop app with two tools. One tool calculates with dates and times. The other tool is a countdown timer with an alarm. The app uses C#, .NET 11 and [Avalonia](https://avaloniaui.net).

| Calc | Timer | Dark theme, German |
| --- | --- | --- |
| ![The Calc tab shows a start, a duration of 8 hours and 30 minutes, and an end](docs/images/calc.png) | ![The Timer tab shows a countdown of 1 hour, 29 minutes and 59 seconds above a red Stop button](docs/images/timer.png) | ![The Calc tab in the dark theme with German labels](docs/images/dark.png) |

## Functions

Each date field and each time field accepts typed text and has a popup. The date uses the short date format of the system, for example `01.12.2026`. The time uses `HH:mm`. You can type text that is not a valid date or time, or clear a field. The field then shows its last valid value again when you press Enter or leave it.

### Calc

- Select a start and an end. Calc shows the difference in hours and minutes, without a sign.
- Type the hours and the minutes. Calc adds them to the start and changes the end.
- Calc uses local clock times and full minutes. It ignores the change between summer time and winter time.

### Timer

- The start follows the clock until you change it. During a countdown or an alarm, the clock does not change the start. If you change the start, your start applies to one timer. After you stop the countdown or the alarm, the start follows the clock again. This also occurs if you stop a timer only to change its duration. If you change the start during a countdown or an alarm, the next timer uses your new start. If the start comes from the clock and you change only the time, the start uses the current date.
- If you open a picker before midnight and accept its old value after midnight, the start can have the wrong date. This can occur if the start follows the clock. Check the date before you press **Start**.
- Type the hours and the minutes, and press **Start**. If the start follows the clock, the countdown starts at the time of the click, which includes the seconds.
- During the countdown, the remaining time is above the button, and the button shows **Stop**. Press **Stop** to cancel the countdown.
- When the time is over, the app plays the alarm sound. After each sound, there is a pause of 10 seconds. Press **Stop** to stop the alarm immediately. If you close the window during a sound, this sound can continue until its end.
- The duration can be empty. For example, a timer with the start 14:00 and no duration rings at 14:00. If the end of the timer is not in the future, the alarm starts immediately.
- The change between summer time and winter time does not change the duration of the timer. If a user or a service sets the system clock to a different time, the remaining time also changes.
- A clock change can skip a local time. If you select this time as the start, the timer uses the offset from before the change. For example, 02:30 on 2027-03-28 means 03:30 in the time zone `Europe/Berlin`. If the selected time occurs two times, the timer uses the second time.

### Language and theme

- The buttons **DE** and **EN** at the top right change the language of the UI immediately. The button with the moon or the sun changes between the light and the dark theme.
- At the first start, the language is German if the UI language of the system is German. Otherwise, it is English. The theme follows the system.
- The app saves your selection in `settings.json`. On Linux, this file is in `~/.config/TimeCalc/`, or in `$XDG_CONFIG_HOME/TimeCalc/` if this variable is set. On Windows, it is in `%APPDATA%\TimeCalc\`. If the file is not valid, the app uses the defaults.
- The language of the UI has no effect on a calculation. The date format, the minus sign and the names of the days and months in the calendar come from the language settings of the system.

### Limits

These rules apply to Calc and the timer:

- Each duration field can be empty or contain a whole number. An empty field counts as 0. The number can be negative or larger than 59. The language settings of the system define the minus sign. Some languages, for example Swedish, also accept `-`.
- The result must be in a range from 1 January, 100 years before the current year, to 31 December, 100 years after the current year. A date field does not accept a date outside this range. The calendar can show such a date, but it keeps the last valid date if you select one.
- If a field contains different text, or if the result is out of range, the app shows `Invalid duration`. Calc then keeps its last end, and the timer does not start. Only a minus sign is also invalid. Calc checks the duration while you type. The timer checks it when you press **Start**.

## Requirements

To build the app, you need the .NET SDK 11.0.100 or a later .NET SDK 11.0. `global.json` selects the SDK.

On Linux, the app can need more system libraries. Before the CI starts the app on Ubuntu, it installs `libice6`, `libsm6` and `libfontconfig1`. Nobody tested the app without these libraries.

The alarm uses a sound player and a sound file of the operating system:

| Operating system | Player | Sound file |
| --- | --- | --- |
| Linux | `/usr/bin/paplay` or `/usr/bin/pw-play` | `complete.oga` or `bell.oga` in `/usr/share/sounds/freedesktop/stereo`, or `/usr/share/sounds/alsa/Front_Center.wav` |
| Linux, if the other players fail | `/usr/bin/aplay` | `/usr/share/sounds/alsa/Front_Center.wav` |
| Windows | Windows PowerShell in the Windows directory | `Media\chimes.wav` in the Windows directory |
| macOS | `/usr/bin/afplay` | `/System/Library/Sounds/Glass.aiff` |

The app contains no audio library. Thus, the sound depends on these programs and files. The app uses only these paths. Thus, it cannot start a program with the same name from a different directory. If no player is successful, the alarm has no sound. The button still shows **Stop**.

## Build, run and test

Run these commands from the root of the repository:

```bash
dotnet build TimeCalc.slnx
dotnet run --project src/TimeCalc/TimeCalc.csproj
dotnet test --solution TimeCalc.slnx
dotnet format TimeCalc.slnx --verify-no-changes
```

The last command checks the code style. The tests use xUnit v3 on Microsoft.Testing.Platform. They do not play a sound.

This command runs only one test class:

```bash
dotnet test --project tests/TimeCalc.Tests/TimeCalc.Tests.csproj --filter-class TimeCalc.Tests.CountdownTests
```

## Publish

```bash
dotnet publish src/TimeCalc/TimeCalc.csproj -c Release -r linux-x64
dotnet publish src/TimeCalc/TimeCalc.csproj -c Release -r win-x64
```

Without `-r`, the command publishes for `linux-x64`. The app is in `src/TimeCalc/bin/Release/net11.0/<runtime>/publish/`. It is one executable file that contains the .NET runtime. The directory can also contain `.pdb` files. The app does not need them.

Use only `dotnet publish` to publish the app. The project applies its publish settings only to this command. These settings also select the official .NET packs. Without this selection, a Linux app from a Homebrew SDK needs files from Homebrew ([ADR-262e](docs/adr/ADR-262e-the-publish-uses-the-official-dotnet-packs.md)).

The publish removes unused code from the app. The theme of Ursa contains two control templates that this removal can break, and the publish ignores this warning (IL2104). TimeCalc does not use these controls ([ADR-5c16](docs/adr/ADR-5c16-the-trimmed-publish-ignores-il2104.md)).

| System | Tests in the CI | Published app |
| --- | --- | --- |
| Linux | All tests pass. | The CI publishes the app and starts it for 5 seconds on a virtual screen. |
| Windows | All tests pass. | The CI publishes the app. Nobody started it. |
| macOS | All tests pass. | Nobody published or started the app. |

No test plays the real alarm sound. Nobody tested the alarm sound on Windows or macOS.

## Structure

```text
src/TimeCalc/
  Views/                  Calc and Timer, their styles, and the connection to the Ursa pickers
  Localization/           English and German UI texts
  Settings/               The settings file for the language and the theme
  DateLimits.cs           The range of the dates
  DateTimeCalculator.cs   Calculations with dates, times and time zones
  Countdown.cs            Expiry and text of the countdown
  AlertSound.cs           Selection and control of the sound player
tests/TimeCalc.Tests/     Unit tests, headless UI tests and process tests
docs/adr/                 Records of the technical decisions
```

The app has only two small views. Thus, it uses code-behind, and not MVVM or a dependency injection container. With code-behind, the C# file of a view contains its event handlers. The date, countdown and sound code is in classes that do not use Avalonia, so unit tests can call it directly. The constructor of the timer view gets the clock (`TimeProvider`) and the function that plays the alarm. Thus, the tests control the time and use a silent alarm.

There are three types of tests:

- Unit tests check the calculations, the countdown and the selection of the sound player. Use unit tests by default.
- Headless UI tests use the real controls without a screen. Use them only for faults between controls. This includes a control that uses the clock or the alarm ([ADR-9097](docs/adr/ADR-9097-headless-ui-tests-cover-only-faults-between-controls.md)).
- Process tests check the sequence of the players, the errors and the stop of a player process. They start only `sleep`, or `ping` on Windows.

For example, the headless UI tests check the late `TextChanged` event. If you select an end, Calc writes the duration to its two text fields. Avalonia sends the `TextChanged` events for these fields later than the picker event. If your end is before the start and there is no check, Calc then replaces your end with an incorrect end. Thus, Calc remembers the last text of each field that it processed. It ignores an event if both texts are the same.

The [decision records](docs/adr/README.md) give the reasons for some important technical decisions.

## CI

[GitHub Actions](.github/workflows/ci.yml) runs for each pull request and each push to `master`:

- It builds and tests the app on Ubuntu, Windows and macOS. On Ubuntu, it also checks the code style.
- It publishes the app for `linux-x64` and `win-x64`. On Ubuntu, it starts the published app for 5 seconds. It does not start the app on Windows or macOS.

The CI does not upload files. Dependabot checks the NuGet packages and the GitHub Actions each week.

## Licence

Copyright (c) 2022–2026 Q-Sharp

The licence of TimeCalc is the MIT licence (SPDX: `MIT`). [LICENSE](LICENSE) contains the full text with all the conditions. It also states that there is no warranty.

A published app also contains NuGet packages and native libraries with their own licences. [THIRD-PARTY-NOTICES.md](THIRD-PARTY-NOTICES.md) lists them. If you distribute a published app, include this file and the folder `third-party-licenses` with it.
