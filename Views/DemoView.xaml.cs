using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using Lumora.Wpf;

namespace LumoraApp.Views
{
    public class SampleItem
    {
        public string Id { get; set; } = "";
        public string Name { get; set; } = "";
        public string Category { get; set; } = "";
        public string Status { get; set; } = "";
    }

    public partial class DemoView : UserControl
    {
        private bool _isExpandedRows;
        private bool _isSyncing;

        public event Action<string>? StatusMessage;
        public event Action? OpenModalRequested;
        public event Action<bool>? TrayVisibilityChanged;

        public DemoView()
        {
            InitializeComponent();
        }

        private bool IsArabic => LumoraCore.CurrentLanguage.Equals("ar", StringComparison.OrdinalIgnoreCase);

        public string GetRowsButtonLabel(bool isAr) => isAr
            ? (_isExpandedRows ? "الصفوف: 12 (مع تمرير)" : "الصفوف: 2 (بدون تمرير)")
            : (_isExpandedRows ? "Rows: 12 (ScrollBar)" : "Rows: 2 (No ScrollBar)");

        public void ApplyLanguage(bool isAr)
        {
            if (isAr)
            {
                dgColId.Header = "المعرف";
                dgColName.Header = "المكون";
                dgColSection.Header = "القسم";
                dgColStatus.Header = "الحالة";
                lvColId.Header = "المعرف";
                lvColName.Header = "المكون";
                lvColSection.Header = "القسم";
                lvColStatus.Header = "الحالة";
            }
            else
            {
                dgColId.Header = "ID";
                dgColName.Header = "Component";
                dgColSection.Header = "Category";
                dgColStatus.Header = "Status";
                lvColId.Header = "ID";
                lvColName.Header = "Component";
                lvColSection.Header = "Category";
                lvColStatus.Header = "Status";
            }

            PopulateSampleTables(isAr);
        }

        public void SyncControls(bool trayVisible, bool startupEnabled, bool isAr)
        {
            _isSyncing = true;
            try
            {
                if (segLang != null)
                {
                    segLang.SelectedIndex = LumoraCore.CurrentLanguageMode switch
                    {
                        "system" => 0,
                        "ar" => 1,
                        _ => 2
                    };
                }

                if (segTheme != null)
                {
                    segTheme.SelectedIndex = LumoraCore.CurrentTheme switch
                    {
                        LumoraCore.ThemeMode.System => 0,
                        LumoraCore.ThemeMode.Dark => 2,
                        _ => 1
                    };
                }

                if (segCaptionStyle != null)
                {
                    segCaptionStyle.SelectedIndex = App.Settings.CaptionButtonMode == CaptionStyleMode.Rounded ? 1 : 0;
                }

                if (segAppMenu != null)
                {
                    segAppMenu.SelectedIndex = App.Settings.AppMenuMode switch
                    {
                        TitleBarAppMenuMode.IconWithArrow => 1,
                        TitleBarAppMenuMode.DotsBeforeIcon => 2,
                        _ => 0
                    };
                }

                if (tglTray != null) tglTray.IsChecked = trayVisible;
                UpdateTrayStateText(trayVisible, isAr);

                if (tglStartup != null) tglStartup.IsChecked = startupEnabled;
                UpdateStartupStateText(startupEnabled, isAr);
            }
            finally
            {
                _isSyncing = false;
            }
        }

        private void UpdateTrayStateText(bool visible, bool isAr)
        {
            if (txtTrayState == null) return;
            txtTrayState.Text = isAr
                ? (visible ? "ظاهرة" : "مخفية")
                : (visible ? "Visible" : "Hidden");
        }

        private void UpdateStartupStateText(bool enabled, bool isAr)
        {
            if (txtStartupState == null) return;
            txtStartupState.Text = isAr
                ? (enabled ? "مفعّل" : "معطّل")
                : (enabled ? "Enabled" : "Disabled");
        }

