using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Interactivity;
using DatePicker = Ursa.Controls.DatePicker;
using TimePicker = Ursa.Controls.TimePicker;

namespace TimeCalc.Views;

internal sealed class CheckedDatePicker : DatePicker
{
    private DateTime? _lastValidDate;

    static CheckedDatePicker()
        => SelectedDateProperty.OverrideMetadata<CheckedDatePicker>(
            new StyledPropertyMetadata<DateTime?>(coerce: (picker, date) => ((CheckedDatePicker)picker).Accept(date)));

    public CheckedDatePicker()
        => AddHandler(KeyDownEvent, ShowSelectedDateAfterEnter, RoutingStrategies.Bubble, handledEventsToo: true);

    public (DateTime Min, DateTime Max) Limits { get; set; } = DateLimits.Around(DateTime.Today);

    protected override DateTime? Parse(string? text, string? format)
        => base.Parse(text, format) is { } date && IsInLimits(date) ? date : null;

    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        _textBox?.RemoveHandler(LostFocusEvent, ShowSelectedDateAfterFocusLoss);
        base.OnApplyTemplate(e);
        _textBox?.AddHandler(LostFocusEvent, ShowSelectedDateAfterFocusLoss);
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == SelectedDateProperty)
            _lastValidDate = SelectedDate;
    }

    private DateTime? Accept(DateTime? date) => date is { } value && IsInLimits(value) ? date : _lastValidDate;

    private bool IsInLimits(DateTime date) => date.Date >= Limits.Min.Date && date.Date <= Limits.Max.Date;

    private void ShowSelectedDateAfterEnter(object? sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter)
            ShowSelectedDate();
    }

    private void ShowSelectedDateAfterFocusLoss(object? sender, RoutedEventArgs e) => ShowSelectedDate();

    private void ShowSelectedDate()
    {
        if (_textBox is not null)
            _textBox.Text = Format(SelectedDate, DisplayFormat);

        DataValidationErrors.SetError(this, null);
    }
}

internal sealed class CheckedTimePicker : TimePicker
{
    private TimeSpan? _lastValidTime;

    static CheckedTimePicker()
        => SelectedTimeProperty.OverrideMetadata<CheckedTimePicker>(
            new StyledPropertyMetadata<TimeSpan?>(coerce: (picker, time) => ((CheckedTimePicker)picker).Accept(time)));

    public CheckedTimePicker()
        => AddHandler(KeyDownEvent, ShowSelectedTimeAfterEnter, RoutingStrategies.Bubble, handledEventsToo: true);

    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        _textBox?.RemoveHandler(LostFocusEvent, ShowSelectedTimeAfterFocusLoss);
        base.OnApplyTemplate(e);
        _textBox?.AddHandler(LostFocusEvent, ShowSelectedTimeAfterFocusLoss);
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == SelectedTimeProperty)
            _lastValidTime = SelectedTime;
    }

    private TimeSpan? Accept(TimeSpan? time) => time ?? _lastValidTime;

    private void ShowSelectedTimeAfterEnter(object? sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter)
            ShowSelectedTime();
    }

    private void ShowSelectedTimeAfterFocusLoss(object? sender, RoutedEventArgs e) => ShowSelectedTime();

    private void ShowSelectedTime()
    {
        if (_textBox is not null)
            _textBox.Text = Format(SelectedTime, DisplayFormat);

        DataValidationErrors.SetError(this, null);
    }
}
