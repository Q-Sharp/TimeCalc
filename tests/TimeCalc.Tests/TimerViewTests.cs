using System.Diagnostics;
using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Threading;
using TimeCalc.Localization;
using TimeCalc.Settings;
using TimeCalc.Views;
using Xunit;

namespace TimeCalc.Tests;

[Collection(HeadlessCollectionDefinition.Name)]
public class TimerViewTests(HeadlessFixture fixture)
{
    private const string AlarmErrorText = "The alarm sound failed";
    private static readonly DateTime TenOClock = new(2026, 12, 1, 10, 0, 0);
    private static readonly TimeZoneInfo Berlin = TimeZoneInfo.FindSystemTimeZoneById("Europe/Berlin");
    private static readonly TimeZoneInfo NewYork = TimeZoneInfo.FindSystemTimeZoneById("America/New_York");

    [Fact]
    public async Task Thirty_minutes_start_at_the_current_time()
    {
        var countdown = await RunInView(TenOClock, async timer =>
        {
            timer.Clock.Now = new DateTime(2026, 12, 1, 10, 10, 30);
            return await timer.StartThirtyMinutes();
        });

        Assert.Equal("00:30:00", countdown);
    }

    [Fact]
    public async Task Start_field_follows_the_clock_across_midnight()
    {
        var expectedStart = new DateTime(2026, 12, 2, 0, 1, 0);

        var start = await RunInView(new DateTime(2026, 12, 1, 23, 59, 50), async timer =>
        {
            timer.Clock.Now = new DateTime(2026, 12, 2, 0, 1, 10);
            await timer.WaitUntil(() => timer.ReadStart() == expectedStart);
            return timer.ReadStart();
        });

        Assert.Equal(expectedStart, start);
    }

    [Fact]
    public async Task Start_field_keeps_the_time_of_the_user()
    {
        var result = await RunInView(TenOClock, async timer =>
        {
            TimerDriver.Act(() => timer.View.tpStartTime.SelectedTime = new TimeSpan(9, 50, 0));
            timer.Clock.Now = new DateTime(2026, 12, 1, 10, 5, 0);
            await timer.WaitForPossibleUpdates();
            var start = timer.ReadStart();
            return (start, await timer.StartThirtyMinutes());
        });

        Assert.Equal((new DateTime(2026, 12, 1, 9, 50, 0), "00:15:00"), result);
    }

    [Fact]
    public async Task Start_field_follows_the_clock_again_after_a_stopped_countdown()
    {
        var result = await RunInView(TenOClock, async timer =>
        {
            TimerDriver.Act(() => timer.View.tpStartTime.SelectedTime = new TimeSpan(9, 50, 0));
            await timer.StartThirtyMinutes();
            timer.ClickStartButton();
            return await StartAgainAtThreeOClock(timer);
        });

        Assert.Equal((new DateTime(2026, 12, 1, 15, 0, 0), "00:30:00"), result);
    }

    [Fact]
    public async Task Start_field_follows_the_clock_again_after_a_stopped_alarm()
    {
        var result = await RunInView(TenOClock, async timer =>
        {
            TimerDriver.Act(() => timer.View.tpStartTime.SelectedTime = new TimeSpan(9, 50, 0));
            await timer.StartThirtyMinutes();
            timer.Clock.Now = new DateTime(2026, 12, 1, 10, 21, 0);
            await timer.WaitUntil(() => timer.ButtonText == "Stop");
            var buttonDuringAlarm = timer.ButtonText;
            timer.ClickStartButton();
            return (buttonDuringAlarm, await StartAgainAtThreeOClock(timer));
        });

        Assert.Equal(("Stop", (new DateTime(2026, 12, 1, 15, 0, 0), "00:30:00")), result);
    }

    [Fact]
    public async Task Start_field_shows_the_current_time_immediately_after_stop()
    {
        var start = await RunInView(TenOClock, async timer =>
        {
            await timer.StartThirtyMinutes();
            timer.Clock.Now = new DateTime(2026, 12, 1, 10, 5, 0);
            timer.ClickStartButton();
            return timer.ReadStart();
        });

        Assert.Equal(new DateTime(2026, 12, 1, 10, 5, 0), start);
    }

