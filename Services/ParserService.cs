using System;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web;
using XTwitterDownload.Models;

namespace XTwitterDownload.Services
{
    public class ParserService : IParserService
    {
        private readonly HttpClient _httpClient;
        private readonly IAuthService _authService;

        private static readonly Regex TwitterStatusRegex = new(
            @"twitter\.com|x\.com/\w+/status/(\d+)",
            RegexOptions.IgnoreCase | RegexOptions.Compiled);

        public ParserService(IAuthService authService)
        {
            _httpClient = new HttpClient();
            _httpClient.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36");
            _authService = authService;
        }

        public bool IsValidTwitterUrl(string url)
        {
            if (string.IsNullOrWhiteSpace(url))
                return false;

            return TwitterStatusRegex.IsMatch(url);
        }

        public async Task<PostInfo?> ParsePostAsync(string url)
        {
            if (!IsValidTwitterUrl(url))
                return null;

            var match = TwitterStatusRegex.Match(url);
            if (!match.Success)
                return null;

            var postId = match.Groups[1].Value;

            try
            {
                var apiUrl = $"https://api.twitter.com/2/tweets/{postId}?expansions=author_id,attachments.media_keys&user.fields=name,username,profile_image_url&media.fields=url,variants";

                using var request = new HttpRequestMessage(HttpMethod.Get, apiUrl);
                if (_authService.IsLoggedIn)
                {
                    request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", _authService.GetAccessToken());
                }

                var response = await _httpClient.SendAsync(request);
                response.EnsureSuccessStatusCode();

                var json = await response.Content.ReadAsStringAsync();

                return ParseJsonResponse(json, postId);
            }
            catch
            {
                return await ParseHtmlAsync(url, postId);
            }
        }

        private async Task<PostInfo?> ParseHtmlAsync(string url, string postId)
        {
            try
            {
                using var response = await _httpClient.GetAsync(url);
                response.EnsureSuccessStatusCode();

                var html = await response.Content.ReadAsStringAsync();

                var postInfo = new PostInfo
                {
                    PostId = postId
                };

                var authorMatch = Regex.Match(html, @"data-testid=""User-Name"".*?<span[^>]*>([^<]+)</span>", RegexOptions.Singleline);
                if (authorMatch.Success)
                {
                    postInfo.AuthorName = HttpUtility.HtmlDecode(authorMatch.Groups[1].Value.Trim());
                }

                var contentMatch = Regex.Match(html, @"data-testid=""tweetText"".*?<span[^>]*>([^<]+)</span>", RegexOptions.Singleline);
                if (contentMatch.Success)
                {
                    postInfo.Content = HttpUtility.HtmlDecode(contentMatch.Groups[1].Value.Trim());
                }

                var videoMatches = Regex.Matches(html, @"video_url"":""([^""]+)""");
                foreach (Match m in videoMatches)
                {
                    postInfo.Videos.Add(new VideoInfo { Url = m.Groups[1].Value });
                }

                var imageMatches = Regex.Matches(html, @"pic\.twitter\.com\\/([^""]+)""");
                foreach (Match m in imageMatches)
                {
                    postInfo.ImageUrls.Add($"https://pic.twitter.com/{m.Groups[1].Value}");
                }

                return postInfo;
            }
            catch
            {
                return null;
            }
        }

        private PostInfo? ParseJsonResponse(string json, string postId)
        {
            try
            {
                using var doc = System.Text.Json.JsonDocument.Parse(json);
                var root = doc.RootElement;

                var postInfo = new PostInfo { PostId = postId };

                if (root.TryGetProperty("data", out var data))
                {
                    if (data.TryGetProperty("text", out var text))
                        postInfo.Content = text.GetString() ?? string.Empty;

                    if (data.TryGetProperty("author_id", out var authorId))
                        postInfo.AuthorUsername = authorId.GetString() ?? string.Empty;

                    if (data.TryGetProperty("created_at", out var createdAt))
                    {
                        if (DateTime.TryParse(createdAt.GetString(), out var dt))
                            postInfo.PostedAt = dt;
                    }

                    if (data.TryGetProperty("public_metrics", out var metrics))
                    {
                        if (metrics.TryGetProperty("like_count", out var likes))
                            postInfo.LikeCount = likes.GetInt32();
                        if (metrics.TryGetProperty("retweet_count", out var retweets))
                            postInfo.RetweetCount = retweets.GetInt32();
                        if (metrics.TryGetProperty("reply_count", out var replies))
                            postInfo.ReplyCount = replies.GetInt32();
                    }
                }

                return postInfo;
            }
            catch
            {
                return null;
            }
        }
    }
}
