using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System;
using Windows.ApplicationModel;
using XTwitterDownload.Services;
using Microsoft.UI;
using Microsoft.UI.Windowing;

namespace XTwitterDownload
{
    public sealed partial class MainWindow : Window
    {
        private readonly LocalizationService _localization = LocalizationService.Instance;

        public MainWindow()
        {
            this.InitializeComponent();
            NavigationView.IsSettingsVisible = false;
            NavigationView.SelectionChanged += NavigationView_SelectionChanged;
            _localization.LanguageChanged += OnLanguageChanged;
            UpdateNavItemsText();
            ContentFrame.Navigate(typeof(Views.Pages.HomePage));
            SetWindowIcon();
        }

        private void SetWindowIcon()
        {
            var hWnd = WinRT.Interop.WindowNative.GetWindowHandle(this);
            var windowId = Microsoft.UI.Win32Interop.GetWindowIdFromWindow(hWnd);
            var appWindow = AppWindow.GetFromWindowId(windowId);

            if (appWindow != null)
            {
                try
                {
                    var iconPath = System.IO.Path.Combine(
                        Package.Current.InstalledLocation.Path,
                        "Assets",
                        "icon.ico"
                    );

                    if (System.IO.File.Exists(iconPath))
                    {
                        appWindow.SetIcon(iconPath);
                    }
                }
                catch
                {
                }
            }
        }

        private void OnLanguageChanged(object? sender, EventArgs e)
        {
            UpdateNavItemsText();
        }

        private void UpdateNavItemsText()
        {
            HomeNavItem.Content = _localization.GetString("Nav_Home");
            DownloadListNavItem.Content = _localization.GetString("Nav_DownloadList");
            HistoryNavItem.Content = _localization.GetString("Nav_History");
            SettingsNavItem.Content = _localization.GetString("Nav_Settings");
            AboutNavItem.Content = _localization.GetString("Nav_About");
        }

        private void NavigationView_SelectionChanged(NavigationView sender, NavigationViewSelectionChangedEventArgs args)
        {
            if (args.SelectedItem is NavigationViewItem item)
            {
                var tag = item.Tag?.ToString();
                Type? pageType = null;

                switch (tag)
                {
                    case "HomePage":
                        pageType = typeof(Views.Pages.HomePage);
                        break;
                    case "DownloadListPage":
                        pageType = typeof(Views.Pages.DownloadListPage);
                        break;
                    case "HistoryPage":
                        pageType = typeof(Views.Pages.HistoryPage);
                        break;
                    case "SettingsPage":
                        pageType = typeof(Views.Pages.SettingsPage);
                        break;
                    case "AboutPage":
                        pageType = typeof(Views.Pages.AboutPage);
                        break;
                }

                if (pageType != null)
                {
                    ContentFrame.Navigate(pageType);
                }
            }
        }
    }
}