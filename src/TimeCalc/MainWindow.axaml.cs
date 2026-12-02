using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Styling;
using TimeCalc.Localization;
using TimeCalc.Settings;

namespace TimeCalc;

public partial class MainWindow : Window
{
    private const string Sun = "M12 7a5 5 0 1 0 0 10 5 5 0 0 0 0-10zM11 1h2v3h-2zM11 20h2v3h-2zM1 11h3v2H1zM20 11h3v2h-3zM4.2 5.6l1.4-1.4 2.1 2.1-1.4 1.4zM16.3 17.7l1.4-1.4 2.1 2.1-1.4 1.4zM4.2 18.4l2.1-2.1 1.4 1.4-2.1 2.1zM16.3 6.3l2.1-2.1 1.4 1.4-2.1 2.1z";
    private const string Moon = "M12.3 2a9.9 9.9 0 1 0 9.7 12.1A8 8 0 0 1 12.3 2z";

    private readonly SettingsStore _store;
    private AppSettings _settings;
    private UiLanguage _language;

    public MainWindow() : this(new SettingsStore(SettingsStore.DefaultPath))
    {
    }

    private MainWindow(SettingsStore store) : this(store, store.Load())
    {
    }

    internal MainWindow(SettingsStore store, AppSettings settings)
    {
        _store = store;
        _settings = settings;
        InitializeComponent();

        _language = settings.Language ?? UiTexts.DefaultFor(CultureInfo.CurrentUICulture);
        UiTexts.Apply(App, _language);
        (_language == UiLanguage.German ? rbGerman : rbEnglish).IsChecked = true;

        if (settings.Theme is { } theme)
            App.RequestedThemeVariant = ToVariant(theme);

        ShowThemeIcon();
        ActualThemeVariantChanged += (_, _) => ShowThemeIcon();
    }

    private static Application App => Application.Current!;

    private static ThemeVariant ToVariant(ThemeChoice theme)
        => theme == ThemeChoice.Dark ? ThemeVariant.Dark : ThemeVariant.Light;

    private void Language_Changed(object? sender, RoutedEventArgs e)
    {
        if (sender is not RadioButton { IsChecked: true } button)
            return;

        var language = button == rbGerman ? UiLanguage.German : UiLanguage.English;

        if (language == _language)
            return;

        _language = language;
        UiTexts.Apply(App, language);
        Save(_settings with { Language = language });
    }

    private void Theme_Click(object? sender, RoutedEventArgs e)
    {
        var theme = App.ActualThemeVariant == ThemeVariant.Dark ? ThemeChoice.Light : ThemeChoice.Dark;
        App.RequestedThemeVariant = ToVariant(theme);
        Save(_settings with { Theme = theme });
    }

    private void ShowThemeIcon()
        => iconTheme.Data = StreamGeometry.Parse(ActualThemeVariant == ThemeVariant.Dark ? Sun : Moon);

    private void Save(AppSettings settings)
    {
        _settings = settings;
        _store.Save(settings);
    }
}
