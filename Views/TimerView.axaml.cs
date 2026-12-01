using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Threading;

namespace TimeCalc.Views;

public partial class TimerView : UserControl
{
    private readonly TimeProvider _timeProvider;
    private readonly DispatcherTimer _timer;
    private DateTime _timerEnd;
    private CancellationTokenSource? _alarm;

    public TimerView() : this(TimeProvider.System)
    {
    }

    internal TimerView(TimeProvider timeProvider)
    {
        _timeProvider = timeProvider;
        InitializeComponent();

        var now = _timeProvider.GetLocalNow().DateTime;
        dpInitDate.SelectedDate = new DateTimeOffset(now.Date);
        tpInitTime.SelectedTime = now.TimeOfDay;

        _timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(250) };
        _timer.Tick += Timer_Tick;
    }

    private void btnStart_Click(object? sender, RoutedEventArgs e)
    {
        if (_timer.IsEnabled || _alarm is not null)
            StopTimer();
        else
            StartTimer();
    }

    private void StartTimer()
    {
        var start = DateTimeCalculator.Compose(
            dpInitDate.SelectedDate?.Date, tpInitTime.SelectedTime, _timeProvider.GetLocalNow().Date);

        _timerEnd = DateTimeCalculator.AddDuration(start, tbHours.Text, tbMinutes.Text);

        _timer.Start();
    }

    private void StopTimer()
    {
        _timer.Stop();
        _alarm?.Cancel();
        _alarm = null;
        btnStart.Content = "Start";
    }

    private void Timer_Tick(object? sender, EventArgs e)
    {
        var timeLeft = _timerEnd - _timeProvider.GetLocalNow().DateTime;

        if (Countdown.IsExpired(timeLeft))
        {
            _timer.Stop();
            btnStart.Content = "Stop";
            StartAlarm();
            return;
        }

        btnStart.Content = Countdown.Format(timeLeft);
    }

    private void StartAlarm()
    {
        var cts = new CancellationTokenSource();
        _alarm = cts;

        Task.Run(async () =>
        {
            while (!cts.IsCancellationRequested)
            {
                AlertSound.Play();
                try
                {
                    await Task.Delay(TimeSpan.FromSeconds(10), cts.Token);
                }
                catch (TaskCanceledException)
                {
                    break;
                }
            }
        });
    }
}
