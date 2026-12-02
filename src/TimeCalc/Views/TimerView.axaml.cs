using System.Diagnostics;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Threading;
using DatePicker = Ursa.Controls.DatePicker;
using TimePicker = Ursa.Controls.TimePicker;

namespace TimeCalc.Views;

public partial class TimerView : UserControl
{
    private const string StartText = "Text.Start";
    private const string StopText = "Text.Stop";

    private readonly TimeProvider _timeProvider;
    private readonly Func<CancellationToken, Task> _playAlarm;
    private readonly DispatcherTimer _timer;
    private readonly DispatcherTimer _startUpdateTimer;
    private bool _startFollowsClock = true;
    private bool _updatingStart;
    private DateTime _timerEndUtc;
    private CancellationTokenSource? _alarm;

    private (DateTime Min, DateTime Max) _limits;

    internal (DateTime Min, DateTime Max) Limits
    {
        get => _limits;
        set
        {
            _limits = value;
            dpStartDate.Limits = value;
        }
    }

    internal bool IsRunning => _timer.IsEnabled || _alarm is not null;

    public TimerView() : this(TimeProvider.System, AlertSound.PlayAsync)
    {
    }

    internal TimerView(TimeProvider timeProvider, Func<CancellationToken, Task> playAlarm)
    {
        _timeProvider = timeProvider;
        _playAlarm = playAlarm;
        InitializeComponent();
        Limits = DateLimits.Around(_timeProvider.GetLocalNow().Date);
        dpStartDate.UseSystemDateFormat();
        dpStartDate.OnSelectionChanged(Start_Changed);
        tpStartTime.OnSelectionChanged(StartTime_Changed);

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

    private void StartTime_Changed()
    {
        if (!_updatingStart && _startFollowsClock)
            ShowCurrentDate();

        Start_Changed();
    }

    private void ShowCurrentDate()
    {
        _updatingStart = true;
        dpStartDate.SelectedDate = _timeProvider.GetLocalNow().Date;
        _updatingStart = false;
    }

    private void Start_Changed()
    {
        if (_updatingStart)
            return;

        _startFollowsClock = false;
        lblDurationError.IsVisible = false;
    }

    private void Duration_TextChanged(object? sender, TextChangedEventArgs e)
        => lblDurationError.IsVisible = false;

    private void UpdateStart()
    {
        if (!_startFollowsClock || IsRunning)
            return;

        var now = DateTimeCalculator.TruncateToMinute(_timeProvider.GetLocalNow().DateTime);

        _updatingStart = true;
        dpStartDate.SelectedDate = now.Date;
        tpStartTime.SelectedTime = now.TimeOfDay;
        _updatingStart = false;
    }

    private void btnStart_Click(object? sender, RoutedEventArgs e)
    {
        if (IsRunning)
            StopTimer();
        else
            StartTimer();
    }

    private void StartTimer()
    {
        UpdateStart();

        var startUtc = _startFollowsClock
            ? _timeProvider.GetUtcNow().UtcDateTime
            : ToUtc(DateTimeCalculator.Compose(
                dpStartDate.SelectedDate?.Date, tpStartTime.SelectedTime, _timeProvider.GetLocalNow().Date));

        var (min, max) = Limits;
        var endUtc = DateTimeCalculator.AddDuration(
            startUtc, tbHours.Text, tbMinutes.Text, ToUtc(min), ToUtc(max));

        lblDurationError.IsVisible = endUtc is null;

        if (endUtc is null)
            return;

        _timerEndUtc = endUtc.Value;
        _startFollowsClock = true;
        ShowTimerState(operates: true);
        _timer.Start();
        Timer_Tick(this, EventArgs.Empty);
    }

    private DateTime ToUtc(DateTime localTime)
        => DateTimeCalculator.ToUtc(localTime, _timeProvider.LocalTimeZone);

    private void StopTimer()
    {
        _timer.Stop();
        _alarm?.Cancel();
        _alarm = null;
        ShowTimerState(operates: false);
        UpdateStart();
    }

    private void ShowTimerState(bool operates)
    {
        lblCountdown.IsVisible = operates;
        btnStart.Bind(ContentProperty, btnStart.GetResourceObservable(operates ? StopText : StartText));
        btnStart.Classes.Set("Primary", !operates);
        btnStart.Classes.Set("Danger", operates);
    }

    private void Timer_Tick(object? sender, EventArgs e)
    {
        var timeLeft = _timerEndUtc - _timeProvider.GetUtcNow().UtcDateTime;

        if (Countdown.IsExpired(timeLeft))
        {
            _timer.Stop();
            lblCountdown.Text = Countdown.Format(TimeSpan.Zero);
            _ = RunAlarmAsync();
            return;
        }

        lblCountdown.Text = Countdown.Format(timeLeft);
    }

    private async Task RunAlarmAsync()
    {
        using var alarm = new CancellationTokenSource();
        var cancellationToken = alarm.Token;
        _alarm = alarm;

        while (!cancellationToken.IsCancellationRequested)
        {
            try
            {
                await Task.Run(() => _playAlarm(cancellationToken), cancellationToken);
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                return;
            }
            catch (Exception exception)
            {
                Trace.TraceError($"The alarm sound failed: {exception}");
            }

            await Task.Delay(TimeSpan.FromSeconds(10), _timeProvider, cancellationToken)
                .ConfigureAwait(ConfigureAwaitOptions.ContinueOnCapturedContext | ConfigureAwaitOptions.SuppressThrowing);
        }
    }
}
