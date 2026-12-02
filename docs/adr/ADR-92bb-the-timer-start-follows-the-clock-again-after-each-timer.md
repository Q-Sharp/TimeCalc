---
status: proposed
created: 2026-12-01T21:48Z
summary: "The timer start follows the clock again after each timer. A start that the user selects applies to one timer."
relates-to: ["ADR-4332"]
---

# The timer start follows the clock again after each timer

## Context and Problem Statement

The timer has a field for its start. The app wrote the time to this field only when the app opened. The countdown used
this old time. If the app was open for 10 minutes, a timer of 5 minutes expired immediately. The last WinForms version
in the Git history (`f8e4895`) has the same fault.

The user can also select a start. An example is a timer that ends 2 hours after 14:00. Which start must each timer use?

## Considered Options

- The start follows the clock, and a selected start applies to one timer
- The start follows the clock until the user changes it, and a selected start applies until the app closes
- The timer has no start field and always starts at the click
- Make no change

## Decision Outcome

Chosen option: "The start follows the clock, and a selected start applies to one timer", because each timer starts at
the click by default. The user can still select a different start for one timer.

- If a selected start applies until the app closes, the next timer also uses this start. If this start is in the past,
  the next timer can expire immediately.
- Without a start field, the user cannot calculate from a different time.
- If there is no change, the fault stays.

These rules apply:

- When no timer operates, the start follows the clock. The field shows full minutes. If the start follows the clock,
  the countdown starts at the exact time of the click. This time includes the seconds.
- During the countdown or the alarm, the clock does not change the start.
- After the user stops a countdown or an alarm, the start follows the clock again.
- The user can select a start during a countdown or an alarm. The next timer then uses the start that the user selected.

### Consequences

- Good, because a user can start a timer immediately and does not have to set the start.
- Bad, because a user who needs the same start again must select it again. The user must also select it again after a
  stop only to change the duration.
- Bad, because a date picker or a time picker that is open at midnight keeps the value from before midnight. If the
  user accepts this value, the start can be approximately one day early or one day late. If it is early, the timer can
  expire immediately.
