---
status: accepted
created: 2026-12-01T21:48Z
summary: "The timer calculates in UTC, so summer time and winter time do not change its duration."
relates-to: ["ADR-92bb"]
---

# The timer calculates in UTC

## Context and Problem Statement

The timer added its duration to a local time. In the zone `Europe/Berlin`, a timer of 2 hours rang after 1 hour when
the clocks went forward. It rang after 3 hours when the clocks went back. The user can also select a start, so the
timer must compare a clock time with the current time. Which type of time must the timer use?

In this record, a "clock change" is a change between summer time and winter time.

## Considered Options

- Calculate in UTC with `TimeProvider.GetUtcNow()`
- Calculate in local time
- Measure the elapsed time with `TimeProvider.GetTimestamp()`

## Decision Outcome

Chosen option: "Calculate in UTC with `TimeProvider.GetUtcNow()`", because UTC has no clock changes. If the user
selects a start in local time, the timer can calculate the UTC time of this start.

- In local time, a clock change makes the duration of a timer incorrect by one hour.
- `GetTimestamp()` gives a counter value and not a date and time. Thus, the timer also needs a clock to use the start
  that the user selects.
- On Linux, `GetTimestamp()` in .NET 11 uses `CLOCK_MONOTONIC` ([source][dotnet]). This clock does not count the time
  that the system is suspended ([manual][man]). Thus, a timer that uses it rings too late after a suspension.
- `GetTimestamp()` has one advantage on Linux. If a user or a service sets the system clock to a different time,
  `CLOCK_MONOTONIC` does not jump. The selected option does not have this advantage.

For this record, nobody examined `GetTimestamp()` during a suspension on Windows or macOS.

### Consequences

- Good, because UTC includes the time that the system is suspended. Nobody tested the app during a suspension.
- Bad, because the remaining time changes when a user or a service sets the system clock to a different time.
- If a clock change skips the local start, the timer uses the offset from before the change. If the local start occurs
  two times, the timer uses the second time. The code uses these two rules in each time zone. It does not use
  only `TimeZoneInfo.GetUtcOffset`, because this method does not use the same rules in each time zone. For skipped and
  repeated times, it uses winter time in `Europe/Berlin`. In `Europe/Dublin` on Linux, it uses summer time.

[dotnet]: https://github.com/dotnet/runtime/blob/v11.0.0/src/native/minipal/time.c
[man]: https://man7.org/linux/man-pages/man3/clock_gettime.3.html
