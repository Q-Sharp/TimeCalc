using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Styling;
using Avalonia.Threading;
using TimeCalc.Localization;
using TimeCalc.Settings;
using Xunit;

namespace TimeCalc.Tests;

[Collection(HeadlessCollectionDefinition.Name)]
public sealed class MainWindowTests(HeadlessFixture fixture) : IDisposable
{
    private readonly string _directory = Path.Combine(Path.GetTempPath(), "TimeCalc.Tests", Guid.NewGuid().ToString("N"));

    private string SettingsPath => Path.Combine(_directory, "settings.json");

    public void Dispose()
    {
        if (Directory.Exists(_directory))
            Directory.Delete(_directory, recursive: true);
    }

    [Fact]
    public async Task German_switch_changes_the_texts_and_is_saved()
    {
        var result = await RunInWindow(new AppSettings(UiLanguage.English, null), window =>
        {
            Act(() => window.rbGerman.IsChecked = true);
            return (window.tabCalc.Header as string, window.tabTimer.Header as string, LoadSettings().Language);
        });

        Assert.Equal(("Rechner", "Timer", (UiLanguage?)UiLanguage.German), result);
    }

    [Fact]
    public async Task Theme_button_switches_between_dark_and_light_and_saves_it()
    {
        var result = await RunInWindow(new AppSettings(UiLanguage.English, ThemeChoice.Light), window =>
        {
            Click(window.btnTheme);
            var afterFirstClick = (Application.Current!.ActualThemeVariant, LoadSettings().Theme);
            Click(window.btnTheme);
            return (afterFirstClick, (Application.Current!.ActualThemeVariant, LoadSettings().Theme));
        });

        Assert.Equal(
            ((ThemeVariant.Dark, (ThemeChoice?)ThemeChoice.Dark), (ThemeVariant.Light, (ThemeChoice?)ThemeChoice.Light)),
            result);
    }

    [Fact]
    public async Task Saved_settings_apply_when_the_window_opens()
    {
        var result = await RunInWindow(new AppSettings(UiLanguage.German, ThemeChoice.Dark), window =>
            (window.tabCalc.Header as string, window.rbGerman.IsChecked, Application.Current!.RequestedThemeVariant));

        Assert.Equal(("Rechner", (bool?)true, ThemeVariant.Dark), result);
    }

    private AppSettings LoadSettings() => new SettingsStore(SettingsPath).Load();

    private Task<T> RunInWindow<T>(AppSettings settings, Func<MainWindow, T> test)
        => fixture.Session.Dispatch(() =>
        {
            var window = new MainWindow(new SettingsStore(SettingsPath), settings);

            try
            {
                Act(window.Show);
                return test(window);
            }
            finally
            {
                window.Close();
                UiTexts.Apply(Application.Current!, UiLanguage.English);
                Application.Current!.RequestedThemeVariant = ThemeVariant.Default;
            }
        }, TestContext.Current.CancellationToken);

    private static void Click(Button button) => Act(() => button.RaiseEvent(new RoutedEventArgs(Button.ClickEvent)));

    private static void Act(Action action)
    {
        action();
        Dispatcher.UIThread.RunJobs();
    }
}
