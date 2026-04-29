using System;
using System.IO;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using XTwitterDownload.Models;

namespace XTwitterDownload.Services
{
    public class DownloadService : IDownloadService
    {
        private readonly HttpClient _httpClient;

        public string DefaultDownloadPath => Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
            "Downloads",
            "X-TwitterDown"
        );

        public event EventHandler<DownloadTask>? DownloadCompleted;
        public event EventHandler<DownloadTask>? DownloadFailed;

        public DownloadService()
        {
            _httpClient = new HttpClient();
            _httpClient.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36");
        }

        public async Task<string> EnsureDirectoryExistsAsync(string path)
        {
            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }
            return path;
        }

        public async Task<DownloadTask> DownloadVideoAsync(string url, string savePath, IProgress<double> progress, CancellationToken cancellationToken = default)
        {
            var task = new DownloadTask
            {
                Url = url,
                SavePath = savePath,
                Type = MediaType.Video,
                Status = DownloadStatus.Pending
            };

            try
            {
                task.Status = DownloadStatus.Downloading;
                await EnsureDirectoryExistsAsync(Path.GetDirectoryName(savePath) ?? DefaultDownloadPath);

                using var response = await _httpClient.GetAsync(url, HttpCompletionOption.ResponseHeadersRead, cancellationToken);
                response.EnsureSuccessStatusCode();

                task.TotalBytes = response.Content.Headers.ContentLength ?? 0;

                await using var contentStream = await response.Content.ReadAsStreamAsync(cancellationToken);
                await using var fileStream = new FileStream(savePath, FileMode.Create, FileAccess.Write, FileShare.None, 8192, true);

                var buffer = new byte[8192];
                long totalBytesRead = 0;
                int bytesRead;

                while ((bytesRead = await contentStream.ReadAsync(buffer, cancellationToken)) > 0)
                {
                    await fileStream.WriteAsync(buffer.AsMemory(0, bytesRead), cancellationToken);
                    totalBytesRead += bytesRead;

                    if (task.TotalBytes > 0)
                    {
                        progress.Report((double)totalBytesRead / task.TotalBytes * 100);
                    }

                    task.DownloadedBytes = totalBytesRead;
                    task.Progress = task.TotalBytes > 0 ? (double)totalBytesRead / task.TotalBytes * 100 : 0;
                }

                task.Status = DownloadStatus.Completed;
                task.CompletedAt = DateTime.Now;
                DownloadCompleted?.Invoke(this, task);
            }
            catch (OperationCanceledException)
            {
                task.Status = DownloadStatus.Failed;
                task.ErrorMessage = "下载已取消";
                if (File.Exists(savePath))
                {
                    File.Delete(savePath);
                }
            }
            catch (Exception ex)
            {
                task.Status = DownloadStatus.Failed;
                task.ErrorMessage = ex.Message;
                DownloadFailed?.Invoke(this, task);
            }

            return task;
        }

        public async Task<DownloadTask> DownloadImageAsync(string url, string savePath, IProgress<double> progress, CancellationToken cancellationToken = default)
        {
            var task = new DownloadTask
            {
                Url = url,
                SavePath = savePath,
                Type = MediaType.Image,
                Status = DownloadStatus.Pending
            };

            try
            {
                task.Status = DownloadStatus.Downloading;
                await EnsureDirectoryExistsAsync(Path.GetDirectoryName(savePath) ?? DefaultDownloadPath);

                using var response = await _httpClient.GetAsync(url, HttpCompletionOption.ResponseHeadersRead, cancellationToken);
                response.EnsureSuccessStatusCode();

                task.TotalBytes = response.Content.Headers.ContentLength ?? 0;

                await using var contentStream = await response.Content.ReadAsStreamAsync(cancellationToken);
                await using var fileStream = new FileStream(savePath, FileMode.Create, FileAccess.Write, FileShare.None, 8192, true);

                var buffer = new byte[8192];
                long totalBytesRead = 0;
                int bytesRead;

                while ((bytesRead = await contentStream.ReadAsync(buffer, cancellationToken)) > 0)
                {
                    await fileStream.WriteAsync(buffer.AsMemory(0, bytesRead), cancellationToken);
                    totalBytesRead += bytesRead;

                    if (task.TotalBytes > 0)
                    {
                        progress.Report((double)totalBytesRead / task.TotalBytes * 100);
                    }

                    task.DownloadedBytes = totalBytesRead;
                    task.Progress = task.TotalBytes > 0 ? (double)totalBytesRead / task.TotalBytes * 100 : 0;
                }

                task.Status = DownloadStatus.Completed;
                task.CompletedAt = DateTime.Now;
                DownloadCompleted?.Invoke(this, task);
            }
            catch (OperationCanceledException)
            {
                task.Status = DownloadStatus.Failed;
                task.ErrorMessage = "下载已取消";
                if (File.Exists(savePath))
                {
                    File.Delete(savePath);
                }
            }
            catch (Exception ex)
            {
                task.Status = DownloadStatus.Failed;
                task.ErrorMessage = ex.Message;
                DownloadFailed?.Invoke(this, task);
            }

            return task;
        }
    }
}