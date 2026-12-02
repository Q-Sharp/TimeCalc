using System.Globalization;
using Avalonia.Controls;

namespace TimeCalc.Views;

public partial class TimeCalcView : UserControl
{
    private bool _ignorePickerEvents;
    private DateTime _start;
    private (string? Hours, string? Minutes) _handledDuration;

    internal (DateTime Min, DateTime Max) Limits { get; set; }

    public TimeCalcView()
    {
        InitializeComponent();
        Limits = DateLimits.Around(DateTime.Today);
        _start = DateTimeCalculator.TruncateToMinute(DateTime.Now);
        SetPickers(dpStartDate, tpStartTime, _start);
        SetPickers(dpEndDate, tpEndTime, _start);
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
        var end = Compose(dpEndDate, tpEndTime);

        var (hours, minutes) = DateTimeCalculator.AbsoluteDifference(_start, end);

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

        var (min, max) = Limits;
        var end = DateTimeCalculator.AddDuration(_start, tbHours.Text, tbMinutes.Text, min, max);

        lblDurationError.IsVisible = end is null;

        if (end is not null)
            SetPickers(dpEndDate, tpEndTime, end.Value);
    }

    private void SetPickers(DatePicker datePicker, TimePicker timePicker, DateTime value)
    {
        _ignorePickerEvents = true;
        datePicker.SelectedDate = new DateTimeOffset(value.Date);
        timePicker.SelectedTime = value.TimeOfDay;
        _ignorePickerEvents = false;
    }

    private static DateTime Compose(DatePicker datePicker, TimePicker timePicker)
        => DateTimeCalculator.TruncateToMinute(
            DateTimeCalculator.Compose(datePicker.SelectedDate?.Date, timePicker.SelectedTime, DateTime.Today));
}
