using TimeCalc.Settings;
using Xunit;

namespace TimeCalc.Tests;

public sealed class SettingsStoreTests : IDisposable
{
    private const string ConfigurationVariable = "XDG_CONFIG_HOME";
    private static readonly AppSettings Defaults = new(null, null);

    private readonly string _directory = Path.Combine(Path.GetTempPath(), "TimeCalc.Tests", Guid.NewGuid().ToString("N"));

    private string SettingsPath => Path.Combine(_directory, "settings.json");

    public void Dispose()
    {
        if (Directory.Exists(_directory))
            Directory.Delete(_directory, recursive: true);
    }

    [Fact]
    public void Missing_file_gives_the_defaults()
        => Assert.Equal(Defaults, new SettingsStore(SettingsPath).Load());

    [Fact]
    public void Saved_settings_load_again()
    {
        var store = new SettingsStore(SettingsPath);

        store.Save(new AppSettings(UiLanguage.German, ThemeChoice.Dark));

        Assert.Equal(new AppSettings(UiLanguage.German, ThemeChoice.Dark), store.Load());
    }

    [Fact]
    public void Save_creates_the_directory()
    {
        new SettingsStore(SettingsPath).Save(new AppSettings(UiLanguage.English, null));

        Assert.True(File.Exists(SettingsPath));
    }

    [Theory]
    [InlineData("not json")]
    [InlineData("{\"language\":\"Klingon\"}")]
    public void Invalid_file_gives_the_defaults(string content)
    {
        Directory.CreateDirectory(_directory);
        File.WriteAllText(SettingsPath, content);

        Assert.Equal(Defaults, new SettingsStore(SettingsPath).Load());
    }

    [Fact]
    public void Default_path_is_absolute_when_the_configuration_directory_does_not_exist()
    {
        var previous = Environment.GetEnvironmentVariable(ConfigurationVariable);

        try
        {
            Environment.SetEnvironmentVariable(ConfigurationVariable, Path.Combine(_directory, "missing"));
            Assert.True(Path.IsPathRooted(SettingsStore.DefaultPath), SettingsStore.DefaultPath);
        }
        finally
        {
            Environment.SetEnvironmentVariable(ConfigurationVariable, previous);
        }
    }

    [Fact]
    public void Save_to_a_path_that_is_a_directory_does_not_throw()
    {
        Directory.CreateDirectory(SettingsPath);

        var exception = Record.Exception(() => new SettingsStore(SettingsPath).Save(new AppSettings(UiLanguage.German, null)));

        Assert.Null(exception);
    }
}
