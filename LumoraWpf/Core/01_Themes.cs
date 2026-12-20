using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using System.Windows.Shapes;

namespace Lumora.Wpf
{
    // =========================================================================
    // SECTION 01: Themes & Color Palettes [CORE SHELL MODULE]
    // Circle: LumoraStyles.xaml [SECTION 01] <-> Core/01_Themes.cs <-> LumoraCore.cs [SECTION 01]
    // Customize via: lumora:LumoraCore.Theme="Dark|Light|System"
    // Or globally: LumoraCore.ApplyTheme(...) / LumoraCore.ConfigureDefaults(theme: ...)
    // =========================================================================
    public static partial class LumoraCore
    {
        #region SECTION 01: THEMES & COLOR PALETTES

        public enum ThemeMode
        {
            Dark,
            Light,
            System
        }

        public static event Action<ThemeMode>? ThemeChanged;

        public static ThemeMode CurrentTheme { get; private set; } = ThemeMode.Light;

        /// <summary>True once ApplyTheme has been called explicitly (e.g. from App.xaml.cs).</summary>
        public static bool HasExplicitTheme { get; private set; }

        /// <summary>
        /// Detects whether Windows OS is currently set to Dark Theme.
        /// </summary>
        public static bool IsSystemDark()
        {
            try
            {
                using var key = Microsoft.Win32.Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize");
                if (key != null && key.GetValue("AppsUseLightTheme") is int val)
                {
                    return val == 0;
                }
            }
            catch { }
            return false;
        }

        /// <summary>
        /// Applies theme dynamically across all active resources without restarting.
        /// If custom dictionary paths are omitted, built-in modern Dark/Light palettes are applied out of the box.
        /// </summary>
        public static void ApplyTheme(ThemeMode mode, string? darkDictPath = null, string? lightDictPath = null)
        {
            HasExplicitTheme = true;
            CurrentTheme = mode;
            bool isDark = (mode == ThemeMode.Dark) || (mode == ThemeMode.System && IsSystemDark());

            if (darkDictPath != null && lightDictPath != null)
            {
                string path = isDark ? darkDictPath : lightDictPath;
                var dict = new ResourceDictionary { Source = new Uri(path, UriKind.RelativeOrAbsolute) };

                var resources = Application.Current?.Resources;
                if (resources != null)
                {
                    for (int i = resources.MergedDictionaries.Count - 1; i >= 0; i--)
                    {
                        var d = resources.MergedDictionaries[i];
                        if (d.Source != null && (d.Source.OriginalString.Contains("Light") || d.Source.OriginalString.Contains("Dark")))
                        {
                            resources.MergedDictionaries.RemoveAt(i);
                        }
                    }
                    resources.MergedDictionaries.Insert(0, dict);
                }
            }
            else
            {
                ApplyBuiltInTheme(isDark);
            }

            ThemeChanged?.Invoke(mode);
        }

