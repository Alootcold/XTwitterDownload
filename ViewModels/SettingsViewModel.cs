using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.UI.Xaml;
using System;
using System.Globalization;
using System.Threading.Tasks;

namespace XTwitterDownload.ViewModels
{
    public partial class SettingsViewModel : ObservableObject
    {
        [ObservableProperty]
        private string _currentLanguage = "zh-CN";

        [ObservableProperty]
        private string _currentVisualMode = "Light";

        [ObservableProperty]
        private string _downloadPath = string.Empty;

        public string[] AvailableLanguages { get; } = { "zh-CN", "en-US" };

        public string[] AvailableVisualModes { get; } = { "Light", "Dark" };

        public SettingsViewModel()
        {
            var lang = CultureInfo.CurrentUICulture.Name;
            CurrentLanguage = lang.StartsWith("zh") ? "zh-CN" : "en-US";
            CurrentVisualMode = Application.Current.RequestedTheme == ApplicationTheme.Dark ? "Dark" : "Light";
            DownloadPath = Environment.GetFolderPath(Environment.SpecialFolder.MyVideos);
        }

        [RelayCommand]
        private void SwitchLanguage(string? language)
        {
            if (string.IsNullOrEmpty(language)) return;

            CurrentLanguage = language;

            var resourceUri = language == "zh-CN"
                ? new Uri("ms-appx:///Resources/lang/zh-CN.xaml", UriKind.Absolute)
                : new Uri("ms-appx:///Resources/lang/en-US.xaml", UriKind.Absolute);

            var dict = new ResourceDictionary { Source = resourceUri };
            Application.Current.Resources.MergedDictionaries.Clear();
            Application.Current.Resources.MergedDictionaries.Add(dict);
        }

        [RelayCommand]
        private void SwitchVisualMode(string? mode)
        {
            if (string.IsNullOrEmpty(mode)) return;

            CurrentVisualMode = mode;
            Application.Current.RequestedTheme = mode == "Dark" ? ApplicationTheme.Dark : ApplicationTheme.Light;
        }

        [RelayCommand]
        private void BrowseFolder()
        {
            DownloadPath = System.IO.Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
                "Downloads",
                "X-TwitterDown"
            );
        }
    }
}