using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Threading.Tasks;

namespace XTwitterDownload.ViewModels
{
    public partial class HomeViewModel : ObservableObject
    {
        [ObservableProperty]
        private string _inputUrl = string.Empty;

        [ObservableProperty]
        private string _postAuthor = string.Empty;

        [ObservableProperty]
        private string _postContent = string.Empty;

        [ObservableProperty]
        private string _postImageUrl = string.Empty;

        [ObservableProperty]
        private string _postVideoUrl = string.Empty;

        [ObservableProperty]
        private int _downloadProgress;

        [ObservableProperty]
        private bool _isDownloading;

        [ObservableProperty]
        private bool _isParsing;

        [ObservableProperty]
        private string _statusMessage = string.Empty;

        [RelayCommand]
        private async Task ParseAsync()
        {
            if (string.IsNullOrWhiteSpace(InputUrl))
            {
                StatusMessage = "请输入 URL";
                return;
            }

            IsParsing = true;
            StatusMessage = "正在解析...";

            try
            {
                await Task.Delay(500);
                PostAuthor = "示例作者";
                PostContent = "这是一条示例推文内容";
                PostImageUrl = "";
                PostVideoUrl = "";
                StatusMessage = "解析完成";
            }
            catch (Exception ex)
            {
                StatusMessage = $"解析失败: {ex.Message}";
            }
            finally
            {
                IsParsing = false;
            }
        }

        [RelayCommand]
        private async Task DownloadAsync()
        {
            if (string.IsNullOrWhiteSpace(PostVideoUrl) && string.IsNullOrWhiteSpace(PostImageUrl))
            {
                StatusMessage = "没有可下载的内容";
                return;
            }

            IsDownloading = true;
            DownloadProgress = 0;
            StatusMessage = "正在下载...";

            try
            {
                for (int i = 0; i <= 100; i += 10)
                {
                    await Task.Delay(200);
                    DownloadProgress = i;
                }
                StatusMessage = "下载完成";
            }
            catch (Exception ex)
            {
                StatusMessage = $"下载失败: {ex.Message}";
            }
            finally
            {
                IsDownloading = false;
            }
        }
    }
}