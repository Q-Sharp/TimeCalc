using System.Globalization;
using Avalonia.Controls;

namespace TimeCalc.Views;

public partial class TimeCalcView : UserControl
{
    private bool _ignorePickerEvents;
    private DateTime _init;
    private DateTime _result;
    private (string? Hours, string? Minutes) _handledDuration;

    private DateTime Init
    {
        get => _init;
        set
        {
            _init = value;
            _ignorePickerEvents = true;
            dpInitDate.SelectedDate = new DateTimeOffset(value.Date);
            tpInitTime.SelectedTime = value.TimeOfDay;
            _ignorePickerEvents = false;
        }
    }

    private DateTime Result
    {
        get => _result;
        set
        {
            _result = value;
            _ignorePickerEvents = true;
            dpResultDate.SelectedDate = new DateTimeOffset(value.Date);
            tpResultTime.SelectedTime = value.TimeOfDay;
            _ignorePickerEvents = false;
        }
    }

    public TimeCalcView()
    {
        InitializeComponent();
        var now = DateTimeCalculator.TruncateToMinute(DateTime.Now);
        Init = now;
        Result = now;
    }

    private void InitDate_Changed(object? sender, DatePickerSelectedValueChangedEventArgs e) => Picker_Changed();
    private void InitTime_Changed(object? sender, TimePickerSelectedValueChangedEventArgs e) => Picker_Changed();
    private void ResultDate_Changed(object? sender, DatePickerSelectedValueChangedEventArgs e) => Picker_Changed();
    private void ResultTime_Changed(object? sender, TimePickerSelectedValueChangedEventArgs e) => Picker_Changed();

    private void Picker_Changed()
    {
        if (_ignorePickerEvents)
            return;

        _init = Compose(dpInitDate, tpInitTime);
        _result = Compose(dpResultDate, tpResultTime);

        var (hours, minutes) = DateTimeCalculator.AbsoluteDifference(_init, _result);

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

        var end = DateTimeCalculator.AddDuration(
            Init,
            tbHours.Text,
            tbMinutes.Text,
            dpResultDate.MinYear.Date,
            dpResultDate.MaxYear.Date.AddDays(1).AddMinutes(-1));

        lblDurationError.IsVisible = end is null;

        if (end is not null)
            Result = end.Value;
    }

    private static DateTime Compose(DatePicker datePicker, TimePicker timePicker)
        => DateTimeCalculator.TruncateToMinute(
            DateTimeCalculator.Compose(datePicker.SelectedDate?.Date, timePicker.SelectedTime, DateTime.Today));
}
