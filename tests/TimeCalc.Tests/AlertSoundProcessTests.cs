using Xunit;

namespace TimeCalc.Tests;

public class AlertSoundProcessTests
{
    [Fact]
    public async Task Next_player_starts_after_a_missing_player_but_not_after_a_successful_player()
    {
        using var processes = new WaitingProcesses();

        await AlertSound.PlayFirstAsync(
            [("timecalc-missing-player", ""), WaitingProcesses.Wait(1), WaitingProcesses.Wait(1)],
            processes.Start,
            TestContext.Current.CancellationToken);

        Assert.Equal(1, processes.StartedCount);
    }

    [Fact]
    public async Task Next_player_starts_after_a_failed_player()
    {
        using var processes = new WaitingProcesses();

        var playing = AlertSound.PlayFirstAsync(
            [WaitingProcesses.Wait(120), WaitingProcesses.Wait(1)],
            processes.Start,
            TestContext.Current.CancellationToken);
        processes.Kill();
        await playing;

        Assert.Equal(2, processes.StartedCount);
    }
}
