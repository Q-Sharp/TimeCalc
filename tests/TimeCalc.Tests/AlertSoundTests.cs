using System.Runtime.InteropServices;
using Xunit;

namespace TimeCalc.Tests;

public class AlertSoundTests
{
    private const string Wav = "/usr/share/sounds/alsa/Front_Center.wav";
    private const string WindowsDirectory = @"D:\Windows";

    [Fact]
    public void MacOS_uses_afplay()
        => Assert.Equal(
            [("afplay", "/System/Library/Sounds/Glass.aiff")],
            SelectCommands(OSPlatform.OSX));

    [Fact]
    public void Linux_uses_all_players_for_the_wav_file()
        => Assert.Equal(
            [("paplay", Wav), ("pw-play", Wav), ("aplay", Wav)],
            SelectCommands(OSPlatform.Linux, Wav));

    [Fact]
    public void Linux_without_sound_files_uses_no_player()
        => Assert.Empty(SelectCommands(OSPlatform.Linux));

    private static IReadOnlyList<(string Player, string File)> SelectCommands(
        OSPlatform platform, params string[] existingFiles)
        => AlertSound.SelectCommands(platform, WindowsDirectory, existingFiles.Contains);
}
