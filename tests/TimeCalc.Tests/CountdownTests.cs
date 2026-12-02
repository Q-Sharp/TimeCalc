using System.Globalization;
using Xunit;

namespace TimeCalc.Tests;

public class CountdownTests
{
    public CountdownTests()
        => CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("de-DE");

    [Theory]
    [InlineData(-1, true)]
    [InlineData(0, true)]
    [InlineData(1, false)]
    public void IsExpired_is_true_when_no_time_is_left(long ticks, bool expected)
        => Assert.Equal(expected, Countdown.IsExpired(TimeSpan.FromTicks(ticks)));

    [Theory]
    [InlineData(1, "00:00:00")]
    [InlineData(863_999_999_999, "23:59:59")]
    [InlineData(864_000_000_000, "1.00:00:00")]
    public void Format_shows_days_only_from_one_day(long ticks, string expected)
        => Assert.Equal(expected, Countdown.Format(TimeSpan.FromTicks(ticks)));
}
