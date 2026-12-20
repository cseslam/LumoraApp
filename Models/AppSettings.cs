using Lumora.Wpf;

namespace LumoraApp.Models
{
    /// <summary>
    /// Application JSON settings persisted in C:\ProgramData\LumoraApp\settings.json
    /// with automatic fallback to LocalApplicationData when write access is unavailable.
    /// </summary>
    public sealed class AppSettings
    {
        public string Language { get; set; } = "system";
        public LumoraCore.ThemeMode Theme { get; set; } = LumoraCore.ThemeMode.System;
        public bool ShowTrayIcon { get; set; } = true;
        public bool AutoStartup { get; set; } = false;

        public bool IsSidebarExpanded { get; set; } = false;
        public SidebarTipMode SidebarToolTipMode { get; set; } = SidebarTipMode.WithArrow;
        public SidebarSelectMode SidebarSelectionMode { get; set; } = SidebarSelectMode.HighlightWithBar;
        public CaptionStyleMode CaptionButtonMode { get; set; } = CaptionStyleMode.Classic;
        public TitleBarAppMenuMode AppMenuMode { get; set; } = TitleBarAppMenuMode.None;

        public int DemoDensityMode { get; set; } = 0; // 0 = Auto, 1 = Compact, 2 = Wide
        public string ActiveNavKey { get; set; } = "NavDemo";

        public LumoraCore.LumoraWindowState Window { get; set; } = new();
    }
}
