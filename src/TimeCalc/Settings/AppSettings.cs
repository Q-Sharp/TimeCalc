using System.Text.Json.Serialization;

namespace TimeCalc.Settings;

internal enum UiLanguage
{
    English,
    German,
}

internal enum ThemeChoice
{
    Light,
    Dark,
}

internal sealed record AppSettings(UiLanguage? Language, ThemeChoice? Theme);

[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase, UseStringEnumConverter = true)]
[JsonSerializable(typeof(AppSettings))]
internal sealed partial class SettingsJsonContext : JsonSerializerContext;