        private void PopulateSampleTables(bool isAr)
        {
            var items = isAr
                ? new List<SampleItem>
                {
                    new() { Id = "THM-01", Name = "محرك الثيمات والألوان الديناميكية", Category = "الثيمات", Status = "مفعل" },
                    new() { Id = "LNG-02", Name = "محرك التدويل واتجاه RTL / LTR", Category = "اللغات", Status = "نشط" }
                }
                : new List<SampleItem>
                {
                    new() { Id = "THM-01", Name = "Dynamic Themes & Color Palettes", Category = "Themes", Status = "Active" },
                    new() { Id = "LNG-02", Name = "Localization & RTL / LTR Engine", Category = "Languages", Status = "Enabled" }
                };

            if (_isExpandedRows)
            {
                var extra = isAr
                    ? new List<SampleItem>
                    {
                        new() { Id = "DLG-05", Name = "بطاقات الحوار والنوافذ المنبثقة", Category = "الحوارات", Status = "جاهز" },
                        new() { Id = "CTL-06", Name = "عناصر التحكم والجداول المنحنية", Category = "العناصر", Status = "محسّن" },
                        new() { Id = "TBR-03", Name = "شريط العنوان المخصص وتأثير الخفوت", Category = "النافذة", Status = "مفعل" },
                        new() { Id = "TRY-04", Name = "أيقونة شريط المهام والإقلاع الصامت", Category = "النظام", Status = "متاح" },
                        new() { Id = "FOC-07", Name = "محرك الفوكس والتنقل الذكي", Category = "الفوكس", Status = "مثالي" },
                        new() { Id = "TIP-08", Name = "نظام التلميحات العصري المرن", Category = "التلميحات", Status = "مفعل" },
                        new() { Id = "SDB-09", Name = "الشريط الجانبي المرن المتحرك", Category = "التنقل", Status = "مفعل" },
                        new() { Id = "MSG-10", Name = "نافذة الرسائل المخصصة (MsgBox)", Category = "النوافذ", Status = "جاهز" },
                        new() { Id = "RPT-10", Name = "نافذة تقارير العمليات المدمجة", Category = "النوافذ", Status = "جاهز" },
                        new() { Id = "BTN-06", Name = "أزرار الحركة والقوائم المنسدلة", Category = "العناصر", Status = "نشط" }
                    }
                    : new List<SampleItem>
                    {
                        new() { Id = "DLG-05", Name = "In-Window Modals & Popups", Category = "Dialogs", Status = "Ready" },
                        new() { Id = "CTL-06", Name = "Enhanced Controls & Rounded Tables", Category = "Controls", Status = "Enhanced" },
                        new() { Id = "TBR-03", Name = "Custom TitleBar & Inactive Effect", Category = "Shell", Status = "Active" },
                        new() { Id = "TRY-04", Name = "System Tray & Silent Startup", Category = "System", Status = "Ready" },
                        new() { Id = "FOC-07", Name = "Modern Focus & Navigation Engine", Category = "Focus", Status = "Optimal" },
                        new() { Id = "TIP-08", Name = "Modern Floating ToolTip System", Category = "ToolTips", Status = "Active" },
                        new() { Id = "SDB-09", Name = "Unified Collapsible Sidebar", Category = "Navigation", Status = "Active" },
                        new() { Id = "MSG-10", Name = "Custom Rounded MsgBox Dialog", Category = "Windows", Status = "Ready" },
                        new() { Id = "RPT-10", Name = "Built-in Diagnostics ReportWindow", Category = "Windows", Status = "Ready" },
                        new() { Id = "BTN-06", Name = "Motion Switches & Action Menus", Category = "Controls", Status = "Active" }
                    };
                items.AddRange(extra);
            }

            dgSample.ItemsSource = items;
            lvSample.ItemsSource = items;
        }

        private void segLang_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (_isSyncing || segLang == null || segLang.SelectedIndex < 0) return;
            string newMode = segLang.SelectedIndex switch
            {
                0 => "system",
                1 => "ar",
                _ => "en"
            };
            if (LumoraCore.CurrentLanguageMode.Equals(newMode, StringComparison.OrdinalIgnoreCase)) return;

