using System;
using System.Collections.Generic;
using System.ComponentModel;
using XTwitterDownload.Services;

namespace XTwitterDownload.Models
{
    public class DownloadTask : INotifyPropertyChanged
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string Url { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Author { get; set; } = string.Empty;
        public string AuthorAvatarUrl { get; set; } = string.Empty;
        public string Thumbnail { get; set; } = string.Empty;
        public List<string> ImageUrls { get; set; } = new();
        public string DownloadTime { get; set; } = string.Empty;
        public string SavePath { get; set; } = string.Empty;
        public MediaType Type { get; set; }
        public List<VideoInfo> Videos { get; set; } = new();

        private DownloadStatus _status;
        public DownloadStatus Status
        {
            get => _status;
            set
            {
                if (_status != value)
                {
                    _status = value;
                    OnPropertyChanged(nameof(Status));
                    OnPropertyChanged(nameof(StatusText));
                }
            }
        }

        private double _progress;
        public double Progress
        {
            get => _progress;
            set
            {
                if (Math.Abs(_progress - value) > 0.001)
                {
                    _progress = value;
                    OnPropertyChanged(nameof(Progress));
                }
            }
        }

        public long TotalBytes { get; set; }
        public long DownloadedBytes { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime? CompletedAt { get; set; }
        public string? ErrorMessage { get; set; }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public string StatusText => Status switch
        {
            DownloadStatus.Pending => LocalizationService.Instance.GetString("Status_Pending"),
            DownloadStatus.Downloading => LocalizationService.Instance.GetString("Status_Downloading"),
            DownloadStatus.Completed => LocalizationService.Instance.GetString("Status_Completed"),
            DownloadStatus.Failed => LocalizationService.Instance.GetString("Status_Failed"),
            DownloadStatus.Cancelled => LocalizationService.Instance.GetString("Status_Cancelled"),
            _ => Status.ToString()
        };
    }
}