using System;
using System.Threading.Tasks;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.Web.WebView2.Core;

namespace XTwitterDownload.Views
{
    public sealed partial class LoginWindow : Window
    {
        private TaskCompletionSource<string>? _loginTcs;

        public string? AccessToken { get; private set; }
        public string? RefreshToken { get; private set; }
        public bool IsLoggedIn { get; private set; }

        public LoginWindow()
        {
            this.InitializeComponent();
            this.Title = "登录 X/Twitter";
            CancelButton.Click += CancelButton_Click;
            InitializeWebView();
        }

        private async void InitializeWebView()
        {
            try
            {
                LoadingPanel.Visibility = Visibility.Visible;
                ErrorPanel.Visibility = Visibility.Collapsed;
                OAuthWebView.Visibility = Visibility.Collapsed;

                await OAuthWebView.EnsureCoreWebView2Async();
                
                // 禁用一些可能导致加载问题的设置
                OAuthWebView.CoreWebView2.Settings.IsScriptEnabled = true;
                OAuthWebView.CoreWebView2.Settings.AreDefaultScriptDialogsEnabled = true;
                OAuthWebView.CoreWebView2.Settings.IsWebMessageEnabled = true;

                OAuthWebView.CoreWebView2.NavigationStarting += CoreWebView2_NavigationStarting;
                OAuthWebView.CoreWebView2.NavigationCompleted += CoreWebView2_NavigationCompleted;
                OAuthWebView.CoreWebView2.WebResourceRequested += CoreWebView2_WebResourceRequested;
            }
            catch (Exception ex)
            {
                ShowError($"WebView2 初始化失败: {ex.Message}");
            }
        }

        private void NavigateToOAuthLogin()
        {
            OAuthWebView.Source = new Uri("https://x.com/login");
        }

        private void CoreWebView2_NavigationStarting(object sender, CoreWebView2NavigationStartingEventArgs e)
        {
            // LoadingPanel.Visibility = Visibility.Visible;
            ErrorPanel.Visibility = Visibility.Collapsed;
            // OAuthWebView.Visibility = Visibility.Collapsed;
        }

        private void CoreWebView2_NavigationCompleted(object sender, CoreWebView2NavigationCompletedEventArgs e)
        {
            LoadingPanel.Visibility = Visibility.Collapsed;

            if (!e.IsSuccess)
            {
                ShowError($"页面加载失败，错误码: {e.WebErrorStatus}");
                return;
            }

            OAuthWebView.Visibility = Visibility.Visible;

            // 如果导航到了 home 页面，说明登录成功
            if (OAuthWebView.Source.ToString().StartsWith("https://x.com/home", StringComparison.OrdinalIgnoreCase) ||
                OAuthWebView.Source.ToString().StartsWith("https://twitter.com/home", StringComparison.OrdinalIgnoreCase))
            {
                IsLoggedIn = true;
                _loginTcs?.SetResult("success");
                this.Close();
            }
        }

        private void CoreWebView2_WebResourceRequested(object sender, CoreWebView2WebResourceRequestedEventArgs e)
        {
        }

        private async Task<string> WaitForLoginAsync()
        {
            _loginTcs = new TaskCompletionSource<string>();
            return await _loginTcs.Task;
        }

        public async Task<bool> ShowLoginDialogAsync(Window? parent)
        {
            this.Activate();
            await WaitForLoginAsync();
            return IsLoggedIn;
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            IsLoggedIn = false;
            _loginTcs?.SetResult(string.Empty);
            this.Close();
        }

        private void ShowError(string message)
        {
            LoadingPanel.Visibility = Visibility.Collapsed;
            OAuthWebView.Visibility = Visibility.Collapsed;
            ErrorPanel.Visibility = Visibility.Visible;
            ErrorText.Text = message;
        }
    }
}