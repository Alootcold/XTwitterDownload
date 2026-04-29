using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.UI.Xaml;
using System;

namespace XTwitterDownload.ViewModels
{
    public partial class LoginViewModel : ObservableObject
    {
        [ObservableProperty]
        private bool _isLoggedIn;

        [ObservableProperty]
        private bool _isLoggingIn;

        [ObservableProperty]
        private string _errorMessage = string.Empty;

        [ObservableProperty]
        private string _username = string.Empty;

        public event EventHandler? LoginRequested;
        public event EventHandler? CancelRequested;

        [RelayCommand]
        private void Login()
        {
            IsLoggingIn = true;
            ErrorMessage = string.Empty;
            LoginRequested?.Invoke(this, EventArgs.Empty);
        }

        [RelayCommand]
        private void Cancel()
        {
            CancelRequested?.Invoke(this, EventArgs.Empty);
        }

        public void SetLoginResult(bool success, string? error = null)
        {
            IsLoggingIn = false;
            if (!success)
            {
                IsLoggedIn = false;
                ErrorMessage = error ?? "登录失败";
            }
            else
            {
                IsLoggedIn = true;
            }
        }
    }
}