    [Fact]
    public async Task Start_selected_during_a_countdown_applies_to_the_next_timer()
    {
        var result = await RunInView(TenOClock, async timer =>
        {
            await timer.StartThirtyMinutes();
            TimerDriver.Act(() => timer.View.tpStartTime.SelectedTime = new TimeSpan(14, 0, 0));
            timer.ClickStartButton();
            return (timer.ReadStart(), await timer.StartThirtyMinutes());
        });

        Assert.Equal((new DateTime(2026, 12, 1, 14, 0, 0), "04:30:00"), result);
    }

    [Fact]
    public async Task Start_selected_during_an_alarm_applies_to_the_next_timer()
    {
        var result = await RunInView(TenOClock, async timer =>
        {
            await timer.StartThirtyMinutes();
            timer.Clock.Now = new DateTime(2026, 12, 1, 10, 31, 0);
            await timer.WaitUntil(() => timer.ButtonText == "Stop");
            var buttonDuringAlarm = timer.ButtonText;
            TimerDriver.Act(() => timer.View.tpStartTime.SelectedTime = new TimeSpan(14, 0, 0));
            timer.ClickStartButton();
            return (buttonDuringAlarm, timer.ReadStart(), await timer.StartThirtyMinutes());
        });

        Assert.Equal(("Stop", new DateTime(2026, 12, 1, 14, 0, 0), "03:59:00"), result);
    }

    [Fact]
    public async Task Time_selected_after_midnight_during_a_countdown_uses_the_current_date()
    {
        var result = await RunInView(new DateTime(2026, 12, 1, 23, 50, 0), async timer =>
        {
            await timer.StartThirtyMinutes();
            timer.Clock.Now = new DateTime(2026, 12, 2, 0, 5, 0);
            TimerDriver.Act(() => timer.View.tpStartTime.SelectedTime = new TimeSpan(1, 0, 0));
            timer.ClickStartButton();
            return (timer.ReadStart(), await timer.StartThirtyMinutes());
        });

        Assert.Equal((new DateTime(2026, 12, 2, 1, 0, 0), "01:25:00"), result);
    }

    [Fact]
    public async Task Invalid_duration_keeps_the_selected_start()
    {
        var result = await RunInView(TenOClock, async timer =>
        {
            TimerDriver.Act(() => timer.View.tpStartTime.SelectedTime = new TimeSpan(14, 0, 0));
            TimerDriver.Act(() => timer.View.tbHours.Text = "5x");
            timer.ClickStartButton();
            timer.Clock.Now = new DateTime(2026, 12, 1, 10, 5, 0);
            await timer.WaitForPossibleUpdates();
            var afterFailedStart = (timer.ReadStart(), timer.View.IsRunning);

            TimerDriver.Act(() => timer.View.tbHours.Text = "");
            return (afterFailedStart, await timer.StartThirtyMinutes());
        });

        Assert.Equal(((new DateTime(2026, 12, 1, 14, 0, 0), false), "04:25:00"), result);
    }

    [Fact]
    public async Task Picked_start_outside_the_limits_is_not_accepted()
    {
        var result = await RunInView(TenOClock, async timer =>
        {
            timer.Clock.TimeZone = NewYork;
            TimerDriver.Act(() => timer.View.tpStartTime.SelectedTime = new TimeSpan(23, 59, 0));
            TimerDriver.Act(() => timer.View.dpStartDate.SelectedDate = new DateTime(9999, 12, 31));
            return (timer.ReadStart(), await timer.StartThirtyMinutes());
        });

        Assert.Equal((new DateTime(2026, 12, 1, 23, 59, 0), "19:29:00"), result);
    }

    [Fact]
    public async Task Start_field_stops_following_when_only_the_date_changes()
    {
        var start = await RunInView(TenOClock, async timer =>
        {
            TimerDriver.Act(() => timer.View.dpStartDate.SelectedDate = new DateTime(2026, 12, 2));
            timer.Clock.Now = new DateTime(2026, 12, 1, 10, 5, 0);
            await timer.WaitForPossibleUpdates();
            return timer.ReadStart();
        });

        Assert.Equal(new DateTime(2026, 12, 2, 10, 0, 0), start);
    }

