using Microsoft.Extensions.DependencyInjection;
using Microsoft.UI.Xaml;
using System;
using Windows.ApplicationModel;
using XTwitterDownload.Services;

namespace XTwitterDownload
{
    public partial class App : Application
    {
        private Window? _window;
        public static Window MainWindow => ((App)Current)._window!;
        public static IServiceProvider Services { get; private set; } = null!;

        public App()
        {
            InitializeComponent();
            ConfigureServices();
        }

        protected override void OnLaunched(LaunchActivatedEventArgs args)
        {
            _window = new MainWindow();
            ThemeService.Instance.Initialize();
            _window.Activate();
        }

        private void ConfigureServices()
        {
            var services = new ServiceCollection();

            services.AddSingleton<IAuthService, AuthService>();
            services.AddSingleton<IDownloadService, DownloadService>();
            services.AddSingleton<ILocalizationService, LocalizationService>();
            services.AddSingleton<IThemeService, ThemeService>();
            services.AddSingleton<IParserService, ParserService>();

            Services = services.BuildServiceProvider();
        }
    }
}