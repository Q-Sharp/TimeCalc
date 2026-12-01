using System.Diagnostics;

namespace TimeCalc.Tests;

internal sealed class WaitingProcesses : IDisposable
{
    private readonly Lock _lock = new();
    private readonly List<Process> _processes = [];
    private bool _isDisposed;

    public int StartedCount
    {
        get
        {
            lock (_lock)
                return _processes.Count;
        }
    }

    public int RunningCount
    {
        get
        {
            lock (_lock)
                return _processes.Count(process => !process.HasExited);
        }
    }

    public static (string Player, string File) Wait(int seconds)
        => OperatingSystem.IsWindows()
            ? ("ping", $"-n {seconds + 1} 127.0.0.1")
            : ("sleep", $"{seconds}");

    public Process? Start(string command, string arguments)
    {
        lock (_lock)
        {
            if (_isDisposed)
                return null;

            var process = Process.Start(new ProcessStartInfo(command, arguments) { CreateNoWindow = true })!;
            _processes.Add(OpenSecondHandle(process.Id));
            return process;
        }
    }

    public void Kill()
    {
        lock (_lock)
        {
            foreach (var process in _processes)
            {
                process.Kill();
                process.WaitForExit();
            }
        }
    }

    public void Dispose()
    {
        lock (_lock)
        {
            _isDisposed = true;
            Kill();
            _processes.ForEach(process => process.Dispose());
        }
    }

    private static Process OpenSecondHandle(int processId)
    {
        var process = Process.GetProcessById(processId);
        _ = process.SafeHandle;
        return process;
    }
}
