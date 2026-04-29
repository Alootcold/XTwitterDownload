using System;
using System.Threading.Tasks;

namespace XTwitterDownload.Services
{
    public interface IAuthService
    {
        bool IsLoggedIn { get; }
        string? AccessToken { get; }
        string? RefreshToken { get; }
        Task<bool> LoginAsync();
        Task<bool> LoginWithCodeAsync(string code);
        void LogoutAsync();
        string? GetAccessToken();
        Task RefreshAccessTokenAsync();
        event EventHandler<bool>? LoginStateChanged;
    }
}
