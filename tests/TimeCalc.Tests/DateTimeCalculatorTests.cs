using System.Globalization;
using Xunit;

namespace TimeCalc.Tests;

public class DateTimeCalculatorTests
{
    private static readonly DateTime Start = new(2026, 12, 1, 10, 0, 45);
    private static readonly DateTime Today = new(2026, 12, 5);
    private static readonly DateTime Min = new(2000, 1, 1, 0, 0, 0);
    private static readonly DateTime Max = new(2099, 12, 31, 23, 59, 0);
    private static readonly TimeZoneInfo Berlin = TimeZoneInfo.FindSystemTimeZoneById("Europe/Berlin");

    public DateTimeCalculatorTests()
        => CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("de-DE");

    [Fact]
    public void Compose_adds_the_time_with_seconds_to_the_date()
        => Assert.Equal(
            new DateTime(2026, 12, 1, 10, 0, 45),
            DateTimeCalculator.Compose(new DateTime(2026, 12, 1), new TimeSpan(10, 0, 45), Today));

    [Fact]
    public void Compose_uses_today_without_a_date()
        => Assert.Equal(
            new DateTime(2026, 12, 5, 10, 0, 45),
            DateTimeCalculator.Compose(null, new TimeSpan(10, 0, 45), Today));

    [Fact]
    public void Compose_uses_midnight_without_a_time()
        => Assert.Equal(
            new DateTime(2026, 12, 1, 0, 0, 0),
            DateTimeCalculator.Compose(new DateTime(2026, 12, 1), null, Today));

    public static TheoryData<DateTime, DateTime> BerlinTimesInUtc => new()
    {
        { new DateTime(2027, 1, 1, 12, 0, 0), new DateTime(2027, 1, 1, 11, 0, 0) },
        { new DateTime(2027, 7, 1, 12, 0, 0), new DateTime(2027, 7, 1, 10, 0, 0) },
    };

    [Theory]
    [MemberData(nameof(BerlinTimesInUtc))]
    public void ToUtc_uses_the_offset_of_the_time_zone(DateTime localTime, DateTime expected)
        => Assert.Equal(expected, DateTimeCalculator.ToUtc(localTime, Berlin));

    public static TheoryData<string, DateTime, DateTime> SkippedTimesInUtc => new()
    {
        { "Europe/Berlin", new DateTime(2027, 3, 28, 2, 30, 0), new DateTime(2027, 3, 28, 1, 30, 0) },
        { "Europe/Dublin", new DateTime(2027, 3, 28, 1, 30, 0), new DateTime(2027, 3, 28, 1, 30, 0) },
        { "Australia/Lord_Howe", new DateTime(2027, 10, 3, 2, 15, 0), new DateTime(2027, 10, 2, 15, 45, 0) },
    };

    [Theory]
    [MemberData(nameof(SkippedTimesInUtc))]
    public void ToUtc_uses_the_offset_from_before_the_clock_change_for_a_skipped_time(
        string timeZone, DateTime localTime, DateTime expected)
        => Assert.Equal(
            expected,
            DateTimeCalculator.ToUtc(localTime, TimeZoneInfo.FindSystemTimeZoneById(timeZone)));

    public static TheoryData<string, DateTime, DateTime> RepeatedTimesInUtc => new()
    {
        { "Europe/Berlin", new DateTime(2027, 10, 31, 2, 30, 0), new DateTime(2027, 10, 31, 1, 30, 0) },
        { "Europe/Dublin", new DateTime(2027, 10, 31, 1, 30, 0), new DateTime(2027, 10, 31, 1, 30, 0) },
        { "Australia/Lord_Howe", new DateTime(2027, 4, 4, 1, 45, 0), new DateTime(2027, 4, 3, 15, 15, 0) },
    };

    [Theory]
    [MemberData(nameof(RepeatedTimesInUtc))]
    public void ToUtc_uses_the_second_time_for_a_repeated_time(
        string timeZone, DateTime localTime, DateTime expected)
        => Assert.Equal(
            expected,
            DateTimeCalculator.ToUtc(localTime, TimeZoneInfo.FindSystemTimeZoneById(timeZone)));

