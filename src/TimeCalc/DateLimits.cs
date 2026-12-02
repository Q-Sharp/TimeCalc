namespace TimeCalc;

internal static class DateLimits
{
    private const int YearsAround = 100;

    public static (DateTime Min, DateTime Max) Around(DateTime today)
        => (new DateTime(today.Year - YearsAround, 1, 1),
            new DateTime(today.Year + YearsAround, 12, 31, 23, 59, 0));
}
