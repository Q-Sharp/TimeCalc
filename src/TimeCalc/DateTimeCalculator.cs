namespace TimeCalc;

internal static class DateTimeCalculator
{
    public static DateTime Compose(DateTime? date, TimeSpan? time, DateTime today)
        => (date ?? today) + (time ?? TimeSpan.Zero);

    public static DateTime ToUtc(DateTime localTime, TimeZoneInfo timeZone)
        => new DateTimeOffset(localTime, timeZone.GetUtcOffset(localTime)).UtcDateTime;

    public static DateTime? AddDuration(
        DateTime start, string? hours, string? minutes, DateTime min, DateTime max)
    {
        var totalMinutes = 0L;

        if (int.TryParse(hours, out var parsedHours))
            totalMinutes += parsedHours * 60L;

        if (int.TryParse(minutes, out var parsedMinutes))
            totalMinutes += parsedMinutes;

        if (totalMinutes < WholeMinutes(min - start) || totalMinutes > WholeMinutes(max - start))
            return null;

        return start + TimeSpan.FromMinutes(totalMinutes);
    }

    public static DateTime TruncateToMinute(DateTime value)
        => value.AddTicks(-(value.Ticks % TimeSpan.TicksPerMinute));

    public static (int Hours, int Minutes) AbsoluteDifference(DateTime start, DateTime end)
    {
        var diff = end - start;
        return ((int)Math.Abs(diff.TotalHours), Math.Abs(diff.Minutes));
    }

    private static long WholeMinutes(TimeSpan value) => value.Ticks / TimeSpan.TicksPerMinute;
}
