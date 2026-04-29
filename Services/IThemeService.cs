using System;

namespace XTwitterDownload.Services
{
    public interface IThemeService
    {
        Models.VisualMode CurrentMode { get; }
        void SetVisualMode(Models.VisualMode mode);
        Models.VisualMode GetCurrentMode();
        event EventHandler<Models.VisualMode>? VisualModeChanged;
    }
}
