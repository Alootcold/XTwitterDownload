using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;

namespace XTwitterDownload.ViewModels
{
    public partial class HistoryViewModel : ObservableObject
    {
        [ObservableProperty]
        private ObservableCollection<DownloadHistoryItem> _downloadHistory = new();

        [ObservableProperty]
        private bool _isRefreshing;

        [RelayCommand]
        private async Task RefreshAsync()
        {
            IsRefreshing = true;

            try
            {
                await Task.Delay(300);
                DownloadHistory.Clear();
            }
            finally
            {
                IsRefreshing = false;
            }
        }

        [RelayCommand]
        private void DeleteHistory(DownloadHistoryItem? item)
        {
            if (item != null && DownloadHistory.Contains(item))
            {
                DownloadHistory.Remove(item);
            }
        }
    }

    public partial class DownloadHistoryItem : ObservableObject
    {
        [ObservableProperty]
        private string _author = string.Empty;

        [ObservableProperty]
        private string _content = string.Empty;

        [ObservableProperty]
        private string _thumbnailUrl = string.Empty;

        [ObservableProperty]
        private DateTime _downloadTime;

        [ObservableProperty]
        private string _filePath = string.Empty;
    }
}