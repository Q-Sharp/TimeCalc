using System.Globalization;
using Ursa.Controls;

namespace TimeCalc.Views;

internal static class UrsaPickers
{
    public static void OnSelectionChanged(this DatePicker picker, Action handler)
        => picker.PropertyChanged += (_, e) =>
        {
            if (e.Property == DatePicker.SelectedDateProperty)
                handler();
        };

    public static void OnSelectionChanged(this TimePicker picker, Action handler)
        => picker.PropertyChanged += (_, e) =>
        {
            if (e.Property == TimePicker.SelectedTimeProperty)
                handler();
        };

    public static void UseSystemDateFormat(this DatePicker picker)
    {
        var format = CultureInfo.CurrentCulture.DateTimeFormat;
        picker.DisplayFormat = format.ShortDatePattern;
        picker.FirstDayOfWeek = format.FirstDayOfWeek;
    }
}
