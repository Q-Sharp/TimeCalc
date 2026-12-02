using System.Globalization;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Threading;
using Avalonia.VisualTree;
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
            view.tpStartTime.SelectedTime!.Value.Ticks % TimeSpan.TicksPerMinute,
            view.tpEndTime.SelectedTime!.Value.Ticks % TimeSpan.TicksPerMinute));

        Assert.Equal((0L, 0L), result);
    }

    [Theory]
    [InlineData("100000000")]
    [InlineData("2147483648")]
    [InlineData("5x")]
    public async Task Invalid_duration_does_not_change_the_end(string hours)
    {
        var end = await RunInView(view =>
        {
            SelectRange(view, new TimeSpan(10, 0, 0), new TimeSpan(15, 0, 0));
            Act(() => view.tbHours.Text = hours);
            return ReadEnd(view);
        });

        Assert.Equal(new DateTime(2026, 12, 1, 15, 0, 0), end);
    }

    [Fact]
    public async Task End_can_be_on_the_last_day_of_the_range()
    {
        var result = await RunInView(view =>
        {
            SelectRange(view, new TimeSpan(10, 0, 0), new TimeSpan(10, 0, 0));
            Act(() => view.dpStartDate.SelectedDate = new DateTime(2099, 12, 30));
            Act(() => view.tbHours.Text = "24");
            Act(() => view.tbMinutes.Text = "0");
            return (ReadEnd(view), view.lblDurationError.IsVisible);
        });

        Assert.Equal((new DateTime(2099, 12, 31, 10, 0, 0), false), result);
    }

    public static TheoryData<DateTime, string, DateTime, bool> EndsNearTheLimits => new()
    {
        { new DateTime(2099, 12, 31, 23, 29, 0), "30", new DateTime(2099, 12, 31, 23, 59, 0), false },
        { new DateTime(2099, 12, 31, 23, 29, 0), "31", new DateTime(2099, 12, 31, 23, 29, 0), true },
        { new DateTime(2000, 1, 1, 0, 30, 0), "-30", new DateTime(2000, 1, 1, 0, 0, 0), false },
        { new DateTime(2000, 1, 1, 0, 30, 0), "-31", new DateTime(2000, 1, 1, 0, 30, 0), true },
    };

    [Theory]
    [MemberData(nameof(EndsNearTheLimits))]
    public async Task End_changes_at_a_limit_but_not_one_minute_outside_it(
        DateTime start, string minutes, DateTime expectedEnd, bool isErrorExpected)
    {
        var result = await RunInView(view =>
        {
            SelectRange(view, start, start);
            Act(() => view.tbMinutes.Text = minutes);
            return (ReadEnd(view), view.lblDurationError.IsVisible);
        });

        Assert.Equal((expectedEnd, isErrorExpected), result);
    }

    [Theory]
    [InlineData("100000000")]
    [InlineData("5x")]
    public async Task Error_is_visible_after_an_invalid_duration(string hours)
    {
        var result = await RunInView(view =>
        {
            SelectRange(view, new TimeSpan(10, 0, 0), new TimeSpan(12, 0, 0));
            var visibleBefore = view.lblDurationError.IsVisible;
            Act(() => view.tbHours.Text = hours);
            return (visibleBefore, view.lblDurationError.IsVisible, view.lblDurationError.Text);
        });

        Assert.Equal((false, true, "Invalid duration"), result);
    }

    [Fact]
    public async Task Error_stays_visible_after_a_second_invalid_duration()
        => Assert.True(await IsErrorVisibleAfter(view => view.tbHours.Text = "200000000"));

    [Fact]
    public async Task Error_disappears_after_a_valid_duration()
        => Assert.False(await IsErrorVisibleAfter(view => view.tbHours.Text = "3"));

    [Fact]
    public async Task Error_disappears_after_a_change_of_the_start_date()
        => Assert.False(await IsErrorVisibleAfter(
            view => view.dpStartDate.SelectedDate = Day.AddDays(1)));

    [Fact]
    public async Task Error_disappears_after_a_change_of_the_start_time()
        => Assert.False(await IsErrorVisibleAfter(
            view => view.tpStartTime.SelectedTime = new TimeSpan(9, 0, 0)));

    [Fact]
    public async Task Error_disappears_after_a_change_of_the_end_date()
        => Assert.False(await IsErrorVisibleAfter(
            view => view.dpEndDate.SelectedDate = Day.AddDays(1)));

    [Fact]
    public async Task Error_disappears_after_a_change_of_the_end_time()
        => Assert.False(await IsErrorVisibleAfter(
            view => view.tpEndTime.SelectedTime = new TimeSpan(13, 0, 0)));

    [Fact]
    public async Task Date_pickers_use_the_short_date_format_of_the_culture()
    {
        var result = await RunInView(view => (view.dpStartDate.DisplayFormat, view.dpEndDate.FirstDayOfWeek));

        Assert.Equal(("dd.MM.yyyy", DayOfWeek.Monday), result);
    }

    [Fact]
    public async Task Start_date_can_be_cleared_and_selected_again()
    {
        var result = await RunInView(view =>
        {
            SelectRange(view, new TimeSpan(10, 0, 0), new TimeSpan(12, 0, 0));
            Act(() => view.dpStartDate.SelectedDate = null);
            Act(() => view.dpStartDate.SelectedDate = Day);
            return (view.tbHours.Text, view.tbMinutes.Text, view.lblDurationError.IsVisible);
        });

        Assert.Equal(("2", "0", false), result);
    }

    [Theory]
    [InlineData("01.01.0001")]
    [InlineData("31.12.9999")]
    [InlineData("31.12.1999")]
    public async Task Typed_date_outside_the_limits_keeps_the_last_date(string text)
    {
        var result = await RunInView(view =>
        {
            SelectRange(view, new TimeSpan(10, 0, 0), new TimeSpan(12, 0, 0));
            TypeAndPressEnter(view.dpStartDate, text);
            return (view.dpStartDate.SelectedDate, ReadText(view.dpStartDate), HasErrors(view.dpStartDate), view.tbHours.Text);
        });

        Assert.Equal(((DateTime?)Day, "01.12.2026", false, "2"), result);
    }

    [Fact]
    public async Task Typed_text_that_is_not_a_date_keeps_the_last_date()
    {
        var result = await RunInView(view =>
        {
            SelectRange(view, new TimeSpan(10, 0, 0), new TimeSpan(12, 0, 0));
            TypeAndLeave(view, view.dpStartDate, "abc");
            return (view.dpStartDate.SelectedDate, ReadText(view.dpStartDate), HasErrors(view.dpStartDate));
        });

        Assert.Equal(((DateTime?)Day, "01.12.2026", false), result);
    }

    [Fact]
    public async Task Cleared_date_keeps_the_last_date()
    {
        var result = await RunInView(view =>
        {
            SelectRange(view, new TimeSpan(10, 0, 0), new TimeSpan(12, 0, 0));
            TypeAndPressEnter(view.dpEndDate, "");
            return (view.dpEndDate.SelectedDate, ReadText(view.dpEndDate));
        });

        Assert.Equal(((DateTime?)Day, "01.12.2026"), result);
    }

    [Fact]
    public async Task Typed_date_changes_the_duration()
    {
        var result = await RunInView(view =>
        {
            SelectRange(view, new TimeSpan(10, 0, 0), new TimeSpan(12, 0, 0));
            TypeAndPressEnter(view.dpStartDate, "04.12.2026");
            return (view.dpStartDate.SelectedDate, view.tbHours.Text, view.tbMinutes.Text);
        });

        Assert.Equal(((DateTime?)new DateTime(2026, 12, 4), "70", "0"), result);
    }

    [Fact]
    public async Task Typed_text_that_is_not_a_time_keeps_the_last_time()
    {
        var result = await RunInView(view =>
        {
            SelectRange(view, new TimeSpan(10, 0, 0), new TimeSpan(12, 0, 0));
            TypeAndPressEnter(view.tpStartTime, "25:99");
            return (view.tpStartTime.SelectedTime, ReadText(view.tpStartTime), HasErrors(view.tpStartTime));
        });

        Assert.Equal(((TimeSpan?)new TimeSpan(10, 0, 0), "10:00", false), result);
    }

    [Fact]
    public async Task Picked_date_outside_the_limits_is_not_accepted()
    {
        var result = await RunInView(view =>
        {
            SelectRange(view, new TimeSpan(10, 0, 0), new TimeSpan(12, 0, 0));
            Act(() => view.dpStartDate.SelectedDate = new DateTime(1, 1, 1));
            return (view.dpStartDate.SelectedDate, view.tbHours.Text);
        });

        Assert.Equal(((DateTime?)Day, "2"), result);
    }

    private static TextBox InnerTextBox(TemplatedControl picker)
        => picker.GetVisualDescendants().OfType<TextBox>().First(textBox => textBox.Name == "PART_TextBox");

    private static string? ReadText(TemplatedControl picker) => InnerTextBox(picker).Text;

    private static bool HasErrors(Control picker) => DataValidationErrors.GetHasErrors(picker);

    private static void TypeAndPressEnter(TemplatedControl picker, string text)
    {
        Act(() => InnerTextBox(picker).Text = text);
        Act(() => picker.RaiseEvent(new KeyEventArgs { RoutedEvent = InputElement.KeyDownEvent, Key = Key.Enter }));
    }

    private static void TypeAndLeave(TimeCalcView view, TemplatedControl picker, string text)
    {
        var textBox = InnerTextBox(picker);
        Act(() => textBox.Focus());
        Act(() => textBox.Text = text);
        Act(() => view.tbHours.Focus());
    }

    private async Task<bool> IsErrorVisibleAfter(Action<TimeCalcView> change)
    {
        var (visibleBefore, visibleAfter) = await RunInView(view =>
        {
            SelectRange(view, new TimeSpan(10, 0, 0), new TimeSpan(12, 0, 0));
            Act(() => view.tbHours.Text = "100000000");
            var visibleBeforeChange = view.lblDurationError.IsVisible;
            Act(() => change(view));
            return (visibleBeforeChange, view.lblDurationError.IsVisible);
        });

        Assert.True(visibleBefore);
        return visibleAfter;
    }

    private Task<T> RunInView<T>(Func<TimeCalcView, T> test)
        => fixture.Session.Dispatch<T>(() =>
        {
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("de-DE");
            var view = new TimeCalcView();
            view.Limits = (new DateTime(2000, 1, 1), new DateTime(2099, 12, 31, 23, 59, 0));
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
        => SelectRange(view, Day + start, Day + end);

    private static void SelectRange(TimeCalcView view, DateTime start, DateTime end)
    {
        Act(() => view.dpStartDate.SelectedDate = start.Date);
        Act(() => view.tpStartTime.SelectedTime = start.TimeOfDay);
        Act(() => view.dpEndDate.SelectedDate = end.Date);
        Act(() => view.tpEndTime.SelectedTime = end.TimeOfDay);
    }

    private static DateTime ReadEnd(TimeCalcView view)
        => view.dpEndDate.SelectedDate!.Value.Date + view.tpEndTime.SelectedTime!.Value;
}
