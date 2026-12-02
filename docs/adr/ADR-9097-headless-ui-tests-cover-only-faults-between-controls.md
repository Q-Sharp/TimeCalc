---
status: accepted
created: 2026-12-01T21:48Z
summary: "Headless UI tests cover only faults between controls. Unit tests cover the calculations."
relates-to: ["ADR-6964"]
---

# Headless UI tests cover only faults between controls

## Context and Problem Statement

Classes without Avalonia contain the calculations, and unit tests can call these classes directly. But some faults
occur only when controls send events to each other. For example, Avalonia sends a `TextChanged` event later than a
picker event. The Calc tab calculates with dates and times. Because of the late event, it changed a selected
end time from 08:00 to 12:00. Unit tests of the calculations cannot
find this fault. How much of the app must the UI tests cover?

In this record, a fault "between controls" is one of these faults:

- a fault when one control changes a different control, for example when a duration field shows or hides the error text
- a fault when a control uses the clock or the alarm, for example the first values in Calc and the timer

## Considered Options

- Unit tests and limited UI tests: The headless UI tests cover only faults between controls.
- Only unit tests
- UI tests for all the behavior

## Decision Outcome

Chosen option: "Unit tests and limited UI tests", because each type of test then covers the faults that it can find.

- Unit tests alone cannot find the fault in Calc.
- UI tests need a dispatcher and real controls, and some of them must wait for events. Unit tests check many input
  values without these parts. If UI tests check all the behavior, they repeat the unit tests and make the test run
  longer.
