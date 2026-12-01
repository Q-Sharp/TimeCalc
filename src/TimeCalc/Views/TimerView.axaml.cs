using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Threading;

namespace TimeCalc.Views;

public partial class TimerView : UserControl
{
    private readonly TimeProvider _timeProvider;
    private readonly DispatcherTimer _timer;
    private readonly DispatcherTimer _startUpdateTimer;
    private bool _startFollowsClock = true;
    private bool _updatingStart;
    private DateTime _timerEnd;
    private CancellationTokenSource? _alarm;

    public TimerView() : this(TimeProvider.System)
    {
    }

    internal TimerView(TimeProvider timeProvider)
    {
        _timeProvider = timeProvider;
        InitializeComponent();

        _timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(250) };
        _timer.Tick += Timer_Tick;

        _startUpdateTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(250) };
        _startUpdateTimer.Tick += (_, _) => UpdateStart();

        UpdateStart();
    }

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        UpdateStart();
        _startUpdateTimer.Start();
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        _startUpdateTimer.Stop();
        base.OnDetachedFromVisualTree(e);
    }

    private void InitDate_Changed(object? sender, DatePickerSelectedValueChangedEventArgs e) => Start_Changed();
    private void InitTime_Changed(object? sender, TimePickerSelectedValueChangedEventArgs e) => Start_Changed();

    private void Start_Changed()
    {
        if (!_updatingStart)
            _startFollowsClock = false;
    }

    private void UpdateStart()
    {
        if (!_startFollowsClock || _timer.IsEnabled || _alarm is not null)
            return;

        var now = DateTimeCalculator.TruncateToMinute(_timeProvider.GetLocalNow().DateTime);

        _updatingStart = true;
        dpInitDate.SelectedDate = new DateTimeOffset(now.Date);
        tpInitTime.SelectedTime = now.TimeOfDay;
        _updatingStart = false;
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
        UpdateStart();

        var now = _timeProvider.GetLocalNow();
        var start = _startFollowsClock
            ? now.DateTime
            : DateTimeCalculator.Compose(dpInitDate.SelectedDate?.Date, tpInitTime.SelectedTime, now.Date);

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
