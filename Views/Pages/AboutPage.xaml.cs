using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using XTwitterDownload.Services;

namespace XTwitterDownload.Views.Pages
{
    public sealed partial class AboutPage : Page
    {
        private readonly LocalizationService _localization = LocalizationService.Instance;

        public AboutPage()
        {
            this.InitializeComponent();
            UpdateUIText();
            _localization.LanguageChanged += OnLanguageChanged;
        }

        private void OnLanguageChanged(object? sender, System.EventArgs e)
        {
            UpdateUIText();
        }

        private void UpdateUIText()
        {
            AppNameText.Text = _localization.GetString("AppName");
            DescriptionText.Text = _localization.GetString("AboutPage_Description");
        }
    }
}