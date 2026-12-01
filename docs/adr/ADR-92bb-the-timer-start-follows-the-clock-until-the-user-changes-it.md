---
status: proposed
created: 2026-12-01T21:48Z
summary: "The timer start follows the clock until the user changes it, so a timer starts at the click."
relates-to: ["ADR-4332"]
---

# The timer start follows the clock until the user changes it

## Context and Problem Statement

The timer has a field for its start. The app wrote the time to this field only when the app opened. The countdown used
this old time. If the app was open for 10 minutes, a timer of 5 minutes expired immediately. The last WinForms version
in the Git history (`f8e4895`) has the same fault. Which time must the timer use as its start?

## Considered Options

- The start follows the clock until the user changes it
- The timer has no start field and always starts at the click
- Make no change

## Decision Outcome

Chosen option: "The start follows the clock until the user changes it", because it removes the fault and keeps the
start field. The field shows full minutes. If the start follows the clock, the countdown uses the time of the click,
which includes the seconds.

- Without a start field, the user cannot calculate from a different time. An example is a timer that ends 2 hours after
  14:00.
- If there is no change, the fault stays.

### Consequences

- Good, because a user can start a timer immediately and does not have to set the start.
- Good, because a start that the user selects applies to only one timer. After a stop of the countdown or the alarm, the
  start follows the clock again. Without this rule, the next timer uses the old start and can expire immediately. If
  the user changes the start during the countdown or the alarm, the next timer uses this new start.
- Bad, because a user who needs the same start again must select it again. This also applies if the user stops a timer
  only to change its duration.
- Bad, because a picker that is open at midnight keeps its old value. If the user accepts this value, the start can
  have the wrong date. The timer can then expire immediately.
