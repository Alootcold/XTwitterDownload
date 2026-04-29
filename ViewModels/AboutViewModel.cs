using CommunityToolkit.Mvvm.ComponentModel;

namespace XTwitterDownload.ViewModels
{
    public partial class AboutViewModel : ObservableObject
    {
        [ObservableProperty]
        private string _appName = "XTwitterDownload";

        [ObservableProperty]
        private string _version = "1.0.0";

        [ObservableProperty]
        private string _description = "一款用于下载 X/Twitter 视频和图片的应用程序";

        [ObservableProperty]
        private string _author = string.Empty;

        public AboutViewModel()
        {
            var ver = Windows.ApplicationModel.Package.Current.Id.Version;
            Version = $"{ver.Major}.{ver.Minor}.{ver.Build}";
        }
    }
}