using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using XTwitterDownload.Models;
using XTwitterDownload.Services;

namespace XTwitterDownload.Views.Pages
{
    public sealed partial class DownloadListPage : Page
    {
        private readonly LocalizationService _localization = LocalizationService.Instance;
        public ObservableCollection<DownloadTaskItem> DownloadItems { get; } = new();

        public DownloadListPage()
        {
            this.InitializeComponent();
            UpdateUIText();
            _localization.LanguageChanged += OnLanguageChanged;
            RefreshList();
            UpdateEmptyState();

            DownloadManager.Instance.DownloadAdded += OnDownloadAdded;
            DownloadManager.Instance.DownloadUpdated += OnDownloadUpdated;
            DownloadManager.Instance.DownloadRemoved += OnDownloadRemoved;
        }

        private void OnLanguageChanged(object? sender, System.EventArgs e)
        {
            UpdateUIText();
            UpdateEmptyState();
        }

        private void UpdateUIText()
        {
            TitleText.Text = _localization.GetString("DownloadListPage_Title");
            EmptyText.Text = _localization.GetString("DownloadListPage_EmptyText");
        }

        private void OnDownloadAdded(object? sender, DownloadTask e)
        {
            DownloadItems.Insert(0, new DownloadTaskItem(e));
            UpdateEmptyState();
        }

        private void OnDownloadUpdated(object? sender, DownloadTask e)
        {
            var item = DownloadItems.FirstOrDefault(x => x.Task.Id == e.Id);
            if (item != null)
            {
                item.UpdateFrom(e);
            }
            UpdateEmptyState();
        }

        private void OnDownloadRemoved(object? sender, DownloadTask e)
        {
            RefreshList();
            UpdateEmptyState();
        }

        private void RefreshList()
        {
            DownloadItems.Clear();
            foreach (var task in DownloadManager.Instance.DownloadHistory)
            {
                DownloadItems.Add(new DownloadTaskItem(task));
            }
        }

        private void UpdateEmptyState()
        {
            EmptyStatePanel.Visibility = DownloadItems.Count == 0
                ? Visibility.Visible
                : Visibility.Collapsed;
            DownloadListView.Visibility = DownloadItems.Count > 0
                ? Visibility.Visible
                : Visibility.Collapsed;
        }
    }

    public class DownloadTaskItem : INotifyPropertyChanged
    {
        private readonly DownloadTask _task;

        public DownloadTask Task => _task;
        public string Url => _task.Url;
        public double Progress => _task.Progress;
        public string ProgressText => $"{_task.Progress:F0}%";

        public event PropertyChangedEventHandler? PropertyChanged;

        public DownloadTaskItem(DownloadTask task)
        {
            _task = task;
            _task.PropertyChanged += OnTaskPropertyChanged;
        }

        private void OnTaskPropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(DownloadTask.Progress))
            {
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Progress)));
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(ProgressText)));
            }
        }

        public void UpdateFrom(DownloadTask task)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Progress)));
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(ProgressText)));
        }
    }
}