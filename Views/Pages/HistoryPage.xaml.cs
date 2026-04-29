using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using XTwitterDownload.Services;

namespace XTwitterDownload.Views.Pages
{
    public sealed partial class HistoryPage : Page
    {
        private readonly LocalizationService _localization = LocalizationService.Instance;

        public HistoryPage()
        {
            this.InitializeComponent();
            UpdateUIText();
            _localization.LanguageChanged += OnLanguageChanged;
            HistoryListView.ItemsSource = DownloadManager.Instance.DownloadHistory;
            UpdateEmptyState();

            DownloadManager.Instance.DownloadAdded += OnDownloadChanged;
            DownloadManager.Instance.DownloadRemoved += OnDownloadChanged;
        }

        private void OnLanguageChanged(object? sender, System.EventArgs e)
        {
            UpdateUIText();
            UpdateEmptyState();
        }

        private void UpdateUIText()
        {
            TitleText.Text = _localization.GetString("HistoryPage_Title");
            EmptyText.Text = _localization.GetString("HistoryPage_EmptyText");
        }

        private void OnDownloadChanged(object? sender, XTwitterDownload.Models.DownloadTask e)
        {
            UpdateEmptyState();
        }

        private void UpdateEmptyState()
        {
            EmptyStatePanel.Visibility = DownloadManager.Instance.DownloadHistory.Count == 0
                ? Visibility.Visible
                : Visibility.Collapsed;
            HistoryListView.Visibility = DownloadManager.Instance.DownloadHistory.Count > 0
                ? Visibility.Visible
                : Visibility.Collapsed;
        }
    }
}