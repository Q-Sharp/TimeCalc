using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Semi.Avalonia;
using TimeCalc.Settings;
using Ursa.Themes.Semi;

namespace TimeCalc.Localization;

internal static class UiTexts
{
    private const string GermanLanguageName = "de";

    public static UiLanguage DefaultFor(CultureInfo culture)
        => culture.TwoLetterISOLanguageName == GermanLanguageName ? UiLanguage.German : UiLanguage.English;

    public static void Apply(Application app, UiLanguage language)
    {
        ResourceDictionary texts = language == UiLanguage.German ? new GermanTexts() : new EnglishTexts();

        foreach (var (key, value) in texts)
            app.Resources[key] = value;

        var culture = CultureInfo.GetCultureInfo(language == UiLanguage.German ? "de-DE" : "en-US");
        SemiTheme.OverrideLocaleResources(app, culture);
        UrsaSemiTheme.OverrideLocaleResources(app, culture);
    }
}
