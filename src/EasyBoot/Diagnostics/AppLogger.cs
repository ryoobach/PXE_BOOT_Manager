using System.Text;
using System.Text.RegularExpressions;
using Microsoft.Maui.Storage;

namespace EasyBoot.Diagnostics;

public static class AppLogger
{
    private static readonly object Sync = new();
    private static string? _logDirectory;
    private static string? _currentLogPath;

    public static string LogDirectory => _logDirectory ?? Path.Combine(FileSystem.AppDataDirectory, "Logs");
    public static string CurrentLogPath => _currentLogPath ?? Path.Combine(LogDirectory, $"{DateTime.Now:yyyy-MM-dd}.log");

    public static void Initialize()
    {
        lock (Sync)
        {
            _logDirectory = Path.Combine(FileSystem.AppDataDirectory, "Logs");
            Directory.CreateDirectory(_logDirectory);
            _currentLogPath = Path.Combine(_logDirectory, $"{DateTime.Now:yyyy-MM-dd}.log");
            Write("INFO", $"Application started. Version={AppInfo.Current.VersionString}; Platform={DeviceInfo.Current.Platform}; OS={DeviceInfo.Current.VersionString}; Model={DeviceInfo.Current.Model}");
        }
    }

    public static void Info(string message) => Write("INFO", message);
    public static void Warning(string message) => Write("WARN", message);
    public static void Error(string message, Exception? exception = null)
        => Write("ERROR", exception is null ? message : $"{message} | {exception.GetType().Name}: {exception.Message}");

    private static void Write(string level, string message)
    {
        try
        {
            lock (Sync)
            {
                var directory = _logDirectory ?? Path.Combine(FileSystem.AppDataDirectory, "Logs");
                Directory.CreateDirectory(directory);
                var path = _currentLogPath ?? Path.Combine(directory, $"{DateTime.Now:yyyy-MM-dd}.log");
                var safeMessage = Redact(message);
                File.AppendAllText(path, $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff}] [{level}] {safeMessage}{Environment.NewLine}", Encoding.UTF8);
                _currentLogPath = path;
            }
        }
        catch
        {
            // Logging must never prevent the application from starting or operating.
        }
    }

    public static string ReadCurrentLog()
    {
        lock (Sync)
            return File.Exists(CurrentLogPath) ? File.ReadAllText(CurrentLogPath, Encoding.UTF8) : "No log entries yet.";
    }

    public static void MarkSent(string fileName)
    {
        try
        {
            var sentDirectory = Path.Combine(LogDirectory, "Sent");
            Directory.CreateDirectory(sentDirectory);
            File.WriteAllText(Path.Combine(sentDirectory, fileName + ".sent"), DateTimeOffset.UtcNow.ToString("O"));
        }
        catch (Exception ex) { Error("Could not mark log as sent.", ex); }
    }

    private static string Redact(string value)
    {
        value = Regex.Replace(value, @"(?i)(bearer\s+)[^\s]+", "$1[REDACTED]");
        value = Regex.Replace(value, @"(?i)(gh[pousr]_[A-Za-z0-9_]{20,})", "[REDACTED_TOKEN]");
        value = Regex.Replace(value, @"(?i)(password|token|secret|authorization)\s*[:=]\s*[^\s,;]+", "$1=[REDACTED]");
        value = Regex.Replace(value, @"\b(?:\d{1,3}\.){3}\d{1,3}\b", "[IP]");
        value = Regex.Replace(value, @"(?i)\b(?:[0-9a-f]{2}[:-]){5}[0-9a-f]{2}\b", "[MAC]");
        value = Regex.Replace(value, @"[A-Z0-9._%+-]+@[A-Z0-9.-]+\.[A-Z]{2,}", "[EMAIL]", RegexOptions.IgnoreCase);
        value = Regex.Replace(value, @"(?i)C:\\Users\\[^\\]+", @"C:\Users\[USER]");
        return value;
    }
}