            LumoraCore.ApplyLanguage(newMode);
            string resolvedLabel = IsArabic ? "العربية" : "English";
            StatusMessage?.Invoke(IsArabic
                ? (newMode == "system"
                    ? $"الحالة: لغة الواجهة الآن [النظام ➔ {resolvedLabel}] مع تحديث الاتجاه تلقائياً."
                    : $"الحالة: تم تبديل اللغة إلى [{resolvedLabel}] وتحديث اتجاه النوافذ والقوائم تلقائياً.")
                : (newMode == "system"
                    ? $"Status: Language set to [System -> {resolvedLabel}] with automatic LTR/RTL sync."
                    : $"Status: Language switched to [{resolvedLabel}] with automatic LTR/RTL layout sync."));
        }

        private void segTheme_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (_isSyncing || segTheme == null || segTheme.SelectedIndex < 0) return;
            var newTheme = segTheme.SelectedIndex switch
            {
                0 => LumoraCore.ThemeMode.System,
                2 => LumoraCore.ThemeMode.Dark,
                _ => LumoraCore.ThemeMode.Light
            };
            if (LumoraCore.CurrentTheme == newTheme) return;

            LumoraCore.ApplyTheme(newTheme);
            bool isDarkEffective = newTheme == LumoraCore.ThemeMode.Dark
                || (newTheme == LumoraCore.ThemeMode.System && LumoraCore.IsSystemDark());
            string label = IsArabic
                ? newTheme switch
                {
                    LumoraCore.ThemeMode.System => $"النظام ➔ {(isDarkEffective ? "داكن" : "فاتح")}",
                    LumoraCore.ThemeMode.Dark => "داكن",
                    _ => "فاتح"
                }
                : newTheme switch
                {
                    LumoraCore.ThemeMode.System => $"System -> {(isDarkEffective ? "Dark" : "Light")}",
                    LumoraCore.ThemeMode.Dark => "Dark",
                    _ => "Light"
                };

