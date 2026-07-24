using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Threading;

namespace TimeCalc.Views;

public partial class TimerView : UserControl
{
    private readonly DispatcherTimer _timer;
    private DateTime _timerEnd;
    private CancellationTokenSource? _alarm;

    public TimerView()
    {
        InitializeComponent();

        var now = DateTime.Now;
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
        _timerEnd = (dpInitDate.SelectedDate?.Date ?? DateTime.Today)
                  + (tpInitTime.SelectedTime ?? TimeSpan.Zero);

        if (int.TryParse(tbHours.Text, out var parsedHours))
            _timerEnd = _timerEnd.AddHours(parsedHours);

        if (int.TryParse(tbMinutes.Text, out var parsedMins))
            _timerEnd = _timerEnd.AddMinutes(parsedMins);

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
        var timeLeft = _timerEnd - DateTime.Now;

        if (timeLeft <= TimeSpan.Zero)
        {
            _timer.Stop();
            btnStart.Content = "Stop";
            StartAlarm();
            return;
        }

        btnStart.Content = timeLeft.ToString(timeLeft.TotalDays >= 1 ? @"d\.hh\:mm\:ss" : @"hh\:mm\:ss");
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
