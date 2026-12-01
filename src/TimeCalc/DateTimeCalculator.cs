using System.Globalization;
using System.Numerics;

namespace TimeCalc;

internal static class DateTimeCalculator
{
    public static DateTime Compose(DateTime? date, TimeSpan? time, DateTime today)
        => (date ?? today) + (time ?? TimeSpan.Zero);

    public static DateTime ToUtc(DateTime localTime, TimeZoneInfo timeZone)
        => new DateTimeOffset(localTime, GetUtcOffset(localTime, timeZone)).UtcDateTime;

    public static DateTime? AddDuration(
        DateTime start, string? hours, string? minutes, DateTime min, DateTime max)
    {
        if (!TryParseWholeNumber(hours, out var parsedHours) || !TryParseWholeNumber(minutes, out var parsedMinutes))
            return null;

        var totalMinutes = parsedHours * 60 + parsedMinutes;

        if (totalMinutes < WholeMinutes(min - start) || totalMinutes > WholeMinutes(max - start))
            return null;

        return start + TimeSpan.FromMinutes((long)totalMinutes);
    }

    public static DateTime TruncateToMinute(DateTime value)
        => value.AddTicks(-(value.Ticks % TimeSpan.TicksPerMinute));

    public static (int Hours, int Minutes) AbsoluteDifference(DateTime start, DateTime end)
    {
        var difference = (end - start).Duration();
        return ((int)difference.TotalHours, difference.Minutes);
    }

    private static TimeSpan GetUtcOffset(DateTime localTime, TimeZoneInfo timeZone)
    {
        if (timeZone.IsAmbiguousTime(localTime))
            return timeZone.GetAmbiguousTimeOffsets(localTime).Min();

        if (timeZone.IsInvalidTime(localTime))
            return timeZone.GetUtcOffset(localTime.AddDays(-1));

        return timeZone.GetUtcOffset(localTime);
    }

    private static bool TryParseWholeNumber(string? text, out BigInteger number)
    {
        number = BigInteger.Zero;

        return string.IsNullOrWhiteSpace(text)
            || BigInteger.TryParse(text, NumberStyles.Integer, CultureInfo.CurrentCulture, out number);
    }

    private static long WholeMinutes(TimeSpan value) => value.Ticks / TimeSpan.TicksPerMinute;
}
