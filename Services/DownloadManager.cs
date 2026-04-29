using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Windows.Storage;
using XTwitterDownload.Models;

namespace XTwitterDownload.Services
{
    public class DownloadManager
    {
        private static DownloadManager? _instance;
        private static readonly object _lock = new object();
        private readonly HttpClient _httpClient;
        private readonly Dictionary<string, CancellationTokenSource> _downloadCancellations;
        private bool _isDownloading;

        public static DownloadManager Instance
        {
            get
            {
                if (_instance == null)
                {
                    lock (_lock)
                    {
                        _instance ??= new DownloadManager();
                    }
                }
                return _instance;
            }
        }

        public ObservableCollection<DownloadTask> DownloadHistory { get; } = new();
        public ObservableCollection<DownloadTask> ActiveDownloads { get; } = new();

        public event EventHandler<DownloadTask>? DownloadAdded;
        public event EventHandler<DownloadTask>? DownloadUpdated;
        public event EventHandler<DownloadTask>? DownloadRemoved;
        public event EventHandler<DownloadTask>? DownloadCompleted;

        private DownloadManager()
        {
            _httpClient = new HttpClient();
            _httpClient.Timeout = TimeSpan.FromMinutes(30);
            _downloadCancellations = new Dictionary<string, CancellationTokenSource>();
        }

        public async void AddDownload(DownloadTask task)
        {
            task.Status = DownloadStatus.Pending;
            DownloadHistory.Insert(0, task);
            ActiveDownloads.Add(task);
            DownloadAdded?.Invoke(this, task);

            await StartDownloadAsync(task);
        }

        public async Task StartDownloadAsync(DownloadTask task)
        {
            if (_isDownloading)
            {
                return;
            }

            _isDownloading = true;

            try
            {
                task.Status = DownloadStatus.Downloading;

                var cts = new CancellationTokenSource();
                _downloadCancellations[task.Id] = cts;

                var downloadPath = GetDownloadPath();
                var fileName = GetFileName(task);
                var fullPath = Path.Combine(downloadPath, fileName);

                Directory.CreateDirectory(downloadPath);

                if (task.Type == MediaType.Image)
                {
                    var imageIndex = 0;
                    foreach (var imageUrl in task.ImageUrls)
                    {
                        imageIndex++;
                        var extension = Path.GetExtension(imageUrl.Split('?')[0]);
                        if (string.IsNullOrEmpty(extension) || extension.Length > 5 || !extension.Contains("."))
                        {
                            extension = ".jpg";
                        }
                        var imageFileName = $"{GetSafeFileName(task.Title)}_{imageIndex}{extension}";
                        var imagePath = Path.Combine(downloadPath, imageFileName);
                        await DownloadSingleFileAsync(task, imageUrl, imagePath, cts.Token);
                    }
                }
                else
                {
                    // 对于视频任务，同时下载视频和预览图（作为封面图保存）
                    var videoIndex = 0;
                    foreach (var video in task.Videos)
                    {
                        videoIndex++;
                        var extension = Path.GetExtension(video.Url.Split('?')[0]);
                        if (string.IsNullOrEmpty(extension) || extension.Length > 5 || !extension.Contains("."))
                        {
                            extension = ".mp4";
                        }
                        var videoFileName = $"{GetSafeFileName(task.Title)}_video_{videoIndex}{extension}";
                        var videoPath = Path.Combine(downloadPath, videoFileName);
                        await DownloadSingleFileAsync(task, video.Url, videoPath, cts.Token);
                    }
                    
                    var imageIndex = 0;
                    foreach (var imageUrl in task.ImageUrls)
                    {
                        imageIndex++;
                        var extension = Path.GetExtension(imageUrl.Split('?')[0]);
                        if (string.IsNullOrEmpty(extension) || extension.Length > 5 || !extension.Contains("."))
                        {
                            extension = ".jpg";
                        }
                        var imageFileName = $"{GetSafeFileName(task.Title)}_thumb_{imageIndex}{extension}";
                        var imagePath = Path.Combine(downloadPath, imageFileName);
                        await DownloadSingleFileAsync(task, imageUrl, imagePath, cts.Token);
                    }
                }

                task.Status = DownloadStatus.Completed;
                task.Progress = 100;
            }
            catch (OperationCanceledException)
            {
                task.Status = DownloadStatus.Cancelled;
            }
            catch (Exception ex)
            {
                task.Status = DownloadStatus.Failed;
                task.ErrorMessage = ex.Message;
            }
            finally
            {
                _isDownloading = false;
                _downloadCancellations.Remove(task.Id);
                DownloadCompleted?.Invoke(this, task);
            }
        }

