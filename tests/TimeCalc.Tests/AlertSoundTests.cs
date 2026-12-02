using System.Runtime.InteropServices;
using Xunit;

namespace TimeCalc.Tests;

public class AlertSoundTests
{
    private const string Paplay = "/usr/bin/paplay";
    private const string PwPlay = "/usr/bin/pw-play";
    private const string Aplay = "/usr/bin/aplay";
    private const string Complete = "/usr/share/sounds/freedesktop/stereo/complete.oga";
    private const string Bell = "/usr/share/sounds/freedesktop/stereo/bell.oga";
    private const string Wav = "/usr/share/sounds/alsa/Front_Center.wav";
    private const string WindowsDirectory = @"D:\Windows";

    [Fact]
    public void MacOS_uses_the_full_path_of_afplay()
        => Assert.Equal(
            [("/usr/bin/afplay", "/System/Library/Sounds/Glass.aiff")],
            SelectCommands(OSPlatform.OSX));

    [Fact]
    public void Windows_uses_the_full_paths_of_powershell_and_the_sound()
        => Assert.Equal(
            [(@"D:\Windows\System32\WindowsPowerShell\v1.0\powershell.exe", @"D:\Windows\Media\chimes.wav")],
            SelectCommands(OSPlatform.Windows));

    [Fact]
    public void Linux_uses_aplay_last_and_only_for_the_wav_file()
        => Assert.Equal(
            [
                (Paplay, Complete), (PwPlay, Complete),
                (Paplay, Bell), (PwPlay, Bell),
                (Paplay, Wav), (PwPlay, Wav), (Aplay, Wav),
            ],
            SelectCommands(OSPlatform.Linux, Complete, Bell, Wav));

    [Fact]
    public void Linux_ignores_a_missing_file()
        => Assert.Equal(
            [(Paplay, Bell), (PwPlay, Bell), (Paplay, Wav), (PwPlay, Wav), (Aplay, Wav)],
            SelectCommands(OSPlatform.Linux, Bell, Wav));

    [Fact]
    public void Linux_without_the_wav_file_does_not_use_aplay()
        => Assert.Equal(
            [(Paplay, Complete), (PwPlay, Complete), (Paplay, Bell), (PwPlay, Bell)],
            SelectCommands(OSPlatform.Linux, Complete, Bell));

    [Fact]
    public void Linux_uses_all_players_for_the_wav_file()
        => Assert.Equal(
            [(Paplay, Wav), (PwPlay, Wav), (Aplay, Wav)],
            SelectCommands(OSPlatform.Linux, Wav));

    [Fact]
    public void Linux_without_sound_files_uses_no_player()
        => Assert.Empty(SelectCommands(OSPlatform.Linux));

    [Fact]
    public void Windows_arguments_are_separate()
    {
        var startInfo = AlertSound.CreateStartInfo(
            OSPlatform.Windows, "powershell.exe", @"D:\Windows\Media\chimes.wav");

        Assert.Equal(
            ["-NoProfile", "-Command", @"(New-Object Media.SoundPlayer 'D:\Windows\Media\chimes.wav').PlaySync()"],
            startInfo.ArgumentList);
    }

    [Theory]
    [InlineData("LINUX")]
    [InlineData("OSX")]
    public void File_with_a_space_is_one_argument(string platform)
    {
        var startInfo = AlertSound.CreateStartInfo(OSPlatform.Create(platform), "player", "/my sounds/bell.wav");

        Assert.Equal(["/my sounds/bell.wav"], startInfo.ArgumentList);
    }

    private static IReadOnlyList<(string Player, string File)> SelectCommands(
        OSPlatform platform, params string[] existingFiles)
        => AlertSound.SelectCommands(platform, WindowsDirectory, existingFiles.Contains);
}
