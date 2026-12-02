using System.Globalization;

namespace TimeCalc;

internal static class Countdown
{
    public static bool IsExpired(TimeSpan timeLeft) => timeLeft <= TimeSpan.Zero;

    public static string Format(TimeSpan timeLeft)
        => timeLeft.ToString(timeLeft.TotalDays >= 1 ? @"d\.hh\:mm\:ss" : @"hh\:mm\:ss", CultureInfo.CurrentCulture);
}
