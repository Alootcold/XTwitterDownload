using System;
using Microsoft.UI;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Data;
using XTwitterDownload.Models;

namespace XTwitterDownload.Helpers.Converters;

public class DownloadStatusToColorConverter : IValueConverter
{
    private static readonly SolidColorBrush PendingBrush = new SolidColorBrush(Colors.Gray);
    private static readonly SolidColorBrush DownloadingBrush = new SolidColorBrush(Colors.DodgerBlue);
    private static readonly SolidColorBrush CompletedBrush = new SolidColorBrush(Colors.LimeGreen);
    private static readonly SolidColorBrush FailedBrush = new SolidColorBrush(Colors.Red);

    public object Convert(object value, Type targetType, object parameter, string language)
    {
        if (value is DownloadStatus status)
        {
            return status switch
            {
                DownloadStatus.Pending => PendingBrush,
                DownloadStatus.Downloading => DownloadingBrush,
                DownloadStatus.Completed => CompletedBrush,
                DownloadStatus.Failed => FailedBrush,
                _ => PendingBrush
            };
        }
        return PendingBrush;
    }

    public object ConvertBack(object value, Type targetType, object parameter, string language)
    {
        throw new NotImplementedException();
    }
}