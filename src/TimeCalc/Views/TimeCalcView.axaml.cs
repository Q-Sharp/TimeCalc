using System.Globalization;
using Avalonia.Controls;

namespace TimeCalc.Views;

public partial class TimeCalcView : UserControl
{
    private bool _ignorePickerEvents;
    private DateTime _start;
    private DateTime _end;
    private (string? Hours, string? Minutes) _handledDuration;

    private DateTime Start
    {
        get => _start;
        set
        {
            _start = value;
            _ignorePickerEvents = true;
            dpStartDate.SelectedDate = new DateTimeOffset(value.Date);
            tpStartTime.SelectedTime = value.TimeOfDay;
            _ignorePickerEvents = false;
        }
    }

    private DateTime End
    {
        get => _end;
        set
        {
            _end = value;
            _ignorePickerEvents = true;
            dpEndDate.SelectedDate = new DateTimeOffset(value.Date);
            tpEndTime.SelectedTime = value.TimeOfDay;
            _ignorePickerEvents = false;
        }
    }

    public TimeCalcView()
    {
        InitializeComponent();
        var now = DateTimeCalculator.TruncateToMinute(DateTime.Now);
        Start = now;
        End = now;
    }

    private void StartDate_Changed(object? sender, DatePickerSelectedValueChangedEventArgs e) => Picker_Changed();
    private void StartTime_Changed(object? sender, TimePickerSelectedValueChangedEventArgs e) => Picker_Changed();
    private void EndDate_Changed(object? sender, DatePickerSelectedValueChangedEventArgs e) => Picker_Changed();
    private void EndTime_Changed(object? sender, TimePickerSelectedValueChangedEventArgs e) => Picker_Changed();

    private void Picker_Changed()
    {
        if (_ignorePickerEvents)
            return;

        _start = Compose(dpStartDate, tpStartTime);
        _end = Compose(dpEndDate, tpEndTime);

        var (hours, minutes) = DateTimeCalculator.AbsoluteDifference(_start, _end);

        tbHours.Text = hours.ToString(CultureInfo.CurrentCulture);
        tbMinutes.Text = minutes.ToString(CultureInfo.CurrentCulture);
        _handledDuration = (tbHours.Text, tbMinutes.Text);
        lblDurationError.IsVisible = false;
    }

    private void Duration_TextChanged(object? sender, TextChangedEventArgs e)
    {
        var duration = (tbHours.Text, tbMinutes.Text);

        if (duration == _handledDuration)
            return;

        _handledDuration = duration;

        var (min, max) = dpEndDate.GetLimits();
        var end = DateTimeCalculator.AddDuration(Start, tbHours.Text, tbMinutes.Text, min, max);

        lblDurationError.IsVisible = end is null;

        if (end is not null)
            End = end.Value;
    }

    private static DateTime Compose(DatePicker datePicker, TimePicker timePicker)
        => DateTimeCalculator.TruncateToMinute(
            DateTimeCalculator.Compose(datePicker.SelectedDate?.Date, timePicker.SelectedTime, DateTime.Today));
}