    [Fact]
    public async Task Start_field_does_not_change_while_the_timer_operates()
    {
        var start = await RunInView(TenOClock, async timer =>
        {
            await timer.StartThirtyMinutes();
            timer.Clock.Now = new DateTime(2026, 12, 1, 10, 2, 0);
            await timer.WaitForPossibleUpdates();
            return timer.ReadStart();
        });

        Assert.Equal(TenOClock, start);
    }

    [Fact]
    public async Task Stop_ends_the_countdown()
    {
        var result = await RunInView(TenOClock, async timer =>
        {
            await timer.StartThirtyMinutes();
            timer.ClickStartButton();
            timer.Clock.Now += TimeSpan.FromMinutes(31);
            await timer.WaitForPossibleUpdates();
            return (timer.View.IsRunning, timer.ButtonText, timer.Alarm.Calls.Count);
        });

        Assert.Equal((false, "Start", 0), result);
    }

    [Fact]
    public async Task Countdown_is_hidden_when_no_timer_operates()
    {
        var result = await RunInView(TenOClock, async timer =>
        {
            var beforeStart = timer.CountdownText;
            await timer.StartThirtyMinutes();
            timer.ClickStartButton();
            return (beforeStart, timer.CountdownText, timer.ButtonText);
        });

        Assert.Equal(((string?)null, (string?)null, "Start"), result);
    }

    [Fact]
    public async Task Button_shows_stop_during_the_countdown_and_the_alarm()
    {
        var result = await RunInView(TenOClock, async timer =>
        {
            var countdown = (await timer.StartThirtyMinutes(), timer.ButtonText, timer.View.btnStart.Classes.Contains("Danger"));
            timer.Clock.Now += TimeSpan.FromMinutes(30);
            await timer.WaitUntil(() => timer.Alarm.Calls.Count > 0);
            return (countdown, (timer.CountdownText, timer.ButtonText));
        });

        Assert.Equal((("00:30:00", "Stop", true), ("00:00:00", "Stop")), result);
    }

    [Fact]
    public async Task Language_change_during_a_countdown_changes_the_button_text()
    {
        var result = await RunInView(TenOClock, async timer =>
        {
            var countdown = await timer.StartThirtyMinutes();

            try
            {
                TimerDriver.Act(() => UiTexts.Apply(Application.Current!, UiLanguage.German));
                return (countdown, timer.ButtonText, timer.CountdownText);
            }
            finally
            {
                TimerDriver.Act(() => UiTexts.Apply(Application.Current!, UiLanguage.English));
            }
        });

        Assert.Equal(("00:30:00", "Stopp", "00:30:00"), result);
    }

    [Fact]
    public async Task Alarm_plays_again_after_a_pause_of_ten_seconds()
    {
        var calls = await RunInView(TenOClock, async timer =>
        {
            await timer.ExpireThirtyMinutes();
            await timer.WaitForPause();
            var callsAtStart = timer.Alarm.Calls.Count;

            timer.Clock.Now += TimeSpan.FromMilliseconds(9_999);
            await timer.WaitForPossibleUpdates();
            var callsBeforeEndOfPause = timer.Alarm.Calls.Count;

            timer.Clock.Now += TimeSpan.FromMilliseconds(1);
            await timer.WaitUntil(() => timer.Alarm.Calls.Count > callsBeforeEndOfPause);
            return (callsAtStart, callsBeforeEndOfPause, timer.Alarm.Calls.Count);
        });

        Assert.Equal((1, 1, 2), calls);
    }

    [Fact]
    public async Task Stop_cancels_the_alarm_while_the_sound_plays()
    {
        var result = await RunInView(TenOClock, async timer =>
        {
            timer.Alarm.Sound = token => Task.Delay(Timeout.InfiniteTimeSpan, token);
            await timer.ExpireThirtyMinutes();
            var operating = timer.ReadAlarm();

            timer.ClickStartButton();
            return (operating, timer.ReadAlarm());
        });

        Assert.Equal((("Stop", false), ("Start", true)), result);
    }

