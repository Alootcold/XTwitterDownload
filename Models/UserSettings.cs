using CommunityToolkit.Mvvm.ComponentModel;

namespace XTwitterDownload.Models;

public enum VisualMode
{
    Light,
    Dark,
    Auto
}

public partial class UserSettings : ObservableObject
{
    [ObservableProperty]
    private string _language = "en";

    [ObservableProperty]
    private VisualMode _visualMode;

    [ObservableProperty]
    private string _downloadPath = string.Empty;

    [ObservableProperty]
    private bool _isLoggedIn;

    [ObservableProperty]
    private string _accessToken = string.Empty;

    [ObservableProperty]
    private string _refreshToken = string.Empty;
}
