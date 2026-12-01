using Avalonia;
using Avalonia.Headless;

namespace TimeCalc.Tests;

public static class HeadlessApp
{
    public static AppBuilder BuildAvaloniaApp()
        => AppBuilder.Configure<App>()
            .UseHeadless(new AvaloniaHeadlessPlatformOptions());
}