    [Fact]
    public async Task Stop_cancels_the_alarm_during_the_pause()
    {
        var result = await RunInView(TenOClock, async timer =>
        {
            await timer.ExpireThirtyMinutes();
            await timer.WaitForPause();
            var operating = timer.ReadAlarm();

            timer.ClickStartButton();
            var stopped = timer.ReadAlarm();

            timer.Clock.Now += TimeSpan.FromSeconds(10);
            await timer.WaitForPossibleUpdates();
            return (operating, stopped, timer.Alarm.Calls.Count);
        });

        Assert.Equal((("Stop", false), ("Start", true), 1), result);
    }

    [Fact]
    public async Task Start_field_does_not_change_while_the_alarm_operates()
    {
        var result = await RunInView(TenOClock, async timer =>
        {
            await timer.ExpireThirtyMinutes();
            timer.Clock.Now += TimeSpan.FromMinutes(2);
            await timer.WaitForPossibleUpdates();
            return (timer.ButtonText, timer.ReadStart());
        });

        Assert.Equal(("Stop", TenOClock), result);
    }

    [Fact]
    public async Task Old_alarm_does_not_change_a_new_countdown()
    {
        var result = await RunInView(TenOClock, async timer =>
        {
            var sound = new TaskCompletionSource();
            timer.Alarm.Sound = _ => sound.Task;
            await timer.ExpireThirtyMinutes();
            timer.ClickStartButton();

            var countdown = await timer.StartThirtyMinutes();
            sound.SetResult();
            await timer.WaitForPossibleUpdates();

            timer.Clock.Now += TimeSpan.FromMinutes(10);
            await timer.WaitUntil(() => timer.CountdownText != countdown);
            return (countdown, timer.CountdownText, timer.Alarm.Calls.Count);
        });

        Assert.Equal(("00:30:00", "00:20:00", 1), result);
    }

    [Fact]
    public async Task Old_alarm_does_not_change_a_new_alarm()
    {
        var result = await RunInView(TenOClock, async timer =>
        {
            var sound = new TaskCompletionSource();
            timer.Alarm.Sound = _ => sound.Task;
            await timer.ExpireThirtyMinutes();
            timer.ClickStartButton();

            await timer.ExpireThirtyMinutes();
            sound.SetResult();
            await timer.WaitForPossibleUpdates();
            var operating = timer.ReadAlarm();

            timer.ClickStartButton();
            return (operating, timer.ReadAlarm(), timer.Alarm.Calls.Count);
        });

        Assert.Equal((("Stop", false), ("Start", true), 2), result);
    }

    [Fact]
    public async Task Alarm_traces_an_unexpected_error_and_plays_again_after_the_pause()
    {
        var (result, output) = await CaptureTrace(() => RunInView(TenOClock, async timer =>
        {
            timer.Alarm.Sound = _ => throw new InvalidOperationException("Unexpected alarm error");
            await timer.ExpireThirtyMinutes();
            await timer.WaitForPause();

            timer.Clock.Now += TimeSpan.FromSeconds(10);
            await timer.WaitUntil(() => timer.Alarm.Calls.Count > 1);
            var operating = timer.ReadAlarm();

            timer.ClickStartButton();
            return (operating, timer.ReadAlarm(), timer.Alarm.Calls.Count);
        }));

        Assert.Multiple(
            () => Assert.Contains("Unexpected alarm error", output),
            () => Assert.Equal((("Stop", false), ("Start", true), 2), result));
    }

    [Fact]
    public async Task Stop_while_the_sound_plays_writes_no_error_to_trace()
    {
        var (isDisposed, output) = await CaptureTrace(() => RunInView(TenOClock, async timer =>
        {
            timer.Alarm.Sound = token => Task.Delay(Timeout.InfiniteTimeSpan, token);
            await timer.ExpireThirtyMinutes();
            var token = timer.Alarm.Calls.Last();

            timer.ClickStartButton();
            await timer.WaitUntil(() => IsSourceDisposed(token));
            return IsSourceDisposed(token);
        }));

        Assert.Equal((true, false), (isDisposed, output.Contains(AlarmErrorText, StringComparison.Ordinal)));
    }

