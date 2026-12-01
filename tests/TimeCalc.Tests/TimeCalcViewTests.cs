using Avalonia.Controls;
using Avalonia.Threading;
using TimeCalc.Views;
using Xunit;

namespace TimeCalc.Tests;

[Collection(HeadlessCollectionDefinition.Name)]
public class TimeCalcViewTests(HeadlessFixture fixture)
{
    private static readonly DateTime Day = new(2026, 12, 1);

    [Fact]
    public async Task End_before_start_stays()
    {
        var result = await RunInView(view =>
        {
            SelectRange(view, new TimeSpan(10, 0, 0), new TimeSpan(8, 0, 0));
            return (ReadEnd(view), view.tbHours.Text, view.tbMinutes.Text);
        });

        Assert.Equal((new DateTime(2026, 12, 1, 8, 0, 0), "2", "0"), result);
    }

    [Fact]
    public async Task Seconds_of_the_start_are_ignored()
    {
        var result = await RunInView(view =>
        {
            SelectRange(view, new TimeSpan(10, 0, 45), new TimeSpan(12, 0, 0));
            return (ReadEnd(view), view.tbHours.Text, view.tbMinutes.Text);
        });

        Assert.Equal((new DateTime(2026, 12, 1, 12, 0, 0), "2", "0"), result);
    }

    [Fact]
    public async Task Typed_duration_changes_the_end()
    {
        var result = await RunInView(view =>
        {
            SelectRange(view, new TimeSpan(10, 0, 0), new TimeSpan(11, 0, 0));
            Act(() => view.tbHours.Text = "5");
            Act(() => view.tbMinutes.Text = "15");
            return (ReadEnd(view), view.tbHours.Text, view.tbMinutes.Text);
        });

        Assert.Equal((new DateTime(2026, 12, 1, 15, 15, 0), "5", "15"), result);
    }

    [Fact]
    public async Task End_agrees_with_three_and_then_two_typed_hours()
    {
        var result = await RunInView(view =>
        {
            SelectRange(view, new TimeSpan(10, 0, 0), new TimeSpan(12, 0, 0));
            Act(() => view.tbHours.Text = "3");
            var endAfterThree = ReadEnd(view);
            Act(() => view.tbHours.Text = "2");
            return (endAfterThree, ReadEnd(view));
        });

        Assert.Equal((new DateTime(2026, 12, 1, 13, 0, 0), new DateTime(2026, 12, 1, 12, 0, 0)), result);
    }

    [Fact]
    public async Task Typed_ninety_minutes_stay_ninety_minutes()
    {
        var result = await RunInView(view =>
        {
            SelectRange(view, new TimeSpan(10, 0, 0), new TimeSpan(12, 0, 0));
            Act(() => view.tbHours.Text = "0");
            Act(() => view.tbMinutes.Text = "90");
            return (ReadEnd(view), view.tbHours.Text, view.tbMinutes.Text);
        });

        Assert.Equal((new DateTime(2026, 12, 1, 11, 30, 0), "0", "90"), result);
    }

    [Fact]
    public async Task Initial_times_are_full_minutes()
    {
        var result = await RunInView(view => (
            view.tpInitTime.SelectedTime!.Value.Ticks % TimeSpan.TicksPerMinute,
            view.tpResultTime.SelectedTime!.Value.Ticks % TimeSpan.TicksPerMinute));

        Assert.Equal((0L, 0L), result);
    }

    private Task<T> RunInView<T>(Func<TimeCalcView, T> test)
        => fixture.Session.Dispatch<T>(() =>
        {
            var view = new TimeCalcView();
            var window = new Window { Content = view };

            try
            {
                Act(window.Show);
                return test(view);
            }
            finally
            {
                window.Close();
            }
        }, TestContext.Current.CancellationToken);

    private static void Act(Action action)
    {
        action();
        Dispatcher.UIThread.RunJobs();
    }

    private static void SelectRange(TimeCalcView view, TimeSpan start, TimeSpan end)
    {
        Act(() => view.dpInitDate.SelectedDate = new DateTimeOffset(Day));
        Act(() => view.tpInitTime.SelectedTime = start);
        Act(() => view.dpResultDate.SelectedDate = new DateTimeOffset(Day));
        Act(() => view.tpResultTime.SelectedTime = end);
    }

    private static DateTime ReadEnd(TimeCalcView view)
        => view.dpResultDate.SelectedDate!.Value.Date + view.tpResultTime.SelectedTime!.Value;
}
