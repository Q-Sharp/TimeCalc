using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Threading;
using TimeCalc.Views;
using Xunit;

namespace TimeCalc.Tests;

[Collection(HeadlessCollectionDefinition.Name)]
public class TimerViewTests(HeadlessFixture fixture)
{
    private static readonly DateTime TenOClock = new(2026, 12, 1, 10, 0, 0);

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
            TimerDriver.Act(() => timer.View.tpInitTime.SelectedTime = new TimeSpan(9, 50, 0));
            timer.Clock.Now = new DateTime(2026, 12, 1, 10, 5, 0);
            await timer.WaitForPossibleUpdates();
            var start = timer.ReadStart();
            return (start, await timer.StartThirtyMinutes());
        });

        Assert.Equal((new DateTime(2026, 12, 1, 9, 50, 0), "00:15:00"), result);
    }

    [Fact]
    public async Task Start_field_stops_following_when_only_the_date_changes()
    {
        var start = await RunInView(TenOClock, async timer =>
        {
            TimerDriver.Act(() => timer.View.dpInitDate.SelectedDate = new DateTimeOffset(new DateTime(2026, 12, 2)));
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

    private Task<T> RunInView<T>(DateTime now, Func<TimerDriver, Task<T>> test)
    {
        var cancellationToken = TestContext.Current.CancellationToken;

        return fixture.Session.Dispatch<T>(async () =>
        {
            var clock = new TestClock(now);
            var view = new TimerView(clock);
            var timer = new TimerDriver(view, clock, cancellationToken);
            var window = new Window { Content = view };

            try
            {
                TimerDriver.Act(window.Show);
                return await test(timer);
            }
            finally
            {
                if (timer.IsStarted)
                    timer.ClickStartButton();

                window.Close();
            }
        }, cancellationToken);
    }

    private sealed class TimerDriver(TimerView view, TestClock clock, CancellationToken cancellationToken)
    {
        public TimerView View => view;
        public TestClock Clock => clock;
        public bool IsStarted { get; private set; }

        public DateTime ReadStart()
            => view.dpInitDate.SelectedDate!.Value.Date + view.tpInitTime.SelectedTime!.Value;

        public static void Act(Action action)
        {
            action();
            Dispatcher.UIThread.RunJobs();
        }

        public void ClickStartButton()
            => Act(() =>
            {
                view.btnStart.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                IsStarted = !IsStarted;
            });

        public async Task<string?> StartThirtyMinutes()
        {
            Act(() => view.tbMinutes.Text = "30");
            ClickStartButton();
            await WaitUntil(() => view.btnStart.Content is not "Start");
            return view.btnStart.Content as string;
        }

        public async Task WaitUntil(Func<bool> condition)
        {
            var deadline = Environment.TickCount64 + 2000;

            while (!condition() && Environment.TickCount64 < deadline)
                await Task.Delay(25, cancellationToken);
        }

        public Task WaitForPossibleUpdates() => Task.Delay(700, cancellationToken);
    }
}
