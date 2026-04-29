using System;
using Microsoft.UI.Xaml;
using Windows.Storage;
using XTwitterDownload.Models;

namespace XTwitterDownload.Services
{
    public class ThemeService : IThemeService
    {
        private static ThemeService? _instance;
        public static ThemeService Instance => _instance ??= new ThemeService();

        private const string SettingsKey = "VisualMode";
        private VisualMode _currentMode = VisualMode.Auto;
        private bool _isInitialized = false;

        public VisualMode CurrentMode => _currentMode;

        public event EventHandler<VisualMode>? VisualModeChanged;

        private ThemeService()
        {
            _currentMode = LoadSavedMode();
        }

        public void Initialize()
        {
            if (_isInitialized)
                return;

            _isInitialized = true;
            ApplyTheme();
        }

        public void SetVisualMode(VisualMode mode)
        {
            if (_currentMode == mode)
                return;

            _currentMode = mode;
            SaveMode(mode);
            ApplyTheme();
            VisualModeChanged?.Invoke(this, mode);
        }

        public VisualMode GetCurrentMode()
        {
            return _currentMode;
        }

        private void ApplyTheme()
        {
            if (App.MainWindow?.Content is FrameworkElement root)
            {
                switch (_currentMode)
                {
                    case VisualMode.Light:
                        root.RequestedTheme = ElementTheme.Light;
                        break;
                    case VisualMode.Dark:
                        root.RequestedTheme = ElementTheme.Dark;
                        break;
                    case VisualMode.Auto:
                        root.RequestedTheme = ElementTheme.Default;
                        break;
                }
            }
        }

        private VisualMode LoadSavedMode()
        {
            try
            {
                var settings = ApplicationData.Current.LocalSettings;
                if (settings.Values.TryGetValue(SettingsKey, out var value))
                {
                    return (VisualMode)(int)value;
                }
            }
            catch
            {
            }
            return VisualMode.Auto;
        }

        private void SaveMode(VisualMode mode)
        {
            try
            {
                var settings = ApplicationData.Current.LocalSettings;
                settings.Values[SettingsKey] = (int)mode;
            }
            catch
            {
            }
        }
    }
}