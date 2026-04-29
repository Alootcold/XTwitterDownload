using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.Web.WebView2.Core;
using XTwitterDownload.Models;
using XTwitterDownload.Services;
using XTwitterDownload.Views;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web;

namespace XTwitterDownload.Views.Pages
{
    public sealed partial class HomePage : Page
    {
        private readonly LocalizationService _localization = LocalizationService.Instance;
        private PostInfo? _currentPost;
        private bool _isParsing;
        private bool _webViewInitialized;
        private string? _avatarUrl;

        public HomePage()
        {
            this.InitializeComponent();
            _isParsing = false;
            _webViewInitialized = false;
            
            // Check global login state
            if (App.Services.GetService(typeof(IAuthService)) is IAuthService authService && authService.IsLoggedIn)
            {
                LoginButton.Content = _localization.GetString("HomePage_LoginButton_LoggedIn");
                LoginButton.IsEnabled = false;
                LogoutButton.Visibility = Visibility.Visible;
            }
            
            UpdateUIText();
            _localization.LanguageChanged += OnLanguageChanged;
        }

        private void OnLanguageChanged(object? sender, EventArgs e)
        {
            UpdateUIText();
        }

        private void UpdateUIText()
        {
            TitleText.Text = _localization.GetString("HomePage_Title");
            UrlLabel.Text = _localization.GetString("HomePage_URLLabel");
            ParseButton.Content = _localization.GetString("HomePage_ParseButton");
            PostDetailLabel.Text = _localization.GetString("HomePage_PostDetailLabel");
            DownloadButton.Content = _localization.GetString("HomePage_DownloadButton");
            WebViewLoadingText.Text = _localization.GetString("HomePage_Loading");
            
            if (LoginButton.IsEnabled)
            {
                LoginButton.Content = _localization.GetString("HomePage_LoginButton");
            }
            else
            {
                LoginButton.Content = _localization.GetString("HomePage_LoginButton_LoggedIn");
            }
            LogoutButton.Content = _localization.GetString("HomePage_LogoutButton");
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            var loginWindow = new LoginWindow();
            loginWindow.Closed += (s, args) =>
            {
                if (loginWindow.IsLoggedIn)
                {
                    LoginButton.Content = _localization.GetString("HomePage_LoginButton_LoggedIn");
                    LoginButton.IsEnabled = false;
                    LogoutButton.Visibility = Visibility.Visible;
                    
                    if (App.Services.GetService(typeof(IAuthService)) is IAuthService authService)
                    {
                        // 触发全局登录状态更新
                        _ = authService.LoginWithCodeAsync("mock_code");
                    }
                }
            };
            loginWindow.Activate();
        }

