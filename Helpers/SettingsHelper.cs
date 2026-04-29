using System;
using Windows.Storage;

namespace XTwitterDownload.Helpers;

public static class SettingsHelper
{
    private static ApplicationDataContainer? _settings;

    public static class Keys
    {
        public const string Language = "Language";
        public const string VisualMode = "VisualMode";
        public const string DownloadPath = "DownloadPath";
        public const string AutoDownload = "AutoDownload";
        public const string MaxConcurrentDownloads = "MaxConcurrentDownloads";
        public const string UserId = "UserId";
        public const string UserName = "UserName";
        public const string AuthToken = "AuthToken";
        public const string IsLoggedIn = "IsLoggedIn";
    }

    private static ApplicationDataContainer Settings
    {
        get
        {
            if (_settings == null)
            {
                _settings = ApplicationData.Current.LocalSettings;
            }
            return _settings;
        }
    }

    public static void SaveSetting<T>(string key, T value)
    {
        try
        {
            if (value == null)
            {
                Settings.Values.Remove(key);
                return;
            }

            if (value is string stringValue)
            {
                Settings.Values[key] = stringValue;
            }
            else if (value is int intValue)
            {
                Settings.Values[key] = intValue;
            }
            else if (value is bool boolValue)
            {
                Settings.Values[key] = boolValue;
            }
            else if (value is double doubleValue)
            {
                Settings.Values[key] = doubleValue;
            }
            else if (value is long longValue)
            {
                Settings.Values[key] = longValue;
            }
            else
            {
                Settings.Values[key] = value.ToString();
            }
        }
        catch (Exception ex)
        {
            LoggerHelper.Error($"Failed to save setting: {key}", ex);
        }
    }

    public static T GetSetting<T>(string key, T defaultValue)
    {
        try
        {
            if (!Settings.Values.TryGetValue(key, out var value))
            {
                return defaultValue;
            }

            if (value == null)
            {
                return defaultValue;
            }

            if (typeof(T) == typeof(string))
            {
                return (T)(object)(value.ToString() ?? string.Empty);
            }

            if (typeof(T) == typeof(int))
            {
                if (value is int intValue)
                    return (T)(object)intValue;
                if (int.TryParse(value.ToString(), out var parsedInt))
                    return (T)(object)parsedInt;
                return defaultValue;
            }

            if (typeof(T) == typeof(bool))
            {
                if (value is bool boolValue)
                    return (T)(object)boolValue;
                if (bool.TryParse(value.ToString(), out var parsedBool))
                    return (T)(object)parsedBool;
                return defaultValue;
            }

            if (typeof(T) == typeof(double))
            {
                if (value is double doubleValue)
                    return (T)(object)doubleValue;
                if (double.TryParse(value.ToString(), out var parsedDouble))
                    return (T)(object)parsedDouble;
                return defaultValue;
            }

            if (typeof(T) == typeof(long))
            {
                if (value is long longValue)
                    return (T)(object)longValue;
                if (long.TryParse(value.ToString(), out var parsedLong))
                    return (T)(object)parsedLong;
                return defaultValue;
            }

            if (value is T typedValue)
            {
                return typedValue;
            }

            return defaultValue;
        }
        catch (Exception ex)
        {
            LoggerHelper.Error($"Failed to get setting: {key}", ex);
            return defaultValue;
        }
    }

    public static void RemoveSetting(string key)
    {
        try
        {
            Settings.Values.Remove(key);
        }
        catch (Exception ex)
        {
            LoggerHelper.Error($"Failed to remove setting: {key}", ex);
        }
    }

    public static bool HasSetting(string key)
    {
        try
        {
            return Settings.Values.ContainsKey(key);
        }
        catch
        {
            return false;
        }
    }

    public static void ClearAllSettings()
    {
        try
        {
            Settings.Values.Clear();
        }
        catch (Exception ex)
        {
            LoggerHelper.Error("Failed to clear all settings", ex);
        }
    }
}