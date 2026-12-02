---
status: proposed
created: 2026-12-02T11:55Z
summary: "The date and time fields of TimeCalc use the Ursa DatePicker and TimePicker, which accept typed text."
relates-to: ["ADR-5c16"]
---

# The date and time fields use Ursa

## Context and Problem Statement

The `DatePicker` and the `TimePicker` of Avalonia show spinners. The user cannot type a date or a time into them. With
the Semi theme in `en-US`, the date showed the US order, for example `12 | 01 | 2026` for 1 December. The owner of the
project wanted date and time fields that accept typed text and have a popup. Which controls must TimeCalc use?

## Considered Options

- The Ursa `DatePicker` and `TimePicker`, two fields in each row
- The Avalonia `CalendarDatePicker` and a text box with a mask for the time
- The Ursa `DateTimePicker`, one field in each row for the date and the time
- Keep the Avalonia `DatePicker` and `TimePicker`

## Decision Outcome

Chosen option: "The Ursa `DatePicker` and `TimePicker`", because both fields accept typed text and have a popup. Ursa
comes from the authors of `Semi.Avalonia`, and its theme `Ursa.Themes.Semi` has the same style.

- Avalonia has no time field that accepts typed text and has a popup. A text box with a mask has no popup.
- In one `DateTimePicker`, a user who changes only the time must edit a text that contains the date and the time.
- With the Avalonia pickers, the user cannot type a date or a time.

### Consequences

- Good, because the date uses the short date format of the system, for example `01.12.2026`.
- Bad, because the project needs two more packages: `Irihi.Ursa` and `Irihi.Ursa.Themes.Semi`.
- Bad, because the Ursa pickers have no change events. The views must use the property changes of `SelectedDate` and
  `SelectedTime`.
- Bad, because the Ursa pickers have no minimum or maximum date. Version 2.3.1 also ignores `BlackoutDateRule` in its
  calendar. Thus, the app keeps its own date range, and the calendar can show dates outside this range.
- Bad, because Ursa 2.3.1 stops the app when a user types a date near year 1 or 9999. Thus, TimeCalc must reject each
  typed date outside its range before Ursa uses the date.
- Bad, because Ursa shows the text of an exception below a field with invalid text. Thus, TimeCalc shows the last valid
  value again and deletes this error.
- Bad, because the theme of Ursa produces a trim warning. ADR-5c16 describes it.