        private static void ApplyBuiltInTheme(bool isDark)
        {
            var res = Application.Current?.Resources;
            if (res == null) return;

            void SetColorAndBrush(string colorKey, string brushKey, Color color)
            {
                res[colorKey] = color;
                var b = new SolidColorBrush(color);
                b.Freeze();
                res[brushKey] = b;
            }

            void SetBrush(string brushKey, Color color)
            {
                var b = new SolidColorBrush(color);
                b.Freeze();
                res[brushKey] = b;
            }

            if (isDark)
            {
                // Backgrounds & Surfaces
                SetColorAndBrush("WindowBackgroundColor", "WindowBackground", Color.FromRgb(0x20, 0x22, 0x25));
                SetColorAndBrush("SidebarBackgroundColor", "SidebarBackground", Color.FromRgb(0x2F, 0x31, 0x36));
                SetColorAndBrush("TitleBarBackgroundColor", "TitleBarBackground", Color.FromRgb(0x20, 0x22, 0x25));
                SetColorAndBrush("CardBackgroundColor", "CardBackground", Color.FromRgb(0x29, 0x2B, 0x2F));
                SetColorAndBrush("CardOutlineColor", "CardOutlineBrush", Color.FromRgb(0x36, 0x39, 0x3F));
                SetColorAndBrush("WindowBorderColor", "WindowBorderBrush", Color.FromRgb(0x40, 0x44, 0x4B));
                SetColorAndBrush("BorderLineColor", "BorderColor", Color.FromRgb(0x40, 0x44, 0x4B));

                // Typography
                SetColorAndBrush("TextPrimaryColor", "TextPrimary", Color.FromRgb(0xFF, 0xFF, 0xFF));
                SetColorAndBrush("TextSecondaryColor", "TextSecondary", Color.FromRgb(0xB9, 0xBB, 0xBE));
                SetColorAndBrush("TextMutedColor", "TextMuted", Color.FromRgb(0x72, 0x76, 0x7D));

                // Buttons
                SetColorAndBrush("ButtonHoverColor", "ButtonHoverBrush", Color.FromRgb(0x40, 0x44, 0x4B));
                SetColorAndBrush("ButtonPressedColor", "ButtonPressedBrush", Color.FromRgb(0x36, 0x39, 0x3F));

                // Surfaces & Sidebar Brushes
                SetBrush("BgPage", Color.FromRgb(0x18, 0x19, 0x1C));
                SetBrush("BgSurface", Color.FromRgb(0x29, 0x2B, 0x2F));
                SetBrush("SidebarBg", Color.FromRgb(0x2F, 0x31, 0x36));
                SetBrush("SidebarHover", Color.FromRgb(0x36, 0x39, 0x3F));
                SetBrush("SidebarActive", Color.FromRgb(0x40, 0x44, 0x4B));
                SetBrush("SidebarText", Color.FromRgb(0xB9, 0xBB, 0xBE));
                SetBrush("SidebarTextActive", Color.FromRgb(0xFF, 0xFF, 0xFF));
                SetBrush("AccentLight", Color.FromRgb(0x3A, 0x3E, 0x72));

                // Toggles
                SetBrush("ToggleContainerBg", Color.FromRgb(0x18, 0x19, 0x1C));
                SetBrush("ToggleThumbBg", Color.FromRgb(0x40, 0x44, 0x4B));
                SetBrush("ToggleThumbBorder", Color.FromRgb(0x18, 0x19, 0x1C));
                SetBrush("ToggleTextInactive", Color.FromRgb(0x8E, 0x92, 0x97));
                SetBrush("ToggleTextActive", Color.FromRgb(0xFF, 0xFF, 0xFF));
            }
            else
            {
                // Backgrounds & Surfaces
                SetColorAndBrush("WindowBackgroundColor", "WindowBackground", Color.FromRgb(0xF2, 0xF3, 0xF5));
                SetColorAndBrush("SidebarBackgroundColor", "SidebarBackground", Color.FromRgb(0xE3, 0xE5, 0xE8));
                SetColorAndBrush("TitleBarBackgroundColor", "TitleBarBackground", Color.FromRgb(0xF2, 0xF3, 0xF5));
                SetColorAndBrush("CardBackgroundColor", "CardBackground", Color.FromRgb(0xFF, 0xFF, 0xFF));
                SetColorAndBrush("CardOutlineColor", "CardOutlineBrush", Color.FromRgb(0xD4, 0xD8, 0xE0));
                SetColorAndBrush("WindowBorderColor", "WindowBorderBrush", Color.FromRgb(0xC4, 0xC8, 0xD0));
                SetColorAndBrush("BorderLineColor", "BorderColor", Color.FromRgb(0xC4, 0xC8, 0xD0));

                // Typography
                SetColorAndBrush("TextPrimaryColor", "TextPrimary", Color.FromRgb(0x06, 0x06, 0x07));
                SetColorAndBrush("TextSecondaryColor", "TextSecondary", Color.FromRgb(0x4F, 0x54, 0x5C));
                SetColorAndBrush("TextMutedColor", "TextMuted", Color.FromRgb(0x9E, 0x9B, 0xB0));

                // Buttons
                SetColorAndBrush("ButtonHoverColor", "ButtonHoverBrush", Color.FromRgb(0xD4, 0xD7, 0xDC));
                SetColorAndBrush("ButtonPressedColor", "ButtonPressedBrush", Color.FromRgb(0xD1, 0xD3, 0xD8));

                // Surfaces & Sidebar Brushes
                SetBrush("BgPage", Color.FromRgb(0xF0, 0xEF, 0xFE));
                SetBrush("BgSurface", Color.FromRgb(0xFF, 0xFF, 0xFF));
                SetBrush("SidebarBg", Color.FromRgb(0xFF, 0xFF, 0xFF));
                SetBrush("SidebarHover", Color.FromRgb(0xF7, 0xF6, 0xFE));
                SetBrush("SidebarActive", Color.FromRgb(0xE4, 0xE2, 0xFD));
                SetBrush("SidebarText", Color.FromRgb(0x6B, 0x68, 0x80));
                SetBrush("SidebarTextActive", Color.FromRgb(0x53, 0x4A, 0xB7));
                SetBrush("AccentLight", Color.FromRgb(0xE4, 0xE2, 0xFD));

                // Toggles
                SetBrush("ToggleContainerBg", Color.FromRgb(0xE8, 0xE8, 0xE8));
                SetBrush("ToggleThumbBg", Color.FromRgb(0xFF, 0xFF, 0xFF));
                SetBrush("ToggleThumbBorder", Color.FromRgb(0xD1, 0xD1, 0xD1));
                SetBrush("ToggleTextInactive", Color.FromRgb(0x70, 0x70, 0x70));
                SetBrush("ToggleTextActive", Color.FromRgb(0x11, 0x11, 0x11));
            }
        }

        #endregion
    }
}