    [Fact]
    public async Task Stopped_alarm_disposes_its_cancellation_source_after_the_last_sound()
    {
        var result = await RunInView(TenOClock, async timer =>
        {
            var sound = new TaskCompletionSource();
            timer.Alarm.Sound = _ => sound.Task;
            await timer.ExpireThirtyMinutes();
            var token = timer.Alarm.Calls.Last();

            timer.ClickStartButton();
            await timer.WaitForPossibleUpdates();
            var isDisposedDuringSound = IsSourceDisposed(token);

            sound.SetResult();
            await timer.WaitUntil(() => IsSourceDisposed(token));
            return (isDisposedDuringSound, IsSourceDisposed(token));
        });

        Assert.Equal((false, true), result);
    }

    [Fact]
    public async Task Timer_without_a_duration_expires_at_the_selected_start()
    {
        var result = await RunInView(TenOClock, async timer =>
        {
            TimerDriver.Act(() => timer.View.tpStartTime.SelectedTime = new TimeSpan(14, 0, 0));
            var countdown = await timer.Start();

            timer.Clock.Now = new DateTime(2026, 12, 1, 13, 59, 59);
            await timer.WaitUntil(() => timer.CountdownText != countdown);
            var beforeExpiry = (timer.CountdownText, timer.Alarm.Calls.Count);

            timer.Clock.Now = new DateTime(2026, 12, 1, 14, 0, 0);
            await timer.WaitUntil(() => timer.Alarm.Calls.Count > 0);
            return (countdown, beforeExpiry, (timer.ButtonText, timer.Alarm.Calls.Count));
        });

        Assert.Equal(("04:00:00", ("00:00:01", 0), ("Stop", 1)), result);
    }

    [Theory]
    [InlineData(9, 59)]
    [InlineData(10, 0)]
    public async Task Alarm_starts_immediately_if_the_end_is_not_in_the_future(int hour, int minute)
    {
        var result = await RunInView(TenOClock, async timer =>
        {
            TimerDriver.Act(() => timer.View.tpStartTime.SelectedTime = new TimeSpan(hour, minute, 0));
            timer.ClickStartButton();
            await timer.WaitUntil(() => timer.Alarm.Calls.Count > 0);
            return (timer.ButtonText, timer.Alarm.Calls.Count);
        });

        Assert.Equal(("Stop", 1), result);
    }

    [Theory]
    [InlineData("100000000")]
    [InlineData("2147483648")]
    [InlineData("abc")]
    public async Task Timer_does_not_start_with_an_invalid_duration(string hours)
    {
        var result = await RunInView(TenOClock, async timer =>
        {
            TimerDriver.Act(() => timer.View.tbHours.Text = hours);
            timer.ClickStartButton();
            await timer.WaitForPossibleUpdates();
            return (timer.View.IsRunning, timer.ButtonText, timer.Alarm.Calls.Count);
        });

        Assert.Equal((false, "Start", 0), result);
    }

    [Theory]
    [InlineData("100000000")]
    [InlineData("abc")]
    public async Task Error_is_visible_after_a_start_with_an_invalid_duration(string hours)
    {
        var result = await RunInView(TenOClock, timer =>
        {
            TimerDriver.Act(() => timer.View.tbHours.Text = hours);
            var visibleBeforeStart = timer.IsErrorVisible;
            timer.ClickStartButton();
            return Task.FromResult((visibleBeforeStart, timer.IsErrorVisible, timer.View.lblDurationError.Text));
        });

        Assert.Equal((false, true, "Invalid duration"), result);
    }

    [Fact]
    public async Task Error_disappears_after_a_change_of_the_hours()
        => Assert.False(await IsErrorVisibleAfter(view => view.tbHours.Text = "200000000"));

    [Fact]
    public async Task Error_disappears_after_a_change_of_the_minutes()
        => Assert.False(await IsErrorVisibleAfter(view => view.tbMinutes.Text = "1"));

    [Fact]
    public async Task Error_disappears_after_a_change_of_the_start_date()
        => Assert.False(await IsErrorVisibleAfter(
            view => view.dpStartDate.SelectedDate = TenOClock.Date.AddDays(1)));