        private async Task DownloadSingleFileAsync(DownloadTask task, string url, string savePath, CancellationToken cancellationToken)
        {
            using var response = await _httpClient.GetAsync(url, HttpCompletionOption.ResponseHeadersRead, cancellationToken);
            response.EnsureSuccessStatusCode();

            var totalBytes = response.Content.Headers.ContentLength ?? 0;
            task.TotalBytes = totalBytes;

            await using var contentStream = await response.Content.ReadAsStreamAsync(cancellationToken);
            await using var fileStream = new FileStream(savePath, FileMode.Create, FileAccess.Write, FileShare.None, 8192, true);

            var buffer = new byte[8192];
            long totalBytesRead = 0;
            int bytesRead;

            while ((bytesRead = await contentStream.ReadAsync(buffer, cancellationToken)) > 0)
            {
                await fileStream.WriteAsync(buffer.AsMemory(0, bytesRead), cancellationToken);
                totalBytesRead += bytesRead;

                if (totalBytes > 0)
                {
                    task.Progress = (double)totalBytesRead / totalBytes * 100;
                    task.DownloadedBytes = totalBytesRead;
                }
                else
                {
                    task.Progress = 0;
                }

                DownloadUpdated?.Invoke(this, task);
            }

            task.SavePath = savePath;
        }

        public void CancelDownload(DownloadTask task)
        {
            if (_downloadCancellations.TryGetValue(task.Id, out var cts))
            {
                cts.Cancel();
            }
        }

        public void RemoveDownload(DownloadTask task)
        {
            CancelDownload(task);

            if (ActiveDownloads.Contains(task))
            {
                ActiveDownloads.Remove(task);
            }

            if (DownloadHistory.Contains(task))
            {
                DownloadHistory.Remove(task);
                DownloadRemoved?.Invoke(this, task);
            }
        }

        public void ClearHistory()
        {
            foreach (var task in ActiveDownloads.ToList())
            {
                CancelDownload(task);
            }

            ActiveDownloads.Clear();
            DownloadHistory.Clear();
        }

        private string GetDownloadPath()
        {
            try
            {
                var settings = ApplicationData.Current.LocalSettings;
                if (settings.Values.TryGetValue("DownloadPath", out var path) && !string.IsNullOrEmpty(path?.ToString()))
                {
                    return path.ToString()!;
                }
            }
            catch { }

            return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyPictures), "XTwitterDownload");
        }

        private string GetFileName(DownloadTask task)
        {
            var extension = Path.GetExtension(task.Thumbnail);
            if (string.IsNullOrEmpty(extension))
            {
                extension = ".jpg";
            }

            return $"{GetSafeFileName(task.Title)}{extension}";
        }

        private string GetSafeFileName(string title)
        {
            if (string.IsNullOrEmpty(title))
            {
                return $"download_{DateTime.Now:yyyyMMddHHmmss}";
            }

            var safeTitle = new string(title.Where(c => !Path.GetInvalidFileNameChars().Contains(c)).ToArray());

            if (safeTitle.Length > 50)
            {
                safeTitle = safeTitle.Substring(0, 50);
            }

            return safeTitle;
        }
    }
}
