using System.Globalization;
using Avalonia.Controls;
using DatePicker = Ursa.Controls.DatePicker;
using TimePicker = Ursa.Controls.TimePicker;

namespace TimeCalc.Views;

public partial class TimeCalcView : UserControl
{
    private bool _ignorePickerEvents;
    private DateTime _start;
    private (string? Hours, string? Minutes) _handledDuration;

    private (DateTime Min, DateTime Max) _limits;

    internal (DateTime Min, DateTime Max) Limits
    {
        get => _limits;
        set
        {
            _limits = value;
            dpStartDate.Limits = value;
            dpEndDate.Limits = value;
        }
    }

    public TimeCalcView()
    {
        InitializeComponent();
        Limits = DateLimits.Around(DateTime.Today);
        dpStartDate.UseSystemDateFormat();
        dpEndDate.UseSystemDateFormat();
        dpStartDate.OnSelectionChanged(Picker_Changed);
        tpStartTime.OnSelectionChanged(Picker_Changed);
        dpEndDate.OnSelectionChanged(Picker_Changed);
        tpEndTime.OnSelectionChanged(Picker_Changed);
        _start = DateTimeCalculator.TruncateToMinute(DateTime.Now);
        SetPickers(dpStartDate, tpStartTime, _start);
        SetPickers(dpEndDate, tpEndTime, _start);
    }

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
        datePicker.SelectedDate = value.Date;
        timePicker.SelectedTime = value.TimeOfDay;
        _ignorePickerEvents = false;
    }

    private static DateTime Compose(DatePicker datePicker, TimePicker timePicker)
        => DateTimeCalculator.TruncateToMinute(
            DateTimeCalculator.Compose(datePicker.SelectedDate?.Date, timePicker.SelectedTime, DateTime.Today));
}
