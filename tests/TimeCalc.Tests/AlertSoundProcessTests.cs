using Xunit;

namespace TimeCalc.Tests;

public class AlertSoundProcessTests
{
    [Fact]
    public async Task Cancellation_kills_the_player_and_does_not_start_the_next_player()
    {
        using var processes = new WaitingProcesses();
        using var cancellation = new CancellationTokenSource();

        var playing = AlertSound.PlayFirstAsync(
            [WaitingProcesses.Wait(120), WaitingProcesses.Wait(120)], processes.Start, cancellation.Token);
        await cancellation.CancelAsync();
        var timeLimit = Task.Delay(TimeSpan.FromSeconds(10), TestContext.Current.CancellationToken);
        var hasEnded = await Task.WhenAny(playing, timeLimit) == playing;

        Assert.Equal((true, 1, 0), (hasEnded, processes.StartedCount, processes.RunningCount));
        await playing;
    }

    [Fact]
    public async Task No_player_starts_after_a_cancellation()
    {
        using var processes = new WaitingProcesses();

        await AlertSound.PlayFirstAsync(
            [WaitingProcesses.Wait(1)], processes.Start, new CancellationToken(canceled: true));

        Assert.Equal(0, processes.StartedCount);
    }

    [Fact]
    public async Task Unexpected_error_is_not_hidden()
        => await Assert.ThrowsAsync<InvalidOperationException>(() => AlertSound.PlayFirstAsync(
            [("player", "file")],
            (_, _) => throw new InvalidOperationException(),
            TestContext.Current.CancellationToken));

    [Fact]
    public async Task Next_player_starts_after_a_missing_player_but_not_after_a_successful_player()
    {
        using var processes = new WaitingProcesses();

        await AlertSound.PlayFirstAsync(
            [("/usr/bin/timecalc-missing-player", ""), WaitingProcesses.Wait(1), WaitingProcesses.Wait(1)],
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
