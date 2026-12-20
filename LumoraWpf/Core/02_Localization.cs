using System;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Shapes;

namespace Lumora.Wpf
{
    // =========================================================================
    // SECTION 02: Localization & RTL Engine [CORE SHELL MODULE]
    // Circle: LumoraStyles.xaml [SECTION 02] <-> Core/02_Localization.cs <-> LumoraCore.cs [SECTION 02]
    // Customize via: lumora:LumoraCore.Language="system|ar|en"
    // Or globally: LumoraCore.ApplyLanguage("system") / LumoraCore.ConfigureDefaults(language: "system")
    // =========================================================================
    public static partial class LumoraCore
    {
        #region SECTION 02: LOCALIZATION & RTL ENGINE

        public static event Action<string>? LanguageChanged;

        /// <summary>Resolved active language code ("ar" or "en").</summary>
        public static string CurrentLanguage { get; private set; } = "en";

        /// <summary>Requested language mode ("system", "ar", or "en").</summary>
        public static string CurrentLanguageMode { get; private set; } = "en";

        /// <summary>True once ApplyLanguage has been called explicitly (e.g. from App.xaml.cs).</summary>
        public static bool HasExplicitLanguage { get; private set; }

        /// <summary>
        /// Resolves the OS UI language ("ar" when Windows UI is Arabic, otherwise falls back to "en").
        /// </summary>
        public static string GetSystemLanguage()
        {
            try
            {
                string iso = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;
                return iso.Equals("ar", StringComparison.OrdinalIgnoreCase) ? "ar" : "en";
            }
            catch
            {
                return "en";
            }
        }

        private static bool _contextMenuRtlFixInitialized;

        /// <summary>
        /// Registers a global fix for WPF ContextMenu HWND caching bugs when switching between RTL and LTR.
        /// Cancels stale openings, updates FlowDirection and dynamic resources, and re-opens cleanly.
        /// </summary>
        public static void InitializeContextMenuRtlFix(string? arabicDictPath = null, string? englishDictPath = null)
        {
            if (_contextMenuRtlFixInitialized && arabicDictPath == null && englishDictPath == null)
                return;
            _contextMenuRtlFixInitialized = true;

            EventManager.RegisterClassHandler(typeof(FrameworkElement), FrameworkElement.ContextMenuOpeningEvent, new ContextMenuEventHandler((s, args) =>
            {
                if (s is FrameworkElement fe && fe.ContextMenu != null)
                {
                    var mainFlow = (fe.TryFindResource("AppFlowDirection") is FlowDirection fd)
                        ? fd
                        : (Application.Current?.MainWindow?.FlowDirection ?? FlowDirection.LeftToRight);

                    // Ensure PlacementTarget is always set to the triggering element so commands and bindings bind accurately
                    fe.ContextMenu.PlacementTarget = fe;

                    // Sync FlowDirection immediately before display
                    if (fe.ContextMenu.FlowDirection != mainFlow)
                    {
                        fe.ContextMenu.FlowDirection = mainFlow;
                    }

                    if (arabicDictPath != null && englishDictPath != null)
                    {
                        string dictPath = (mainFlow == FlowDirection.RightToLeft) ? arabicDictPath : englishDictPath;
                        fe.ContextMenu.Resources.MergedDictionaries.Clear();
                        fe.ContextMenu.Resources.MergedDictionaries.Add(new ResourceDictionary { Source = new Uri(dictPath, UriKind.RelativeOrAbsolute) });
                    }
                }
            }));
        }

        /// <summary>
        /// Applies language ("system", "ar", or "en") in real-time, instantly updating AppFlowDirection
        /// and all built-in localized string resources across active windows and controls.
        /// Any unsupported OS culture under "system" falls back automatically to "en".
        /// </summary>
        public static void ApplyLanguage(string langCode, Window? targetWindow = null, string? arabicDictPath = null, string? englishDictPath = null)
        {
            HasExplicitLanguage = true;
            string mode = langCode?.Trim().ToLowerInvariant() switch
            {
                "system" or "auto" => "system",
                "ar" => "ar",
                _ => "en"
            };
            CurrentLanguageMode = mode;
            string effectiveLang = mode == "system" ? GetSystemLanguage() : mode;
            CurrentLanguage = effectiveLang;
            bool isAr = effectiveLang.Equals("ar", StringComparison.OrdinalIgnoreCase);
            var flow = isAr ? FlowDirection.RightToLeft : FlowDirection.LeftToRight;

            var res = Application.Current?.Resources;
            if (res != null)
            {
                res["AppFlowDirection"] = flow;

                if (arabicDictPath != null && englishDictPath != null)
                {
                    string dictPath = isAr ? arabicDictPath : englishDictPath;
                    var dict = new ResourceDictionary { Source = new Uri(dictPath, UriKind.RelativeOrAbsolute) };
                    for (int i = res.MergedDictionaries.Count - 1; i >= 0; i--)
                    {
                        var d = res.MergedDictionaries[i];
                        if (d.Source != null && (d.Source.OriginalString.Contains("/ar.") || d.Source.OriginalString.Contains("/en.") || d.Source.OriginalString.EndsWith("ar.xaml") || d.Source.OriginalString.EndsWith("en.xaml")))
                        {
                            res.MergedDictionaries.RemoveAt(i);
                        }
                    }
                    res.MergedDictionaries.Add(dict);
                }
                else
                {
                    ApplyBuiltInLanguage(isAr);
                }
            }

            // Update open windows flow direction (plus targetWindow in case it isn't in Application.Windows yet)
            if (targetWindow != null)
            {
                targetWindow.FlowDirection = flow;
            }
            if (Application.Current != null)
            {
                foreach (Window win in Application.Current.Windows)
                {
                    if (win != targetWindow)
                        win.FlowDirection = flow;
                }
            }

            // Sync global context menus immediately
            if (Application.Current?.Resources["GlobalScrollBarContextMenu"] is ContextMenu sbMenu)
            {
                sbMenu.FlowDirection = flow;
            }
            if (Application.Current?.Resources["GlobalTextBoxContextMenu"] is ContextMenu tbMenu)
            {
                tbMenu.FlowDirection = flow;
            }

            LanguageChanged?.Invoke(effectiveLang);
        }

