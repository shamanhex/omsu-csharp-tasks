using System.Globalization;

namespace SecScrub.Logging;

public enum LogLevel
{
    Info,
    Warning,
    Error,
}

/// <summary>
/// Appends log records to a file stored next to the executable. The file name
/// contains the ISO week number, which provides weekly rotation. Only the launch
/// fact, completion status, errors and warnings are recorded; no sensitive data
/// (secrets, salt values or input/output content) is ever written.
/// </summary>
public sealed class ScrubLogger : IDisposable
{
    private readonly object _sync = new();
    private readonly string _directory;
    private string? _currentFile;
    private StreamWriter? _writer;

    public ScrubLogger(string directory)
    {
        _directory = directory;
    }

    public void Info(string message) => Write(LogLevel.Info, message);

    public void Warning(string message) => Write(LogLevel.Warning, message);

    public void Error(string message) => Write(LogLevel.Error, message);

    private void Write(LogLevel level, string message)
    {
        try
        {
            lock (_sync)
            {
                string file = GetLogFilePath();
                if (!string.Equals(file, _currentFile, StringComparison.Ordinal))
                {
                    _writer?.Dispose();
                    Directory.CreateDirectory(_directory);
                    _writer = new StreamWriter(file, append: true) { AutoFlush = true };
                    _currentFile = file;
                }

                _writer!.WriteLine($"{DateTimeOffset.Now:yyyy-MM-dd HH:mm:ss zzz} [{level.ToString().ToUpperInvariant()}] {message}");
            }
        }
        catch
        {
            // Logging must never break the application itself.
        }
    }

    private string GetLogFilePath()
    {
        DateTime now = DateTime.Now;
        int week = ISOWeek.GetWeekOfYear(now);
        return Path.Combine(_directory, $"secscrub-{now:yyyy}-W{week:D2}.log");
    }

    public void Dispose()
    {
        lock (_sync)
        {
            _writer?.Dispose();
            _writer = null;
            _currentFile = null;
        }
    }
}
