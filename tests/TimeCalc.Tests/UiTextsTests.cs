using System.Globalization;
using TimeCalc.Localization;
using Xunit;

namespace TimeCalc.Tests;

public class UiTextsTests
{
    [Theory]
    [InlineData("de-DE", "German")]
    [InlineData("de-AT", "German")]
    [InlineData("en-US", "English")]
    [InlineData("fr-FR", "English")]
    public void Default_language_is_German_only_for_a_German_culture(string culture, string expected)
        => Assert.Equal(expected, UiTexts.DefaultFor(CultureInfo.GetCultureInfo(culture)).ToString());
}
