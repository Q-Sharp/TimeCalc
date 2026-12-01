using Avalonia.Controls;

namespace TimeCalc.Views;

internal static class DatePickerExtensions
{
    public static (DateTime Min, DateTime Max) GetLimits(this DatePicker datePicker)
        => (datePicker.MinYear.Date, datePicker.MaxYear.Date.AddDays(1).AddMinutes(-1));
}
