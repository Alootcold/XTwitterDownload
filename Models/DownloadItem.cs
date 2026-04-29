using System;
using CommunityToolkit.Mvvm.ComponentModel;

namespace XTwitterDownload.Models;

public enum MediaType
{
    Video,
    Image
}

public enum DownloadStatus
{
    Pending,
    Downloading,
    Completed,
    Failed,
    Cancelled
}

public partial class DownloadItem : ObservableObject
{
    [ObservableProperty]
    private string _id = string.Empty;

    [ObservableProperty]
    private string _postId = string.Empty;

    [ObservableProperty]
    private string _title = string.Empty;

    [ObservableProperty]
    private string _author = string.Empty;

    [ObservableProperty]
    private string _filePath = string.Empty;

    [ObservableProperty]
    private string _downloadUrl = string.Empty;

    [ObservableProperty]
    private MediaType _mediaType;

    [ObservableProperty]
    private DownloadStatus _status;

    [ObservableProperty]
    private double _progress;

    [ObservableProperty]
    private DateTime _createdAt;

    [ObservableProperty]
    private DateTime? _completedAt;
}
