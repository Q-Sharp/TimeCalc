using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.InteropServices;

namespace TimeCalc;

internal static class AlertSound
{
    private const string Aplay = "/usr/bin/aplay";

    private static readonly string[] LinuxSounds =
    {
        "/usr/share/sounds/freedesktop/stereo/complete.oga",
        "/usr/share/sounds/freedesktop/stereo/bell.oga",
        "/usr/share/sounds/alsa/Front_Center.wav",
    };

    private static readonly string[] LinuxPlayers = { "/usr/bin/paplay", "/usr/bin/pw-play", Aplay };

    private static readonly OSPlatform CurrentPlatform =
        OperatingSystem.IsWindows() ? OSPlatform.Windows
        : OperatingSystem.IsMacOS() ? OSPlatform.OSX
        : OSPlatform.Linux;

    public static Task PlayAsync(CancellationToken cancellationToken)
    {
        var windowsDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Windows);
        var commands = SelectCommands(CurrentPlatform, windowsDirectory, File.Exists);

        return PlayFirstAsync(commands, StartPlayer, cancellationToken);
    }

    internal static async Task PlayFirstAsync(
        IEnumerable<(string Player, string File)> commands,
        Func<string, string, Process?> startPlayer,
        CancellationToken cancellationToken)
    {
        foreach (var (player, file) in commands)
        {
            if (cancellationToken.IsCancellationRequested)
                return;

            using var process = TryStart(player, file, startPlayer);

            if (process is not null && await WaitForSuccessAsync(process, cancellationToken))
                return;
        }
    }

    internal static IReadOnlyList<(string Player, string File)> SelectCommands(
        OSPlatform platform, string windowsDirectory, Func<string, bool> fileExists)
    {
        if (platform == OSPlatform.Windows)
        {
            var powerShell = $@"{windowsDirectory}\System32\WindowsPowerShell\v1.0\powershell.exe";
            return [(powerShell, $@"{windowsDirectory}\Media\chimes.wav")];
        }

        if (platform == OSPlatform.OSX)
            return [("/usr/bin/afplay", "/System/Library/Sounds/Glass.aiff")];

        return
        [
            .. from file in LinuxSounds
               where fileExists(file)
               from player in LinuxPlayers
               where CanPlay(player, file)
               select (player, file),
        ];
    }

    internal static ProcessStartInfo CreateStartInfo(OSPlatform platform, string player, string file)
    {
        string[] arguments = platform == OSPlatform.Windows
            ? ["-NoProfile", "-Command", $"(New-Object Media.SoundPlayer '{file}').PlaySync()"]
            : [file];

        return new ProcessStartInfo(player, arguments)
        {
            UseShellExecute = false,
            CreateNoWindow = true,
        };
    }

    private static bool CanPlay(string player, string file)
        => player != Aplay || file.EndsWith(".wav", StringComparison.Ordinal);

    private static Process? StartPlayer(string player, string file)
        => Process.Start(CreateStartInfo(CurrentPlatform, player, file));

    private static Process? TryStart(string player, string file, Func<string, string, Process?> startPlayer)
    {
        try
        {
            return startPlayer(player, file);
        }
        catch (Win32Exception)
        {
            return null;
        }
    }

    private static async Task<bool> WaitForSuccessAsync(Process process, CancellationToken cancellationToken)
    {
        try
        {
            await process.WaitForExitAsync(cancellationToken);
        }
        catch (OperationCanceledException)
        {
            process.Kill();
            await process.WaitForExitAsync(CancellationToken.None);
        }

        return process.ExitCode == 0;
    }
}
