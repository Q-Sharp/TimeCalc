namespace TimeCalc;

internal static class DateTimeCalculator
{
    public static DateTime Compose(DateTime? date, TimeSpan? time, DateTime today)
        => (date ?? today) + (time ?? TimeSpan.Zero);

    public static DateTime AddDuration(DateTime start, string? hours, string? minutes)
    {
        var result = start;

        if (int.TryParse(hours, out var parsedHours))
            result = result.AddHours(parsedHours);

        if (int.TryParse(minutes, out var parsedMinutes))
            result = result.AddMinutes(parsedMinutes);

        return result;
    }

    public static DateTime TruncateToMinute(DateTime value)
        => value.AddTicks(-(value.Ticks % TimeSpan.TicksPerMinute));

    public static (int Hours, int Minutes) AbsoluteDifference(DateTime start, DateTime end)
    {
        var diff = end - start;
        return ((int)Math.Abs(diff.TotalHours), Math.Abs(diff.Minutes));
    }
}
