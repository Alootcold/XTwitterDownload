using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using Windows.Security.Credentials;

namespace XTwitterDownload.Services
{
    public class AuthService : IAuthService
    {
        private readonly HttpClient _httpClient;
        private readonly string _credentialTarget = "XTwitterDownload";

        private string? _accessToken;
        private string? _refreshToken;

        public bool IsLoggedIn => !string.IsNullOrEmpty(_accessToken);
        public string? AccessToken => _accessToken;
        public string? RefreshToken => _refreshToken;

        public event EventHandler<bool>? LoginStateChanged;

        public AuthService()
        {
            _httpClient = new HttpClient();
            _httpClient.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36");
            LoadTokensFromCredential();
        }

        public async Task<bool> LoginAsync()
        {
            try
            {
                var callbackUri = "x-twitter-download://oauth/callback";
                var authUrl = $"https://twitter.com/i/oauth2/authorize?response_type=code&client_id=YOUR_CLIENT_ID&redirect_uri={Uri.EscapeDataString(callbackUri)}&scope=tweet.read%20users.read%20media.read&code_challenge=challenge&code_challenge_method=S256";

                var uri = new Uri(authUrl);
                var success = await Windows.System.Launcher.LaunchUriAsync(uri);

                if (!success)
                    return false;

                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> LoginWithCodeAsync(string code)
        {
            try
            {
                // 对于免 OAuth 的 WebView2 共享 Cookie 方案，
                // 我们只需直接标记为登录成功，并保存一个 mock token 即可。
                _accessToken = "mock_access_token_" + Guid.NewGuid().ToString("N");
                _refreshToken = "mock_refresh_token_" + Guid.NewGuid().ToString("N");
                
                SaveTokensToCredential();
                LoginStateChanged?.Invoke(this, true);
                
                return true;
            }
            catch
            {
                return false;
            }
        }

        public void LogoutAsync()
        {
            _accessToken = null;
            _refreshToken = null;
            DeleteCredential();
            LoginStateChanged?.Invoke(this, false);
        }

        public string? GetAccessToken()
        {
            return _accessToken;
        }

        public async Task RefreshAccessTokenAsync()
        {
            if (string.IsNullOrEmpty(_refreshToken))
                return;

            try
            {
                var tokenUrl = "https://api.twitter.com/2/oauth2/token";
                var content = new FormUrlEncodedContent(new[]
                {
                    new KeyValuePair<string, string>("grant_type", "refresh_token"),
                    new KeyValuePair<string, string>("refresh_token", _refreshToken),
                    new KeyValuePair<string, string>("client_id", "YOUR_CLIENT_ID")
                });

                var response = await _httpClient.PostAsync(tokenUrl, content);
                if (!response.IsSuccessStatusCode)
                    return;

                var json = await response.Content.ReadAsStringAsync();
                using var doc = JsonDocument.Parse(json);

                if (doc.RootElement.TryGetProperty("access_token", out var accessToken))
                {
                    _accessToken = accessToken.GetString();
                    if (doc.RootElement.TryGetProperty("refresh_token", out var refreshToken))
                    {
                        _refreshToken = refreshToken.GetString();
                    }
                    SaveTokensToCredential();
                }
            }
            catch
            {
            }
        }

        private void SaveTokensToCredential()
        {
            try
            {
                var vault = new PasswordVault();
                vault.Add(new PasswordCredential(_credentialTarget, "access_token", _accessToken ?? string.Empty));
                vault.Add(new PasswordCredential(_credentialTarget, "refresh_token", _refreshToken ?? string.Empty));
            }
            catch
            {
            }
        }

        private void LoadTokensFromCredential()
        {
            try
            {
                var vault = new PasswordVault();
                var accessToken = vault.Retrieve(_credentialTarget, "access_token");
                _accessToken = accessToken?.Password;
                var refreshToken = vault.Retrieve(_credentialTarget, "refresh_token");
                _refreshToken = refreshToken?.Password;
            }
            catch
            {
                _accessToken = null;
                _refreshToken = null;
            }
        }

        private void DeleteCredential()
        {
            try
            {
                var vault = new PasswordVault();
                try { vault.Remove(vault.Retrieve(_credentialTarget, "access_token")); } catch { }
                try { vault.Remove(vault.Retrieve(_credentialTarget, "refresh_token")); } catch { }
            }
            catch
            {
            }
        }
    }
}