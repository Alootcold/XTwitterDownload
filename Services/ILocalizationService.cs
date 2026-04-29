using System;

namespace XTwitterDownload.Services
{
    public interface ILocalizationService
    {
        string CurrentLanguage { get; }
        void SetLanguage(string culture);
        string GetString(string key);
        event EventHandler? LanguageChanged;
    }
}