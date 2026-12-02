using System.Collections.Concurrent;

namespace TimeCalc.Tests;

internal sealed class SilentAlarm
{
    private readonly ConcurrentQueue<CancellationToken> _calls = new();

    public Func<CancellationToken, Task> Sound { get; set; } = _ => Task.CompletedTask;

    public IReadOnlyCollection<CancellationToken> Calls => _calls;

    public Task Play(CancellationToken cancellationToken)
    {
        _calls.Enqueue(cancellationToken);
        return Sound(cancellationToken);
    }
}
