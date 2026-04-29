using System;
using System.Diagnostics;
using System.IO;
using System.Linq;

namespace XTwitterDownload.Helpers;

public static class FileHelper
{
    private static readonly char[] InvalidFileNameChars = Path.GetInvalidFileNameChars();

    public static void EnsureDirectoryExists(string path)
    {
        if (string.IsNullOrWhiteSpace(path))
            return;

        try
        {
            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }
        }
        catch (Exception ex)
        {
            LoggerHelper.Error($"Failed to create directory: {path}", ex);
        }
    }

    public static string GetDefaultDownloadPath()
    {
        var downloadPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
            "Downloads",
            "X-TwitterDown");

        EnsureDirectoryExists(downloadPath);

        return downloadPath;
    }

    public static string SanitizeFileName(string fileName)
    {
        if (string.IsNullOrWhiteSpace(fileName))
            return "unnamed";

        var sanitized = new string(fileName
            .Where(c => !InvalidFileNameChars.Contains(c))
            .ToArray());

        sanitized = sanitized.Trim();

        if (string.IsNullOrWhiteSpace(sanitized))
            return "unnamed";

        if (sanitized.Length > 200)
            sanitized = sanitized.Substring(0, 200);

        return sanitized;
    }

    public static void OpenFolderInExplorer(string path)
    {
        if (string.IsNullOrWhiteSpace(path))
            return;

        try
        {
            var folderPath = path;

            if (File.Exists(path))
            {
                folderPath = Path.GetDirectoryName(path) ?? path;
            }

            if (Directory.Exists(folderPath))
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = "explorer.exe",
                    Arguments = $"\"{folderPath}\"",
                    UseShellExecute = true
                });
            }
        }
        catch (Exception ex)
        {
            LoggerHelper.Error($"Failed to open folder in explorer: {path}", ex);
        }
    }
}