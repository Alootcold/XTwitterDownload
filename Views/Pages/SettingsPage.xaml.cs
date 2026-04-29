using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System;
using System.IO;
using System.Threading.Tasks;
using Windows.Storage;
using Windows.Storage.Pickers;
using XTwitterDownload.Models;
using XTwitterDownload.Services;

namespace XTwitterDownload.Views.Pages
{
    public sealed partial class SettingsPage : Page
    {
        private readonly LocalizationService _localization = LocalizationService.Instance;
        private readonly ThemeService _themeService;
        private bool _isInitializing = true;

        public SettingsPage()
        {
            this.InitializeComponent();
            _themeService = ThemeService.Instance;
            InitializeDownloadPath();
            UpdateUIText();
            _localization.LanguageChanged += OnLanguageChanged;
            _themeService.VisualModeChanged += OnThemeModeChanged;
            InitializeLanguageSelection();
            InitializeThemeSelection();
            _isInitializing = false;
        }

        private void InitializeDownloadPath()
        {
            try
            {
                var settings = ApplicationData.Current.LocalSettings;
                if (settings.Values.TryGetValue("DownloadPath", out var path) && !string.IsNullOrEmpty(path?.ToString()))
                {
                    DownloadPathBox.Text = path.ToString();
                }
                else
                {
                    var defaultPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyPictures), "XTwitterDownload");
                    DownloadPathBox.Text = defaultPath;
                }
            }
            catch
            {
                DownloadPathBox.Text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyPictures), "XTwitterDownload");
            }
        }

        private void OnLanguageChanged(object? sender, System.EventArgs e)
        {
            UpdateUIText();
        }

        private void OnThemeModeChanged(object? sender, VisualMode e)
        {
            _isInitializing = true;
            UpdateThemeRadioButtons();
            _isInitializing = false;
        }

        private void UpdateUIText()
        {
            TitleText.Text = _localization.GetString("SettingsPage_Title");
            LanguageLabel.Text = _localization.GetString("SettingsPage_LanguageLabel");
            ThemeLabel.Text = _localization.GetString("SettingsPage_ThemeLabel");
            ThemeAutoRadio.Content = _localization.GetString("SettingsPage_ThemeAuto");
            ThemeLightRadio.Content = _localization.GetString("SettingsPage_ThemeLight");
            ThemeDarkRadio.Content = _localization.GetString("SettingsPage_ThemeDark");
            DownloadPathLabel.Text = _localization.GetString("SettingsPage_DownloadPathLabel");
            BrowsePathButton.Content = _localization.GetString("SettingsPage_BrowseButton");
            TipsLabel.Text = _localization.GetString("SettingsPage_TipsLabel");
            Tip1.Text = _localization.GetString("SettingsPage_Tip1");
            Tip2.Text = _localization.GetString("SettingsPage_Tip2");
            Tip3.Text = _localization.GetString("SettingsPage_Tip3");
            Tip4.Text = _localization.GetString("SettingsPage_Tip4");
        }

        private void InitializeLanguageSelection()
        {
            var currentLang = _localization.CurrentLanguage;
            for (int i = 0; i < LanguageComboBox.Items.Count; i++)
            {
                if (LanguageComboBox.Items[i] is ComboBoxItem item && item.Tag?.ToString() == currentLang)
                {
                    LanguageComboBox.SelectedIndex = i;
                    break;
                }
            }
        }

        private void InitializeThemeSelection()
        {
            _isInitializing = true;
            UpdateThemeRadioButtons();
            _isInitializing = false;
        }

        private void UpdateThemeRadioButtons()
        {
            switch (_themeService.CurrentMode)
            {
                case VisualMode.Auto:
                    ThemeAutoRadio.IsChecked = true;
                    break;
                case VisualMode.Light:
                    ThemeLightRadio.IsChecked = true;
                    break;
                case VisualMode.Dark:
                    ThemeDarkRadio.IsChecked = true;
                    break;
            }
        }

        private void LanguageComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (_isInitializing)
                return;

            if (LanguageComboBox.SelectedItem is ComboBoxItem selectedItem)
            {
                var langTag = selectedItem.Tag?.ToString();
                if (!string.IsNullOrEmpty(langTag))
                {
                    _localization.SetLanguage(langTag);
                }
            }
        }

        private void ThemeAutoRadio_Checked(object sender, RoutedEventArgs e)
        {
            if (_isInitializing)
                return;
            _themeService.SetVisualMode(VisualMode.Auto);
        }

        private void ThemeLightRadio_Checked(object sender, RoutedEventArgs e)
        {
            if (_isInitializing)
                return;
            _themeService.SetVisualMode(VisualMode.Light);
        }

        private void ThemeDarkRadio_Checked(object sender, RoutedEventArgs e)
        {
            if (_isInitializing)
                return;
            _themeService.SetVisualMode(VisualMode.Dark);
        }

        private async void BrowsePathButton_Click(object sender, RoutedEventArgs e)
        {
            var folderPicker = new FolderPicker();
            folderPicker.SuggestedStartLocation = PickerLocationId.PicturesLibrary;
            folderPicker.FileTypeFilter.Add("*");

            var hwnd = WinRT.Interop.WindowNative.GetWindowHandle(App.MainWindow);
            WinRT.Interop.InitializeWithWindow.Initialize(folderPicker, hwnd);

            var folder = await folderPicker.PickSingleFolderAsync().AsTask();
            if (folder != null)
            {
                DownloadPathBox.Text = folder.Path;
                try
                {
                    var settings = ApplicationData.Current.LocalSettings;
                    settings.Values["DownloadPath"] = folder.Path;
                }
                catch { }
            }
        }
    }
}