namespace TimeCalc.Tests;

internal sealed class TestClock(DateTime now) : TimeProvider
{
    private readonly Lock _lock = new();
    private readonly List<OneShotTimer> _timers = [];
    private DateTime _now = now;

    public DateTime Now
    {
        get
        {
            lock (_lock)
                return _now;
        }
        set
        {
            OneShotTimer[] dueTimers;

            lock (_lock)
            {
                _now = value;
                dueTimers = [.. _timers.Where(timer => timer.DueTime <= value)];
                _timers.RemoveAll(timer => timer.DueTime <= value);
            }

            foreach (var timer in dueTimers)
                timer.Fire();
        }
    }

    public bool HasPendingTimer
    {
        get
        {
            lock (_lock)
                return _timers.Count > 0;
        }
    }

    public TimeZoneInfo TimeZone { get; set; } = TimeZoneInfo.Utc;

    public override DateTimeOffset GetUtcNow() => new(Now, TimeSpan.Zero);

    public override TimeZoneInfo LocalTimeZone => TimeZone;

    public override ITimer CreateTimer(TimerCallback callback, object? state, TimeSpan dueTime, TimeSpan period)
    {
        ArgumentOutOfRangeException.ThrowIfNotEqual(period, Timeout.InfiniteTimeSpan);

        lock (_lock)
        {
            var timer = new OneShotTimer(this, () => callback(state), _now + dueTime);
            _timers.Add(timer);
            return timer;
        }
    }

    private void Remove(OneShotTimer timer)
    {
        lock (_lock)
            _timers.Remove(timer);
    }

    private sealed class OneShotTimer(TestClock clock, Action callback, DateTime dueTime) : ITimer
    {
        public DateTime DueTime => dueTime;

        public void Fire() => callback();

        public bool Change(TimeSpan dueTime, TimeSpan period) => throw new NotSupportedException();

        public void Dispose() => clock.Remove(this);

        public ValueTask DisposeAsync()
        {
            Dispose();
            return ValueTask.CompletedTask;
        }
    }
}