    [Fact]
    public void ToUtc_returns_the_kind_utc()
        => Assert.Equal(DateTimeKind.Utc, DateTimeCalculator.ToUtc(Start, Berlin).Kind);

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void AddDuration_counts_empty_hours_as_zero(string? hours)
        => Assert.Equal(
            new DateTime(2026, 12, 1, 10, 5, 45),
            AddDuration(Start, hours, "5"));

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void AddDuration_counts_empty_minutes_as_zero(string? minutes)
        => Assert.Equal(
            new DateTime(2026, 12, 1, 15, 0, 45),
            AddDuration(Start, "5", minutes));

    [Theory]
    [InlineData("abc", "5")]
    [InlineData("5x", "5")]
    [InlineData("1.5", "5")]
    [InlineData("1,5", "5")]
    [InlineData("1 000", "5")]
    [InlineData("-", "5")]
    [InlineData("5", "abc")]
    [InlineData("5", "5x")]
    [InlineData("5", "1.5")]
    [InlineData("5", "1,5")]
    [InlineData("5", "1 000")]
    [InlineData("5", "-")]
    public void AddDuration_returns_null_for_text_that_is_not_a_whole_number(string hours, string minutes)
        => Assert.Null(AddDuration(Start, hours, minutes));

    [Theory]
    [InlineData(" 5 ", 15)]
    [InlineData("+5", 15)]
    [InlineData("-5", 5)]
    public void AddDuration_accepts_hours_with_spaces_and_signs(string hours, int expectedHour)
        => Assert.Equal(
            new DateTime(2026, 12, 1, expectedHour, 0, 45),
            AddDuration(Start, hours, null));

    [Theory]
    [InlineData(" 5 ", 10, 5)]
    [InlineData("+5", 10, 5)]
    [InlineData("-5", 9, 55)]
    [InlineData("90", 11, 30)]
    public void AddDuration_accepts_minutes_with_spaces_signs_and_more_than_59(
        string minutes, int expectedHour, int expectedMinute)
        => Assert.Equal(
            new DateTime(2026, 12, 1, expectedHour, expectedMinute, 45),
            AddDuration(Start, null, minutes));

    public static TheoryData<DateTime, string, DateTime?> ResultsNearTheLimits => new()
    {
        { new DateTime(2000, 1, 1, 1, 30, 0), "-90", new DateTime(2000, 1, 1, 0, 0, 0) },
        { new DateTime(2000, 1, 1, 1, 30, 0), "-91", null },
        { new DateTime(2000, 1, 1, 1, 30, 45), "-90", new DateTime(2000, 1, 1, 0, 0, 45) },
        { new DateTime(2000, 1, 1, 1, 30, 45), "-91", null },
        { new DateTime(2099, 12, 31, 22, 29, 0), "90", new DateTime(2099, 12, 31, 23, 59, 0) },
        { new DateTime(2099, 12, 31, 22, 29, 0), "91", null },
        { new DateTime(2099, 12, 31, 22, 29, 45), "89", new DateTime(2099, 12, 31, 23, 58, 45) },
        { new DateTime(2099, 12, 31, 22, 29, 45), "90", null },
    };

    [Theory]
    [MemberData(nameof(ResultsNearTheLimits))]
    public void AddDuration_returns_null_only_for_a_result_outside_the_limits(
        DateTime start, string minutes, DateTime? expected)
        => Assert.Equal(expected, AddDuration(start, null, minutes));

