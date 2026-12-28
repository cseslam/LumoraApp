using System;
using System.Windows;
using Lumora.Wpf;
using LumoraApp.Models;

namespace LumoraApp
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        private static bool _settingsLoaded;

        public static AppSettings Settings { get; private set; } = new();
        public static bool LoadedSettingsFromDisk { get; private set; }

        public static void EnsureSettingsLoaded()
        {
            if (_settingsLoaded) return;
            _settingsLoaded = true;
            Settings = LumoraCore.LoadSettings<AppSettings>("LumoraApp", machineWide: true, out bool loadedFromDisk);
            LoadedSettingsFromDisk = loadedFromDisk;
        }

        public static void SaveSettings()
        {
            if (!_settingsLoaded) return;
            LumoraCore.SaveSettings(Settings, "LumoraApp", machineWide: true);
        }

        public static bool TryCopyText(string text)
        {
            if (string.IsNullOrEmpty(text)) return false;
            try
            {
                Clipboard.SetText(text);
                return true;
            }
            catch
            {
                try
                {
                    Clipboard.SetDataObject(text, false);
                    return true;
                }
                catch
                {
                    return false;
                }
            }
        }

        protected override void OnStartup(StartupEventArgs e)
        {
            if (!LumoraCore.SetInstanceMode(InstanceMode.Single))
                return;

            base.OnStartup(e);

            // Load persisted application JSON settings
            EnsureSettingsLoaded();

            // Apply saved theme and language ("system" follows Windows UI / theme automatically)
            string startLang = Settings.Language?.Trim().ToLowerInvariant() switch
            {
                "ar" => "ar",
                "en" => "en",
                _ => "system"
            };
            LumoraCore.ApplyTheme(Settings.Theme);
            LumoraCore.ApplyLanguage(startLang);
        }
    }
}