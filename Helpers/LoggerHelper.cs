using System;
using System.IO;
using System.Threading;

namespace XTwitterDownload.Helpers;

public enum LogLevel
{
    Info,
    Warning,
    Error
}

public static class LoggerHelper
{
    private static readonly string LogDirectory;
    private static readonly string LogFilePath;
    private static readonly Mutex LogMutex;
    private static bool _initialized;

    static LoggerHelper()
    {
        LogDirectory = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "XTwitterDownload",
            "Logs");

        var timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
        LogFilePath = Path.Combine(LogDirectory, $"XTwitterDownload_{timestamp}.log");

        LogMutex = new Mutex(false, "XTwitterDownload_LoggerMutex");
        EnsureLogDirectoryExists();
    }

    private static void EnsureLogDirectoryExists()
    {
        if (_initialized) return;

        try
        {
            if (!Directory.Exists(LogDirectory))
            {
                Directory.CreateDirectory(LogDirectory);
            }
            _initialized = true;
        }
        catch
        {
            _initialized = true;
        }
    }

    public static void Info(string message)
    {
        WriteLog(LogLevel.Info, message);
    }

    public static void Warning(string message)
    {
        WriteLog(LogLevel.Warning, message);
    }

    public static void Error(string message)
    {
        WriteLog(LogLevel.Error, message);
    }

    public static void Error(string message, Exception ex)
    {
        WriteLog(LogLevel.Error, $"{message}\nException: {ex.GetType().Name}\nMessage: {ex.Message}\nStackTrace: {ex.StackTrace}");
    }

    private static void WriteLog(LogLevel level, string message)
    {
        try
        {
            LogMutex.WaitOne();
            try
            {
                EnsureLogDirectoryExists();

                var timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff");
                var logEntry = $"[{timestamp}] [{level}] {message}";

                File.AppendAllText(LogFilePath, logEntry + Environment.NewLine);
            }
            finally
            {
                LogMutex.ReleaseMutex();
            }
        }
        catch
        {
        }
    }

    public static string GetLogFilePath()
    {
        return LogFilePath;
    }
}