    [Theory]
    [InlineData("2147483647", null)]
    [InlineData("-2147483648", null)]
    [InlineData(null, "2147483647")]
    [InlineData(null, "-2147483648")]
    [InlineData("2147483647", "2147483647")]
    [InlineData("-2147483648", "-2147483648")]
    [InlineData("512409558", null)]
    [InlineData("-512409558", null)]
    [InlineData("100000000", null)]
    [InlineData("2147483648", null)]
    [InlineData("-2147483649", null)]
    [InlineData(null, "2147483648")]
    [InlineData(null, "-2147483649")]
    [InlineData("9999999999", null)]
    [InlineData("-9999999999", null)]
    [InlineData(null, "9999999999")]
    [InlineData(null, "-9999999999")]
    public void AddDuration_returns_null_for_very_large_values(string? hours, string? minutes)
        => Assert.Null(AddDuration(Start, hours, minutes));

    [Theory]
    [InlineData("")]
    [InlineData("-")]
    public void AddDuration_returns_null_for_numbers_with_1000_digits(string sign)
    {
        var number = sign + new string('9', 1000);

        Assert.Null(AddDuration(Start, number, null));
        Assert.Null(AddDuration(Start, null, number));
    }

    [Fact]
    public void AddDuration_checks_only_the_sum_of_hours_and_minutes()
        => Assert.Equal(
            new DateTime(2099, 12, 31, 23, 30, 0),
            AddDuration(new DateTime(2099, 12, 31, 23, 0, 0), "1", "-30"));

    [Fact]
    public void AddDuration_checks_only_the_sum_of_very_long_numbers()
        => Assert.Equal(
            Start,
            AddDuration(Start, "9999999999999999999999", "-599999999999999999999940"));

    [Fact]
    public void AddDuration_uses_the_negative_sign_of_the_current_culture()
    {
        var culture = (CultureInfo)CultureInfo.GetCultureInfo("de-DE").Clone();
        culture.NumberFormat.NegativeSign = "~";
        CultureInfo.CurrentCulture = culture;

        Assert.Equal(
            new DateTime(2026, 12, 1, 5, 0, 45),
            AddDuration(Start, "~5", null));
        Assert.Equal(
            new DateTime(2026, 12, 1, 9, 55, 45),
            AddDuration(Start, null, "~5"));
        Assert.Null(AddDuration(Start, "-5", null));
    }

    [Fact]
    public void TruncateToMinute_removes_seconds_and_ticks()
        => Assert.Equal(
            new DateTime(2026, 12, 1, 10, 59, 0),
            DateTimeCalculator.TruncateToMinute(new DateTime(2026, 12, 1, 10, 59, 59, 999).AddTicks(9999)));

    [Fact]
    public void TruncateToMinute_keeps_a_full_minute()
        => Assert.Equal(
            new DateTime(2026, 12, 1, 10, 59, 0),
            DateTimeCalculator.TruncateToMinute(new DateTime(2026, 12, 1, 10, 59, 0)));

    [Theory]
    [InlineData(DateTimeKind.Unspecified)]
    [InlineData(DateTimeKind.Utc)]
    [InlineData(DateTimeKind.Local)]
    public void TruncateToMinute_keeps_the_kind(DateTimeKind kind)
        => Assert.Equal(
            kind,
            DateTimeCalculator.TruncateToMinute(new DateTime(2026, 12, 1, 10, 59, 30, kind)).Kind);

    public static TheoryData<DateTime, int, int> Differences => new()
    {
        { new DateTime(2026, 12, 1, 10, 0, 45), 0, 0 },
        { new DateTime(2026, 12, 1, 12, 30, 45), 2, 30 },
        { new DateTime(2026, 12, 1, 8, 0, 45), 2, 0 },
        { new DateTime(2026, 12, 2, 12, 15, 45), 26, 15 },
        { new DateTime(2026, 12, 1, 8, 29, 46), 1, 30 },
    };

    [Theory]
    [MemberData(nameof(Differences))]
    public void AbsoluteDifference_has_no_sign_and_ignores_seconds(
        DateTime end, int expectedHours, int expectedMinutes)
        => Assert.Equal(
            (expectedHours, expectedMinutes),
            DateTimeCalculator.AbsoluteDifference(Start, end));

    private static DateTime? AddDuration(DateTime start, string? hours, string? minutes)
        => DateTimeCalculator.AddDuration(start, hours, minutes, Min, Max);
}