        private async void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                await InitializeWebViewAsync();
                if (_webViewInitialized && ParserWebView.CoreWebView2 != null)
                {
                    // 清除 WebView2 所有的 Cookie 和数据
                    ParserWebView.CoreWebView2.CookieManager.DeleteAllCookies();
                    await ParserWebView.CoreWebView2.Profile.ClearBrowsingDataAsync();
                    
                    LoginButton.Content = _localization.GetString("HomePage_LoginButton");
                    LoginButton.IsEnabled = true;
                    LogoutButton.Visibility = Visibility.Collapsed;
                    
                    if (App.Services.GetService(typeof(IAuthService)) is IAuthService authService)
                    {
                        authService.LogoutAsync();
                    }
                    
                    ShowSuccess("已成功退出登录");
                }
            }
            catch (Exception ex)
            {
                ShowError($"退出登录失败: {ex.Message}");
            }
        }

        private async void ParseButton_Click(object sender, RoutedEventArgs e)
        {
            if (_isParsing)
                return;

            var url = UrlInputBox.Text?.Trim();
            if (string.IsNullOrEmpty(url))
            {
                ShowError("请输入帖子链接");
                return;
            }

            if (!IsValidTwitterUrl(url))
            {
                ShowError("请输入有效的X/Twitter链接");
                return;
            }

            _isParsing = true;
            ParseButton.Visibility = Visibility.Collapsed;
            CancelParseButton.Visibility = Visibility.Visible;
            WebViewPanel.Visibility = Visibility.Visible;
            WebViewLoadingPanel.Visibility = Visibility.Visible;
            WebViewLoadingText.Text = _localization.GetString("HomePage_Loading");
            PostAuthorText.Text = _localization.GetString("HomePage_Parsing");
            PostUsernameText.Text = "";
            PostContentText.Text = "";
            PostTimeText.Text = "";
            MediaCountText.Visibility = Visibility.Collapsed;
            MediaPreviewControl.Visibility = Visibility.Collapsed;
            DownloadButton.IsEnabled = false;
            AvatarImage.Source = null;

            // 首先尝试使用 vxtwitter 的 API 进行无感极速解析
            if (await TryParseWithApiAsync(url))
            {
                // API解析成功，直接返回，不需要加载网页
                WebViewPanel.Visibility = Visibility.Collapsed;
                _isParsing = false;
                ResetButtons();
                return;
            }

            await InitializeWebViewAsync();
            if (!_webViewInitialized || ParserWebView.CoreWebView2 == null)
            {
                _isParsing = false;
                ResetButtons();
                return;
            }
            ParserWebView.CoreWebView2.Navigate(url);
        }

        private async Task<bool> TryParseWithApiAsync(string url)
        {
            try
            {
                var match = System.Text.RegularExpressions.Regex.Match(url, @"status/(\d+)");
                if (!match.Success) return false;
                
                string statusId = match.Groups[1].Value;
                var userMatch = System.Text.RegularExpressions.Regex.Match(url, @"(?:x|twitter)\.com/([^/]+)/status");
                string username = userMatch.Success ? userMatch.Groups[1].Value : "i";
                
                var apiUrl = $"https://api.vxtwitter.com/{username}/status/{statusId}";
                using var client = new System.Net.Http.HttpClient();
                client.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0");
                client.Timeout = TimeSpan.FromSeconds(10);
                
                var response = await client.GetStringAsync(apiUrl);
                using var document = System.Text.Json.JsonDocument.Parse(response);
                var root = document.RootElement;
                
                var result = new System.Text.Json.Nodes.JsonObject();
                var postInfo = new PostInfo
                {
                    PostId = statusId,
                    AuthorName = root.TryGetProperty("user_name", out var n) ? n.GetString() ?? "" : "",
                    AuthorUsername = root.TryGetProperty("user_screen_name", out var sn) ? sn.GetString() ?? "" : "",
                    Content = root.TryGetProperty("text", out var t) ? t.GetString() ?? "" : ""
                };
                
                if (root.TryGetProperty("date_epoch", out var de) && de.TryGetInt64(out var epoch))
                {
                    postInfo.PostedAt = DateTimeOffset.FromUnixTimeSeconds(epoch).LocalDateTime;
                }
                
                _avatarUrl = root.TryGetProperty("user_profile_image_url", out var ai) ? ai.GetString() ?? "" : "";
                postInfo.AuthorAvatarUrl = _avatarUrl;

                if (root.TryGetProperty("media_extended", out var mediaArr) && mediaArr.ValueKind == System.Text.Json.JsonValueKind.Array)
                {
                    foreach (var media in mediaArr.EnumerateArray())
                    {
                        var type = media.TryGetProperty("type", out var mt) ? mt.GetString() : "";
                        var mUrl = media.TryGetProperty("url", out var mu) ? mu.GetString() : "";
                        var mThumb = media.TryGetProperty("thumbnail_url", out var mth) ? mth.GetString() : "";
                        
                        if (type == "video" || type == "gif")
                        {
                            if (!string.IsNullOrEmpty(mUrl)) postInfo.Videos.Add(new VideoInfo { Url = mUrl });
                            if (!string.IsNullOrEmpty(mThumb)) postInfo.ImageUrls.Add(mThumb);
                        }
                        else if (type == "image")
                        {
                            if (!string.IsNullOrEmpty(mUrl)) postInfo.ImageUrls.Add(mUrl);
                        }
                    }
                }
                
                if (postInfo.Videos.Count > 0 || postInfo.ImageUrls.Count > 0 || !string.IsNullOrEmpty(postInfo.Content))
                {
                    _currentPost = postInfo;
                    UpdatePostUI();
                    return true;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"API Parse Failed: {ex.Message}");
            }
            return false;
        }

        private void UpdatePostUI()
        {
            if (_currentPost != null && (!string.IsNullOrEmpty(_currentPost.Content) ||
                !string.IsNullOrEmpty(_currentPost.AuthorUsername) ||
                !string.IsNullOrEmpty(_currentPost.AuthorName) ||
                _currentPost.Videos.Count > 0 || _currentPost.ImageUrls.Count > 0))
            {
                PostAuthorText.Text = !string.IsNullOrEmpty(_currentPost.AuthorName)
                    ? _currentPost.AuthorName
                    : "未知作者";

                PostUsernameText.Text = !string.IsNullOrEmpty(_currentPost.AuthorUsername)
                    ? $"@{_currentPost.AuthorUsername}"
                    : "";

                PostContentText.Text = !string.IsNullOrEmpty(_currentPost.Content)
                    ? _currentPost.Content
                    : "无内容";

                if (_currentPost.PostedAt != default)
                {
                    PostTimeText.Text = _currentPost.PostedAt.ToString("yyyy-MM-dd HH:mm:ss");
                }

                if (!string.IsNullOrEmpty(_avatarUrl))
                {
                    try
                    {
                        AvatarImage.Source = new Microsoft.UI.Xaml.Media.Imaging.BitmapImage(new Uri(_avatarUrl));
                    }
                    catch { }
                }

                var videoCount = _currentPost.Videos.Count;
                var imageCount = _currentPost.ImageUrls.Count;

                if (videoCount > 0 && imageCount > 0)
                {
                    MediaCountText.Text = string.Format(_localization.GetString("HomePage_DiscoveredBoth"), videoCount, imageCount);
                    MediaCountText.Visibility = Visibility.Visible;
                }
                else if (videoCount > 0)
                {
                    MediaCountText.Text = string.Format(_localization.GetString("HomePage_DiscoveredVideos"), videoCount);
                    MediaCountText.Visibility = Visibility.Visible;
                }
                else if (imageCount > 0)
                {
                    MediaCountText.Text = string.Format(_localization.GetString("HomePage_DiscoveredImages"), imageCount);
                    MediaCountText.Visibility = Visibility.Visible;
                }

                if (imageCount > 0)
                {
                    MediaPreviewControl.ItemsSource = _currentPost.ImageUrls;
                    MediaPreviewControl.Visibility = Visibility.Visible;
                }

                DownloadButton.IsEnabled = true;
            }
        }

        private async Task InitializeWebViewAsync()
        {
            if (_webViewInitialized)
                return;

            try
            {
                await ParserWebView.EnsureCoreWebView2Async();
                if (ParserWebView.CoreWebView2 == null)
                {
                    ShowError("WebView2 初始化失败: CoreWebView2 为空");
                    _isParsing = false;
                    ResetButtons();
                    return;
                }
                ParserWebView.CoreWebView2.Settings.AreDefaultContextMenusEnabled = false;
                ParserWebView.CoreWebView2.Settings.AreDevToolsEnabled = false;
                ParserWebView.CoreWebView2.Settings.IsZoomControlEnabled = false;
                ParserWebView.CoreWebView2.NavigationStarting += CoreWebView2_NavigationStarting;
                ParserWebView.CoreWebView2.NavigationCompleted += CoreWebView2_NavigationCompleted;
                _webViewInitialized = true;
            }
            catch (Exception ex)
            {
                ShowError($"WebView2 初始化失败: {ex.Message}");
                _isParsing = false;
                ResetButtons();
            }
        }

        private void CoreWebView2_NavigationStarting(object sender, CoreWebView2NavigationStartingEventArgs e)
        {
            WebViewLoadingPanel.Visibility = Visibility.Visible;
            WebViewLoadingText.Text = _localization.GetString("HomePage_Loading");
        }

        private async void CoreWebView2_NavigationCompleted(object sender, CoreWebView2NavigationCompletedEventArgs e)
        {
            WebViewLoadingPanel.Visibility = Visibility.Collapsed;

            if (!e.IsSuccess)
            {
                ShowError("页面加载失败，请检查网络连接。");
                _isParsing = false;
                ResetButtons();
                return;
            }

            WebViewLoadingText.Text = _localization.GetString("HomePage_Extracting");
            WebViewLoadingPanel.Visibility = Visibility.Visible;

            await Task.Delay(3000);
            await ParsePageContentAsync();
        }

        private async Task ParsePageContentAsync()
        {
            try
            {
                var result = await ParserWebView.ExecuteScriptAsync(@"
                    (function() {
                        try {
                            var result = {
                                url: window.location.href,
                                title: document.title,
                                author: '',
                                username: '',
                                authorAvatarUrl: '',
                                content: '',
                                time: '',
                                videos: [],
                                images: []
                            };

                            var metaTags = document.querySelectorAll('meta[property^=""og:""]');
                            for (var i = 0; i < metaTags.length; i++) {
                                var tag = metaTags[i];
                                var property = tag.getAttribute('property');
                                var content = tag.getAttribute('content');
                                if (property === 'og:title' && content) {
                                    var titleContent = content;
                                    var atIndex = titleContent.indexOf('@');
                                    if (atIndex > 0) {
                                        var endIndex = titleContent.indexOf(' ', atIndex);
                                        if (endIndex === -1) endIndex = titleContent.length;
                                        result.username = titleContent.substring(atIndex + 1, endIndex);
                                    }
                                    var postedIndex = titleContent.indexOf(' posted');
                                    if (postedIndex > 0) {
                                        result.author = titleContent.substring(0, postedIndex);
                                    }
                                }
                                if (property === 'og:description' && content) result.content = content;
                                if (property === 'og:image' && content && content.indexOf('pbs.twimg.com') > -1) {
                                    result.images.push(content);
                                }
                            }

                            var timeEl = document.querySelector('time[datetime]');
                            if (timeEl) result.time = timeEl.getAttribute('datetime') || '';

                            var articleEl = document.querySelector('article');
                            if (articleEl) {
                                var contentEl = articleEl.querySelector('[data-testid=""tweetText""]');
                                if (contentEl) result.content = contentEl.textContent || '';

                                var nameEl = articleEl.querySelector('[data-testid=""User-Name""]');
                                if (nameEl) {
                                    var spans = nameEl.querySelectorAll('span');
                                    for (var j = 0; j < spans.length; j++) {
                                        var text = spans[j].textContent || '';
                                        if (text.length > 1 && text.indexOf('@') !== 0) {
                                            result.author = text;
                                            break;
                                        }
                                    }
                                    var links = nameEl.querySelectorAll('a');
                                    for (var k = 0; k < links.length; k++) {
                                        var href = links[k].getAttribute('href') || '';
                                        var match = href.match(/\/(\w+)\/?$/);
                                        if (match && match[1] && result.username === '') {
                                            result.username = match[1];
                                        }
                                    }
                                }
                                
                                var authorImg = articleEl.querySelector('img[src*=""profile_images""]');
                    if (authorImg && authorImg.src) {
                        result.authorAvatarUrl = authorImg.src.split('?')[0];
                    }
                                
                                // 查找文章内部直接渲染的视频元素
                                var articleVideos = articleEl.querySelectorAll('video');
                                for (var av = 0; av < articleVideos.length; av++) {
                                    var avSrc = articleVideos[av].src || '';
                                    if (avSrc && result.videos.indexOf(avSrc) === -1 && !avSrc.startsWith('blob:')) {
                                        result.videos.push(avSrc);
                                    }
                                }
                            }

                            var imgs = document.querySelectorAll('img[src*=""pbs.twimg.com""]');
                for (var m = 0; m < imgs.length; m++) {
                    var src = imgs[m].src || '';
                    if (src.indexOf('profile_images') > -1 && result.authorAvatarUrl === '') {
                        result.authorAvatarUrl = src.split('?')[0];
                    }
                                if (src.indexOf('profile') === -1 && src.indexOf('emoji') === -1 && (src.indexOf('media') > -1 || src.indexOf('tweet_video_thumb') > -1)) {
                                    var cleanSrc = src.split('?')[0];
                                    var fileName = cleanSrc.split('/').pop() || '';
                                    if (fileName.indexOf('.') === -1) {
                                        cleanSrc += '.jpg';
                                    }
                                    if (result.images.indexOf(cleanSrc) === -1) {
                                        result.images.push(cleanSrc);
                                    }
                                }
                            }

                            var videos = document.querySelectorAll('video');
                            for (var n = 0; n < videos.length; n++) {
                                var vSrc = videos[n].src || '';
                                if (vSrc && result.videos.indexOf(vSrc) === -1 && !vSrc.startsWith('blob:')) {
                                    result.videos.push(vSrc);
                                }
                            }
                            
                            // If video source is not in 'src' attribute, try to find it in <source> tags
                            if (result.videos.length === 0) {
                                var sources = document.querySelectorAll('video source');
                                for (var p = 0; p < sources.length; p++) {
                                    var sSrc = sources[p].src || '';
                                    if (sSrc && result.videos.indexOf(sSrc) === -1 && !sSrc.startsWith('blob:')) {
                                        result.videos.push(sSrc);
                                    }
                                }
                            }
                            
                            // 尝试寻找带有 m3u8 或 mp4 链接的元素作为后备（Twitter 经常将视频链接放在特殊的 script 块或 data-testid 中）
                                if (result.videos.length === 0) {
                                    var scripts = document.querySelectorAll('script');
                                    for (var q = 0; q < scripts.length; q++) {
                                        var text = scripts[q].innerText || '';
                                        // 只匹配特定域名下，且不包含 m3u8 或多余参数的纯净 mp4 链接
                                        var matches = text.match(/https:\/\/video\.twimg\.com\/[^""'\s]+\.mp4(?=[""'\s])/g);
                                        if (!matches || matches.length === 0) {
                                            // 兼容匹配推特各种动态下发、嵌入或转发视频中的 mp4
                                            matches = text.match(/https:\/\/[^""'\s]+\.mp4(?=[""'\s])/g);
                                        }
                                        
                                        // 全局过滤无关推荐视频（过滤推荐信息流中的其他作者视频）
                                        // 真正的当前视频一般存在于 tweet_video 或 ext_tw_video 或 amplify_video 目录下
                                        if (matches) {
                                            matches = matches.filter(function(m) {
                                                return m.indexOf('tweet_video') > -1 || m.indexOf('ext_tw_video') > -1 || m.indexOf('amplify_video') > -1;
                                            });
                                        }
                                        if (matches) {
                                            for (var r = 0; r < matches.length; r++) {
                                                var m = matches[r].replace(/\\/g, '');
                                                
                                                // 进行去重过滤：很多时候不同的分辨率视频是同一个视频的变体，我们可以简单粗暴地去重，
                                                // 或者只保留最高质量的，这里为了简单起见，只要能解析到有效 mp4 就足够，避免重复。
                                                // 这里我们确保视频链接里不包含不需要的转义字符，并做去重。
                                                var isDuplicate = false;
                                                for (var v = 0; v < result.videos.length; v++) {
                                                    // 通过判断基础路径去重，避免同一视频的多个分辨率版本被当作多个视频
                                                    var parts1 = m.split('?')[0].split('/');
                                                    var parts2 = result.videos[v].split('?')[0].split('/');
                                                    if (parts1.length >= 6 && parts2.length >= 6) {
                                                        // 对于视频，/ext_tw_video/123456/pu/vid/avc1/xxx.mp4
                                                        // 只要包含相同的视频ID部分即可认为重复
                                                        var base1 = parts1.slice(0, 6).join('/');
                                                        var base2 = parts2.slice(0, 6).join('/');
                                                        if (base1 === base2) {
                                                            isDuplicate = true;
                                                            break;
                                                        }
                                                    } else if (m.split('?')[0] === result.videos[v].split('?')[0]) {
                                                        isDuplicate = true;
                                                        break;
                                                    }
                                                }
                                                
                                                if (!isDuplicate && result.videos.indexOf(m) === -1) {
                                                    result.videos.push(m);
                                                }
                                            }
                                        }
                                    }
                                }
                                
                                // 查找视频封面预览图 (poster)
                                var videoPoster = document.querySelector('video');
                                if (videoPoster && videoPoster.poster) {
                                    var posterUrl = videoPoster.poster;
                                    if (result.images.indexOf(posterUrl) === -1) {
                                        result.images.unshift(posterUrl);
                                    }
                                } else {
                                    // 备用：从脚本或元数据里找可能存在的封面缩略图
                                    var thumbMatches = document.body.innerHTML.match(/https:\/\/pbs\.twimg\.com\/[^""'\s]+(?:tweet_video_thumb|ext_tw_video_thumb)[^""'\s]*\.jpg/g);
                                    if (thumbMatches && thumbMatches.length > 0) {
                                        var t = thumbMatches[0].replace(/\\/g, '');
                                        if (result.images.indexOf(t) === -1) {
                                            result.images.unshift(t);
                                        }
                                    }
                                }

                            return JSON.stringify(result);
                        } catch(e) {
                            return JSON.stringify({error: e.message || String(e)});
                        }
                    })();
                ");

                if (string.IsNullOrEmpty(result))
                {
                    System.Diagnostics.Debug.WriteLine($"DEBUG: result is null or empty");
                    ShowError("无法提取页面内容，请确保页面已完全加载。");
                    _isParsing = false;
                    ResetButtons();
                    return;
                }

                System.Diagnostics.Debug.WriteLine($"DEBUG: Raw result = {result}");

                var jsonResult = result.Trim('"').Replace("\\\"", "\"").Replace("\\\\", "\\");
                System.Diagnostics.Debug.WriteLine($"DEBUG: jsonResult = {jsonResult}");

                if (jsonResult == "null" || !jsonResult.Contains("{"))
                {
                    System.Diagnostics.Debug.WriteLine($"DEBUG: jsonResult is invalid");
                    ShowError("无法提取页面内容，请确保页面已完全加载。");
                    _isParsing = false;
                    ResetButtons();
                    return;
                }

                if (jsonResult.Contains("\"error\":"))
                {
                    System.Diagnostics.Debug.WriteLine($"DEBUG: JavaScript error: {jsonResult}");
                    ShowError("JavaScript执行出错，请重试。");
                    _isParsing = false;
                    ResetButtons();
                    return;
                }

                try
                {
                    _currentPost = ParseJsonResult(jsonResult);
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"JSON Parse Error: {ex.Message}");
                    System.Diagnostics.Debug.WriteLine($"Raw result: {result}");
                    ShowError("解析页面内容时出错。");
                    _isParsing = false;
                    ResetButtons();
                    return;
                }

                System.Diagnostics.Debug.WriteLine($"DEBUG: _currentPost is null? {_currentPost == null}");
                if (_currentPost != null)
                {
                    System.Diagnostics.Debug.WriteLine($"DEBUG: AuthorName='{_currentPost.AuthorName}', AuthorUsername='{_currentPost.AuthorUsername}', Content length={_currentPost.Content?.Length ?? 0}, Videos={_currentPost.Videos.Count}, Images={_currentPost.ImageUrls.Count}");
                }

                if (_currentPost != null && (!string.IsNullOrEmpty(_currentPost.Content) ||
                    !string.IsNullOrEmpty(_currentPost.AuthorUsername) ||
                    !string.IsNullOrEmpty(_currentPost.AuthorName) ||
                    _currentPost.Videos.Count > 0 || _currentPost.ImageUrls.Count > 0))
                {
                    System.Diagnostics.Debug.WriteLine("DEBUG: Calling UpdatePostUI()");
                    UpdatePostUI();
                    System.Diagnostics.Debug.WriteLine($"DEBUG: After UpdatePostUI - Author='{PostAuthorText.Text}', Content='{PostContentText.Text}'");
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine("DEBUG: No valid content found, calling ShowError");
                    ShowError("未能从该页面提取到有效内容。");
                }

                _isParsing = false;
                ResetButtons();
            }
            catch (Exception ex)
            {
                ShowError($"解析错误: {ex.Message}");
            }
            finally
            {
                _isParsing = false;
                ResetButtons();
            }
        }

        private PostInfo? ParseJsonResult(string json)
        {
            try
            {
                var post = new PostInfo();

                using var doc = System.Text.Json.JsonDocument.Parse(json);
                var root = doc.RootElement;

                if (root.TryGetProperty("url", out var urlProp))
                {
                    var uStr = urlProp.GetString();
                    var match = System.Text.RegularExpressions.Regex.Match(uStr ?? "", @"status/(\d+)");
                    if (match.Success)
                    {
                        post.PostId = match.Groups[1].Value;
                    }
                }

                if (root.TryGetProperty("author", out var authorProp))
                {
                    post.AuthorName = HttpUtility.HtmlDecode(authorProp.GetString() ?? "");
                }

                if (root.TryGetProperty("username", out var usernameProp))
                {
                    post.AuthorUsername = HttpUtility.HtmlDecode(usernameProp.GetString() ?? "");
                }

                if (root.TryGetProperty("authorAvatarUrl", out var avatarProp))
                {
                    _avatarUrl = avatarProp.GetString();
                    post.AuthorAvatarUrl = _avatarUrl ?? "";
                }

                if (root.TryGetProperty("content", out var contentProp))
                {
                    var content = contentProp.GetString();
                    if (!string.IsNullOrEmpty(content))
                    {
                        content = HttpUtility.HtmlDecode(content.Replace("\\n", "\n").Replace("\\r", ""));
                        post.Content = content;
                    }
                }

                if (root.TryGetProperty("time", out var timeProp))
                {
                    var timeStr = timeProp.GetString();
                    if (DateTime.TryParse(timeStr, out var dt))
                    {
                        post.PostedAt = dt;
                    }
                }

                if (root.TryGetProperty("videos", out var videosProp) && videosProp.ValueKind == System.Text.Json.JsonValueKind.Array)
                {
                    var seenVideos = new HashSet<string>();
                    foreach (var video in videosProp.EnumerateArray())
                    {
                        var videoUrl = video.GetString();
                        if (!string.IsNullOrEmpty(videoUrl) && videoUrl.StartsWith("http") && seenVideos.Add(videoUrl))
                        {
                            post.Videos.Add(new VideoInfo { Url = videoUrl });
                        }
                    }
                }

                if (root.TryGetProperty("images", out var imagesProp) && imagesProp.ValueKind == System.Text.Json.JsonValueKind.Array)
                {
                    var seen = new HashSet<string>();
                    foreach (var img in imagesProp.EnumerateArray())
                    {
                        var imgUrl = img.GetString();
                        if (!string.IsNullOrEmpty(imgUrl) && imgUrl.StartsWith("http"))
                        {
                            imgUrl = imgUrl.Split('?')[0];
                            var fileName = imgUrl.Split('/').LastOrDefault() ?? "";
                            if (!fileName.Contains(".") || (!fileName.Contains("pbs.twimg.com/media/") && !fileName.Contains("tweet_video_thumb") && !fileName.Contains("ext_tw_video_thumb")))
                            {
                                if (!fileName.Contains("."))
                                    imgUrl += ".jpg";
                            }
                            if (seen.Add(imgUrl))
                                post.ImageUrls.Add(imgUrl);
                        }
                    }
                }

                return post;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"JSON Parse Error: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"JSON content: {json}");
                return null;
            }
        }

        private void CancelParseButton_Click(object sender, RoutedEventArgs e)
        {
            _isParsing = false;
            WebViewPanel.Visibility = Visibility.Collapsed;
            ResetButtons();
            if (_currentPost != null)
            {
                PostAuthorText.Text = "";
                PostUsernameText.Text = "";
                PostContentText.Text = "";
                PostTimeText.Text = "";
                MediaPreviewControl.ItemsSource = null;
            }
        }

        private void ResetButtons()
        {
            ParseButton.Visibility = Visibility.Visible;
            CancelParseButton.Visibility = Visibility.Collapsed;
            WebViewPanel.Visibility = Visibility.Collapsed;
            WebViewLoadingPanel.Visibility = Visibility.Collapsed;
        }

        private bool IsValidTwitterUrl(string url)
        {
            if (string.IsNullOrWhiteSpace(url))
                return false;
            return url.Contains("twitter.com", StringComparison.OrdinalIgnoreCase) ||
                   url.Contains("x.com", StringComparison.OrdinalIgnoreCase);
        }

        private void ShowError(string message)
        {
            PostAuthorText.Text = message;
            PostUsernameText.Text = "";
            PostContentText.Text = "";
            PostTimeText.Text = "";
        }

        private void DownloadButton_Click(object sender, RoutedEventArgs e)
        {
            System.Diagnostics.Debug.WriteLine("DEBUG: DownloadButton_Click called");

            if (_currentPost == null)
            {
                System.Diagnostics.Debug.WriteLine("DEBUG: _currentPost is null");
                ShowError("请先解析帖子");
                return;
            }

            if (string.IsNullOrEmpty(UrlInputBox.Text))
            {
                System.Diagnostics.Debug.WriteLine("DEBUG: UrlInputBox is empty");
                ShowError("请输入帖子链接");
                return;
            }

            var thumbnail = _currentPost.ImageUrls.Count > 0 ? _currentPost.ImageUrls[0] : "";
            
            // 对于推文，可能是一张封面图和一条视频的组合。
            // 确保即使只有一张封面图，如果存在视频，类型也要正确判定为 Video。
            var task = new DownloadTask
            {
                Url = UrlInputBox.Text,
                Title = _currentPost.Content?.Length > 50
                    ? _currentPost.Content.Substring(0, 50) + "..."
                    : _currentPost.Content ?? "",
                Author = !string.IsNullOrEmpty(_currentPost.AuthorName)
                    ? $"@{_currentPost.AuthorUsername}"
                    : $"@{_currentPost.AuthorUsername}",
                Thumbnail = thumbnail,
                DownloadTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm"),
                SavePath = "",
                Type = _currentPost.Videos.Count > 0 ? MediaType.Video : MediaType.Image,
                Status = DownloadStatus.Pending,
                CreatedAt = DateTime.Now
            };

            foreach (var video in _currentPost.Videos)
            {
                task.Videos.Add(video);
            }

            foreach (var imageUrl in _currentPost.ImageUrls)
            {
                task.ImageUrls.Add(imageUrl);
            }

            System.Diagnostics.Debug.WriteLine($"DEBUG: Creating task - Type={task.Type}, Thumbnail={task.Thumbnail}, Videos={task.Videos.Count}, Images={task.ImageUrls.Count}");

            DownloadManager.Instance.AddDownload(task);
            System.Diagnostics.Debug.WriteLine("DEBUG: Download added to manager");

            ShowSuccess(_localization.GetString("HomePage_DownloadAdded"));
            System.Diagnostics.Debug.WriteLine("DEBUG: ShowSuccess called");
        }

        private void ShowSuccess(string message)
        {
            PostAuthorText.Text = message;
            PostUsernameText.Text = "";
            PostContentText.Text = "";
            PostTimeText.Text = "";
        }
    }
}