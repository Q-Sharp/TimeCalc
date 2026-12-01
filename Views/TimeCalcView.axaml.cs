using Avalonia.Controls;

namespace TimeCalc.Views;

public partial class TimeCalcView : UserControl
{
    private bool _lock;
    private DateTime _init;
    private DateTime _result;

    private DateTime Init
    {
        get => _init;
        set
        {
            _init = value;
            _lock = true;
            dpInitDate.SelectedDate = new DateTimeOffset(value.Date);
            tpInitTime.SelectedTime = value.TimeOfDay;
            _lock = false;
        }
    }

    private DateTime Result
    {
        get => _result;
        set
        {
            _result = value;
            _lock = true;
            dpResultDate.SelectedDate = new DateTimeOffset(value.Date);
            tpResultTime.SelectedTime = value.TimeOfDay;
            _lock = false;
        }
    }

    public TimeCalcView()
    {
        InitializeComponent();
        Init = DateTime.Now;
        Result = DateTime.Now;
    }

    private void InitDate_Changed(object? sender, DatePickerSelectedValueChangedEventArgs e) => Picker_Changed();
    private void InitTime_Changed(object? sender, TimePickerSelectedValueChangedEventArgs e) => Picker_Changed();
    private void ResultDate_Changed(object? sender, DatePickerSelectedValueChangedEventArgs e) => Picker_Changed();
    private void ResultTime_Changed(object? sender, TimePickerSelectedValueChangedEventArgs e) => Picker_Changed();

    private void Picker_Changed()
    {
        if (_lock)
            return;

        _init = Compose(dpInitDate, tpInitTime);
        _result = Compose(dpResultDate, tpResultTime);

        var (hours, minutes) = DateTimeCalculator.AbsoluteDifference(_init, _result);

        _lock = true;
        tbHours.Text = hours.ToString();
        tbMinutes.Text = minutes.ToString();
        _lock = false;
    }

    private void Duration_TextChanged(object? sender, TextChangedEventArgs e)
    {
        if (_lock)
            return;

        Result = DateTimeCalculator.AddDuration(Init, tbHours.Text, tbMinutes.Text);
    }

    private static DateTime Compose(DatePicker datePicker, TimePicker timePicker)
        => DateTimeCalculator.Compose(datePicker.SelectedDate?.Date, timePicker.SelectedTime, DateTime.Today);
}
