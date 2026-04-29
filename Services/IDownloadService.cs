using System;
using System.Threading;
using System.Threading.Tasks;
using XTwitterDownload.Models;

namespace XTwitterDownload.Services
{
    public interface IDownloadService
    {
        string DefaultDownloadPath { get; }
        Task<DownloadTask> DownloadVideoAsync(string url, string savePath, IProgress<double> progress, CancellationToken cancellationToken = default);
        Task<DownloadTask> DownloadImageAsync(string url, string savePath, IProgress<double> progress, CancellationToken cancellationToken = default);
        Task<string> EnsureDirectoryExistsAsync(string path);
        event EventHandler<DownloadTask>? DownloadCompleted;
        event EventHandler<DownloadTask>? DownloadFailed;
    }
}