    [Fact]
    public async Task Error_disappears_after_a_change_of_the_start_time()
        => Assert.False(await IsErrorVisibleAfter(
            view => view.tpStartTime.SelectedTime = new TimeSpan(9, 0, 0)));

    [Fact]
    public async Task Error_stays_visible_after_a_clock_update_but_disappears_after_a_successful_start()
    {
        var result = await RunInView(new DateTime(2099, 12, 31, 23, 30, 0), async timer =>
        {
            TimerDriver.Act(() => timer.View.tbMinutes.Text = "30");
            timer.ClickStartButton();
            var afterFailedStart = (timer.View.IsRunning, timer.IsErrorVisible);

            var startBeforeUpdate = timer.ReadStart();
            timer.Clock.Now -= TimeSpan.FromMinutes(1);
            await timer.WaitUntil(() => timer.ReadStart() != startBeforeUpdate);
            var afterUpdate = (timer.ReadStart(), timer.IsErrorVisible);

            timer.ClickStartButton();
            return (afterFailedStart, afterUpdate, (timer.View.IsRunning, timer.IsErrorVisible));
        });

        Assert.Equal(
            ((false, true), (new DateTime(2099, 12, 31, 23, 29, 0), true), (true, false)),
            result);
    }

    [Theory]
    [InlineData(3, 28)]
    [InlineData(10, 31)]
    public async Task Clock_change_does_not_change_the_duration(int month, int day)
    {
        var result = await RunInView(new DateTime(2027, month, day, 0, 45, 0), async timer =>
        {
            timer.Clock.TimeZone = Berlin;
            TimerDriver.Act(() => timer.View.tbHours.Text = "2");
            var countdown = await timer.Start();

            timer.Clock.Now += TimeSpan.FromMinutes(30);
            await timer.WaitUntil(() => timer.CountdownText != countdown);
            return (countdown, timer.CountdownText);
        });

        Assert.Equal(("02:00:00", "01:30:00"), result);
    }

    [Theory]
    [InlineData(3, 28)]
    [InlineData(10, 31)]
    public async Task Selected_start_can_be_a_skipped_or_repeated_time(int month, int day)
    {
        var countdown = await RunInView(new DateTime(2027, month, day, 0, 0, 0), timer =>
        {
            timer.Clock.TimeZone = Berlin;
            TimerDriver.Act(() => timer.View.tpStartTime.SelectedTime = new TimeSpan(2, 30, 0));
            return timer.StartThirtyMinutes();
        });

        Assert.Equal("02:00:00", countdown);
    }

    [Theory]
    [InlineData("30", true)]
    [InlineData("31", false)]
    public async Task Latest_end_is_the_last_local_minute(string minutes, bool expected)
    {
        var isRunning = await RunInView(new DateTime(2099, 12, 31, 22, 29, 0), timer =>
        {
            timer.Clock.TimeZone = Berlin;
            TimerDriver.Act(() => timer.View.tbMinutes.Text = minutes);
            timer.ClickStartButton();
            return Task.FromResult(timer.View.IsRunning);
        });

        Assert.Equal(expected, isRunning);
    }

    [Theory]
    [InlineData("0", true)]
    [InlineData("-1", false)]
    public async Task Earliest_end_is_the_first_local_minute(string minutes, bool expected)
    {
        var isRunning = await RunInView(new DateTime(2000, 1, 1, 12, 0, 0), timer =>
        {
            timer.Clock.TimeZone = Berlin;
            TimerDriver.Act(() => timer.View.tpStartTime.SelectedTime = TimeSpan.Zero);
            TimerDriver.Act(() => timer.View.tbMinutes.Text = minutes);
            timer.ClickStartButton();
            return Task.FromResult(timer.View.IsRunning);
        });

        Assert.Equal(expected, isRunning);
    }

    private static async Task<(T Result, string Output)> CaptureTrace<T>(Func<Task<T>> test)
    {
        using var output = new StringWriter();
        using var listener = new TextWriterTraceListener(output);
        Trace.Listeners.Add(listener);

        try
        {
            return (await test(), output.ToString());
        }
        finally
        {
            Trace.Listeners.Remove(listener);
        }
    }