        private static void ApplyBuiltInLanguage(bool isArabic)
        {
            var res = Application.Current?.Resources;
            if (res == null) return;

            if (isArabic)
            {
                // Window & TitleBar controls
                res["str_Minimize"] = "تصغير";
                res["str_Maximize"] = "تكبير";
                res["str_Restore"] = "استعادة";
                res["str_Move"] = "نقل";
                res["str_Size"] = "الحجم";
                res["str_Close"] = "إغلاق";
                res["str_TrayOpen"] = "فتح البرنامج";
                res["str_TrayExit"] = "خروج نهائي";

                // ScrollBar Context Menu
                res["str_ScrollHere"] = "التمرير هنا";
                res["str_ScrollTop"] = "أعلى";
                res["str_ScrollBottom"] = "أسفل";
                res["str_ScrollPageUp"] = "صفحة لأعلى";
                res["str_ScrollPageDown"] = "صفحة لأسفل";
                res["str_ScrollLineUp"] = "تمرير لأعلى";
                res["str_ScrollLineDown"] = "تمرير لأسفل";

                // TextBox Context Menu
                res["str_CtxCut"] = "قص";
                res["str_CtxCopy"] = "نسخ";
                res["str_CtxPaste"] = "لصق";
                res["str_CtxSelectAll"] = "تحديد الكل";
                res["str_CtxDelete"] = "حذف";

                // Browse & Dialogs
                res["str_BtnBrowse"] = "تصفح";
                res["str_BrowseFile"] = "اختر ملف...";
                res["str_BrowseFolder"] = "اختر مجلد...";

                // MsgBox, ReportWindow & General Dialogs
                res["str_Message"] = "رسالة";
                res["str_Error"] = "خطأ";
                res["str_MsgOK"] = "حسناً";
                res["str_MsgCancel"] = "إلغاء";
                res["str_MsgYes"] = "نعم";
                res["str_MsgNo"] = "لا";
                res["str_CopyTooltip"] = "نسخ";
                res["str_Copied"] = "تم النسخ";
                res["str_ReportTitle"] = "تقرير العمليات";
                res["str_ReportSuccess"] = "ناجح";
                res["str_ReportFailed"] = "فشل";
                res["str_ReportSkipped"] = "مستبعد";
                res["str_ReportOpenFolder"] = "فتح المجلد";
                res["str_ReportFolderMissing"] = "المجلد المحدد غير موجود.";
            }
            else
            {
                // Window & TitleBar controls
                res["str_Minimize"] = "Minimize";
                res["str_Maximize"] = "Maximize";
                res["str_Restore"] = "Restore";
                res["str_Move"] = "Move";
                res["str_Size"] = "Size";
                res["str_Close"] = "Close";
                res["str_TrayOpen"] = "Open Application";
                res["str_TrayExit"] = "Exit";

                // ScrollBar Context Menu
                res["str_ScrollHere"] = "Scroll Here";
                res["str_ScrollTop"] = "Top";
                res["str_ScrollBottom"] = "Bottom";
                res["str_ScrollPageUp"] = "Page Up";
                res["str_ScrollPageDown"] = "Page Down";
                res["str_ScrollLineUp"] = "Scroll Up";
                res["str_ScrollLineDown"] = "Scroll Down";

                // TextBox Context Menu
                res["str_CtxCut"] = "Cut";
                res["str_CtxCopy"] = "Copy";
                res["str_CtxPaste"] = "Paste";
                res["str_CtxSelectAll"] = "Select All";
                res["str_CtxDelete"] = "Delete";

                // Browse & Dialogs
                res["str_BtnBrowse"] = "Browse";
                res["str_BrowseFile"] = "Browse File...";
                res["str_BrowseFolder"] = "Browse Folder...";

                // MsgBox, ReportWindow & General Dialogs
                res["str_Message"] = "Message";
                res["str_Error"] = "Error";
                res["str_MsgOK"] = "OK";
                res["str_MsgCancel"] = "Cancel";
                res["str_MsgYes"] = "Yes";
                res["str_MsgNo"] = "No";
                res["str_CopyTooltip"] = "Copy";
                res["str_Copied"] = "Copied";
                res["str_ReportTitle"] = "Operation Report";
                res["str_ReportSuccess"] = "Success";
                res["str_ReportFailed"] = "Failed";
                res["str_ReportSkipped"] = "Skipped";
                res["str_ReportOpenFolder"] = "Open Folder";
                res["str_ReportFolderMissing"] = "The specified folder does not exist.";
            }
        }

        /// <summary>
        /// Safely retrieves a localized string key from Application.Current.Resources.
        /// </summary>
        public static string GetString(string key, string fallback = "")
        {
            return Application.Current?.TryFindResource(key)?.ToString() ?? fallback;
        }

        #endregion

        static partial void TryInitContextMenuRtlFixHook() => InitializeContextMenuRtlFix();
    }
}
