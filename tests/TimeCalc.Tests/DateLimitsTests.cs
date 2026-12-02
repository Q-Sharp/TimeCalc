using Xunit;

namespace TimeCalc.Tests;

public class DateLimitsTests
{
    [Fact]
    public void Limits_are_one_hundred_years_around_the_current_year()
        => Assert.Equal(
            (new DateTime(1926, 1, 1), new DateTime(2126, 12, 31, 23, 59, 0)),
            DateLimits.Around(new DateTime(2026, 7, 15)));
}