            StatusMessage?.Invoke(IsArabic
                ? $"الحالة: تم تبديل الثيم إلى [{label}]."
                : $"Status: Theme switched to [{label}].");
        }

        private void segCaptionStyle_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (_isSyncing || segCaptionStyle == null || segCaptionStyle.SelectedIndex < 0) return;
            var mode = segCaptionStyle.SelectedIndex == 1
                ? CaptionStyleMode.Rounded
                : CaptionStyleMode.Classic;

            if (App.Settings.CaptionButtonMode == mode) return;
            App.Settings.CaptionButtonMode = mode;
            App.SaveSettings();

            if (Window.GetWindow(this) is Window win)
                LumoraCore.SetCaptionButtonMode(win, mode);

            string label = IsArabic
                ? (mode == CaptionStyleMode.Rounded ? "منحني الحواف" : "كلاسيكي")
                : (mode == CaptionStyleMode.Rounded ? "Rounded" : "Classic");
            StatusMessage?.Invoke(IsArabic
                ? $"الحالة: نمط أزرار شريط العنوان الآن [{label}]."
                : $"Status: Caption buttons style set to [{label}].");
        }

        private void segAppMenu_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (_isSyncing || segAppMenu == null || segAppMenu.SelectedIndex < 0) return;
            var mode = segAppMenu.SelectedIndex switch
            {
                1 => TitleBarAppMenuMode.IconWithArrow,
                2 => TitleBarAppMenuMode.DotsBeforeIcon,
                _ => TitleBarAppMenuMode.None
            };

            if (App.Settings.AppMenuMode == mode) return;
            App.Settings.AppMenuMode = mode;
            App.SaveSettings();

            if (Window.GetWindow(this) is Window win)
                LumoraCore.SetAppMenuMode(win, mode);

            string label = IsArabic
                ? mode switch
                {
                    TitleBarAppMenuMode.IconWithArrow => "الأيقونة + سهم",
                    TitleBarAppMenuMode.DotsBeforeIcon => "ثلاث نقاط قبل الأيقونة",
                    _ => "بدون"
                }
                : mode switch
                {
                    TitleBarAppMenuMode.IconWithArrow => "Icon + Arrow",
                    TitleBarAppMenuMode.DotsBeforeIcon => "3-Dots Before Icon",
                    _ => "None"
                };
            StatusMessage?.Invoke(IsArabic
                ? $"الحالة: قائمة بداية شريط العنوان الآن [{label}]."
                : $"Status: TitleBar AppMenu mode set to [{label}].");
        }

        private void tglTray_Changed(object sender, RoutedEventArgs e)
        {
            if (_isSyncing || tglTray == null) return;
            bool visible = tglTray.IsChecked == true;
            UpdateTrayStateText(visible, IsArabic);
            TrayVisibilityChanged?.Invoke(visible);
            StatusMessage?.Invoke(IsArabic
                ? $"الحالة: أيقونة شريط المهام الآن [{(visible ? "ظاهرة" : "مخفية")}]."
                : $"Status: Tray icon is now [{(visible ? "Visible" : "Hidden")}].");
        }

        private void tglStartup_Changed(object sender, RoutedEventArgs e)
        {
            if (_isSyncing || tglStartup == null) return;
            bool newState = tglStartup.IsChecked == true;
            bool success = LumoraCore.SetStartupWithWindows(newState, args: "--startup");

            if (success)
            {
                App.Settings.AutoStartup = newState;
                App.SaveSettings();
                UpdateStartupStateText(newState, IsArabic);
                StatusMessage?.Invoke(IsArabic
                    ? $"الحالة: التشغيل مع الويندوز بالخلفية [{(newState ? "مفعل" : "معطل")}]."
                    : $"Status: Windows background startup [{(newState ? "Enabled" : "Disabled")}].");
            }
            else
            {
                _isSyncing = true;
                tglStartup.IsChecked = !newState;
                _isSyncing = false;
                UpdateStartupStateText(!newState, IsArabic);
                StatusMessage?.Invoke(IsArabic
                    ? "الحالة: تعذر تعديل إعدادات التشغيل مع الويندوز في الريجستري."
                    : "Status: Could not update Windows startup registry entry.");
            }
        }

        private void btnToggleRows_Click(object sender, RoutedEventArgs e)
        {
            _isExpandedRows = !_isExpandedRows;
            bool isAr = IsArabic;
            if (Application.Current != null)
                Application.Current.Resources["app_BtnRows"] = GetRowsButtonLabel(isAr);

            PopulateSampleTables(isAr);
            StatusMessage?.Invoke(isAr
                ? $"الحالة: تم تغيير عدد الصفوف إلى [{(_isExpandedRows ? 12 : 2)}] لاختبار ظهور شريط التمرير وتمدد الأعمدة."
                : $"Status: Switched row count to [{(_isExpandedRows ? 12 : 2)}] to test scrollbar and column auto-fit.");
        }

        private void btnOpenModal_Click(object sender, RoutedEventArgs e)
        {
            OpenModalRequested?.Invoke();
        }

        private void btnLumoraMsg_Click(object sender, RoutedEventArgs e)
        {
            var msg = new Lumora.Wpf.Windows.MsgBox(
                IsArabic
                    ? "هذه رسالة Lumora MsgBox المودرن.\n\nجرّب الضغط على Escape أو Enter للإغلاق ولاحظ استعادة التركيز النظيف!"
                    : "This is the modern Lumora MsgBox.\n\nPress Escape or Enter to dismiss and observe clean focus restoration!",
                IsArabic ? "اختبار رسالة Lumora" : "Lumora MsgBox Test",
                MessageBoxButton.OKCancel,
                MessageBoxImage.Question,
                MessageBoxResult.OK
            );
            msg.Owner = Window.GetWindow(this);
            msg.ShowDialog();
            StatusMessage?.Invoke(IsArabic
                ? $"الحالة: تم إغلاق رسالة Lumora بنتيجة: [{msg.Result}]."
                : $"Status: Lumora MsgBox closed with result: [{msg.Result}].");
        }

        private void btnReportWindow_Click(object sender, RoutedEventArgs e)
        {
            ShowSampleReport();
        }

        public void ShowSampleReport()
        {
            bool isAr = IsArabic;
            bool isDark = LumoraCore.CurrentTheme == LumoraCore.ThemeMode.Dark;
            bool startupOn = LumoraCore.IsStartupWithWindows();
            bool trayOn = tglTray?.IsChecked ?? App.Settings.ShowTrayIcon;
            bool sidebarExpanded = App.Settings.IsSidebarExpanded;
            var tipMode = App.Settings.SidebarToolTipMode;

            var items = new List<Lumora.Wpf.Windows.LumoraReportItem>
            {
                new()
                {
                    FileName = isAr ? "01 • الثيمات ولوحات الألوان" : "01 • Dynamic Themes & Palettes",
                    Message = isAr
                        ? $"مفعل — الوضع النشط: {(isDark ? "داكن (Dark)" : "فاتح (Light)")} مع مزامنة إطار النافذة"
                        : $"Active — {(isDark ? "Dark" : "Light")} palette synced with window border",
                    IsSuccess = true
                },
                new()
                {
                    FileName = isAr ? "02 • اللغة واتجاه العرض RTL / LTR" : "02 • Localization & RTL / LTR",
                    Message = isAr
                        ? "مفعل — العربية (RTL) مع حماية حقول الأكواد RtlAwareKeyTextBox"
                        : "Active — English (LTR) with RtlAwareKeyTextBox protection",
                    IsSuccess = true
                },
                new()
                {
                    FileName = isAr ? "03 • شريط العنوان المخصص" : "03 • Custom TitleBar Engine",
                    Message = isAr
                        ? "مفعل — WindowChrome + أزرار التحكم والإجراءات + قائمة النظام"
                        : "Active — WindowChrome, action buttons, and modern SysMenu",
                    IsSuccess = true
                },
                new()
                {
                    FileName = isAr ? "04 • شريط المهام والإقلاع التلقائي" : "04 • System Tray & Auto Startup",
                    Message = isAr
                        ? $"شريط المهام: {(trayOn ? "ظاهرة" : "مخفية")} • الإقلاع التلقائي: {(startupOn ? "مفعل" : "معطّل (اختياري)")}"
                        : $"Tray Icon: {(trayOn ? "Visible" : "Hidden")} • Auto Startup: {(startupOn ? "Enabled" : "Disabled (Optional)")}",
                    IsSuccess = startupOn && trayOn,
                    IsSkipped = !(startupOn && trayOn)
                },
                new()
                {
                    FileName = isAr ? "05 • الحوار الداخلي المنبثق (ModalDialog)" : "05 • Clamped Modal Dialogs",
                    Message = isAr
                        ? "جاهز — سحب وحصر داخل الحدود + مقبض تحجيم زاوي"
                        : "Ready — Viewport-clamped drag and corner resize grip",
                    IsSuccess = true
                },
                new()
                {
                    FileName = isAr ? "06 • عناصر التحكم والجداول وأزرار الحركة" : "06 • Controls, Tables & Motion",
                    Message = isAr
                        ? $"مفعل — DataGrid/ListView ({(_isExpandedRows ? 12 : 2)} صفوف) + SegmentedSwitch"
                        : $"Active — DataGrid/ListView ({(_isExpandedRows ? 12 : 2)} rows) + SegmentedSwitch",
                    IsSuccess = true
                },
                new()
                {
                    FileName = isAr ? "07 • محرك الفوكس والتنقل الذكي" : "07 • Modern Focus & Navigation",
                    Message = isAr
                        ? "مفعل — إبراز أنيق عند الضغط على Tab واستعادة نظيفة للتركيز"
                        : "Active — Clean Tab focus ring and automatic focus restoration",
                    IsSuccess = true
                },
                new()
                {
                    FileName = isAr ? "08 • نظام التلميحات المتطور" : "08 • Advanced ToolTip System",
                    Message = isAr
                        ? "مفعل — بطاقات التلميح العائمة الناعمة وتلميحات الشريط الجانبي"
                        : "Active — Soft floating tooltips & configurable sidebar tips",
                    IsSuccess = true
                },
                new()
                {
                    FileName = isAr ? "09 • الشريط الجانبي المرن المتحرك" : "09 • Unified Animated Sidebar",
                    Message = isAr
                        ? $"مفعل — الحالة: {(sidebarExpanded ? "مفتوح" : "مغلق")} • التلميح: {(tipMode == SidebarTipMode.WithArrow ? "بسهم" : "بدون سهم")}"
                        : $"Active — State: {(sidebarExpanded ? "Expanded" : "Collapsed")} • ToolTip: {tipMode}",
                    IsSuccess = true
                },
                new()
                {
                    FileName = isAr ? "10 • النوافذ المستقلة (MsgBox و ReportWindow)" : "10 • Standalone Windows",
                    Message = isAr
                        ? "مفعل — نوافذ تشخيص ورسائل موحدة مع الثيم واللغة"
                        : "Active — Theme & language synced MsgBox and ReportWindow",
                    IsSuccess = true
                }
            };

            string settingsFolder = System.IO.Path.GetDirectoryName(LumoraCore.GetSettingsFilePath("LumoraApp")) ?? "";

            LumoraCore.ShowReport(
                items: items,
                title: isAr ? "تقرير فحص البنية المعمارية (10 أقسام)" : "Architecture Diagnostics Report (10 Sections)",
                outputFolder: settingsFolder,
                outputFolderLabel: isAr ? "فتح مجلد الإعدادات" : "Open Settings Folder",
                outputFolderToolTip: isAr
                    ? $"فتح مجلد حفظ ملف الإعدادات ({settingsFolder})"
                    : $"Open saved settings folder ({settingsFolder})",
                owner: Window.GetWindow(this));
            StatusMessage?.Invoke(IsArabic
                ? "الحالة: تم إغلاق نافذة تقرير العمليات المدمجة (ReportWindow)."
                : "Status: ReportWindow closed.");
        }

        private void btnSystemMsg_Click(object sender, RoutedEventArgs e)
        {
            var owner = Window.GetWindow(this);
            var result = owner != null
                ? MessageBox.Show(
                    owner,
                    IsArabic ? "هذه رسالة نظام قياسية عادية (System MessageBox) للمقارنة." : "This is a standard Win32 System MessageBox for comparison.",
                    IsArabic ? "رسالة النظام" : "System Message",
                    MessageBoxButton.OKCancel,
                    MessageBoxImage.Information)
                : MessageBox.Show(
                    IsArabic ? "هذه رسالة نظام قياسية عادية (System MessageBox) للمقارنة." : "This is a standard Win32 System MessageBox for comparison.",
                    IsArabic ? "رسالة النظام" : "System Message",
                    MessageBoxButton.OKCancel,
                    MessageBoxImage.Information);

            StatusMessage?.Invoke(IsArabic
                ? $"الحالة: تم إغلاق رسالة النظام بنتيجة: [{result}]."
                : $"Status: System MessageBox closed with result: [{result}].");
        }

        private void btnNormalAction_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Content is string label)
                StatusMessage?.Invoke(IsArabic ? $"الحالة: تم تنفيذ إجراء [{label}] بنجاح." : $"Status: Executed [{label}] successfully.");
            else
                StatusMessage?.Invoke(IsArabic ? "الحالة: تم النقر على الزر بنجاح." : "Status: Button clicked successfully.");
        }

        private void DropdownItem_Click(object sender, RoutedEventArgs e)
        {
            if (sender is MenuItem item)
                StatusMessage?.Invoke(IsArabic ? $"الحالة: تم اختيار [{item.Header}] من القائمة." : $"Status: Selected [{item.Header}] from menu.");
        }
    }
}