    private static bool IsSourceDisposed(CancellationToken token)
    {
        try
        {
            _ = token.WaitHandle;
            return false;
        }
        catch (ObjectDisposedException)
        {
            return true;
        }
    }

    private async Task<bool> IsErrorVisibleAfter(Action<TimerView> change)
    {
        var (visibleBefore, visibleAfter) = await RunInView(TenOClock, timer =>
        {
            TimerDriver.Act(() => timer.View.tbHours.Text = "100000000");
            timer.ClickStartButton();
            var visibleBeforeChange = timer.IsErrorVisible;
            TimerDriver.Act(() => change(timer.View));
            return Task.FromResult((visibleBeforeChange, timer.IsErrorVisible));
        });

        Assert.True(visibleBefore);
        return visibleAfter;
    }

    private static async Task<(DateTime Start, string? Countdown)> StartAgainAtThreeOClock(TimerDriver timer)
    {
        var threeOClock = new DateTime(2026, 12, 1, 15, 0, 0);
        timer.Clock.Now = threeOClock;
        await timer.WaitUntil(() => timer.ReadStart() == threeOClock);
        return (timer.ReadStart(), await timer.StartThirtyMinutes());
    }

    private Task<T> RunInView<T>(DateTime now, Func<TimerDriver, Task<T>> test)
    {
        var cancellationToken = TestContext.Current.CancellationToken;

        return fixture.Session.Dispatch<T>(async () =>
        {
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("de-DE");
            var clock = new TestClock(now);
            var alarm = new SilentAlarm();
            var view = new TimerView(clock, alarm.Play);
            view.Limits = (new DateTime(2000, 1, 1), new DateTime(2099, 12, 31, 23, 59, 0));
            var timer = new TimerDriver(view, clock, alarm, cancellationToken);
            var window = new Window { Content = view };

            try
            {
                TimerDriver.Act(window.Show);
                return await test(timer);
            }
            finally
            {
                if (view.IsRunning)
                    timer.ClickStartButton();

                window.Close();
            }
        }, cancellationToken);
    }

    private sealed class TimerDriver(
        TimerView view, TestClock clock, SilentAlarm alarm, CancellationToken cancellationToken)
    {
        public TimerView View => view;
        public TestClock Clock => clock;
        public SilentAlarm Alarm => alarm;
        public string? ButtonText => view.btnStart.Content as string;
        public string? CountdownText => view.lblCountdown.IsVisible ? view.lblCountdown.Text : null;
        public bool IsErrorVisible => view.lblDurationError.IsVisible;

        public DateTime ReadStart()
            => view.dpStartDate.SelectedDate!.Value.Date + view.tpStartTime.SelectedTime!.Value;

        public (string? ButtonText, bool IsCancelled) ReadAlarm()
            => (ButtonText, alarm.Calls.Last().IsCancellationRequested);

        public static void Act(Action action)
        {
            action();
            Dispatcher.UIThread.RunJobs();
        }

        public void ClickStartButton()
            => Act(() => view.btnStart.RaiseEvent(new RoutedEventArgs(Button.ClickEvent)));

        public async Task<string?> Start()
        {
            ClickStartButton();
            await WaitUntil(() => CountdownText is not null);
            return CountdownText;
        }

        public Task<string?> StartThirtyMinutes()
        {
            Act(() => view.tbMinutes.Text = "30");
            return Start();
        }

        public async Task ExpireThirtyMinutes()
        {
            var calls = alarm.Calls.Count;
            await StartThirtyMinutes();
            clock.Now += TimeSpan.FromMinutes(30);
            await WaitUntil(() => alarm.Calls.Count > calls);
        }

        public Task WaitForPause() => WaitUntil(() => clock.HasPendingTimer);

        public async Task WaitUntil(Func<bool> condition)
        {
            var deadline = Environment.TickCount64 + 10_000;

            while (!condition() && Environment.TickCount64 < deadline)
                await Task.Delay(25, cancellationToken);
        }

        public Task WaitForPossibleUpdates() => Task.Delay(700, cancellationToken);
    }
}
