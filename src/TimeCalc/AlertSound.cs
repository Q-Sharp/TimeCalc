using System.Diagnostics;
using System.Runtime.InteropServices;

namespace TimeCalc;

internal static class AlertSound
{
    private static readonly string[] LinuxSounds =
    {
        "/usr/share/sounds/freedesktop/stereo/complete.oga",
        "/usr/share/sounds/freedesktop/stereo/bell.oga",
        "/usr/share/sounds/alsa/Front_Center.wav",
    };

    private static readonly string[] LinuxPlayers = { "paplay", "pw-play", "aplay" };

    private static readonly OSPlatform CurrentPlatform =
        OperatingSystem.IsWindows() ? OSPlatform.Windows
        : OperatingSystem.IsMacOS() ? OSPlatform.OSX
        : OSPlatform.Linux;

    public static void Play()
    {
        try
        {
            var windowsDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Windows);

            foreach (var (player, file) in SelectCommands(CurrentPlatform, windowsDirectory, File.Exists))
                if (TryRun(CreateStartInfo(CurrentPlatform, player, file)))
                    return;
        }
        catch
        {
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
            return [("afplay", "/System/Library/Sounds/Glass.aiff")];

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
        => player != "aplay" || file.EndsWith(".wav", StringComparison.Ordinal);

    private static bool TryRun(ProcessStartInfo startInfo)
    {
        try
        {
            using var process = Process.Start(startInfo);

            if (process is null)
                return false;

            process.WaitForExit();
            return process.ExitCode == 0;
        }
        catch
        {
            return false;
        }
    }
}
