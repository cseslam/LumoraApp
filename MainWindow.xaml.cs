using System;
using System.Windows;
using System.Windows.Controls;
using Lumora.Wpf;
using LumoraApp.Models;
using LumoraApp.Views;

namespace LumoraApp
{
    public partial class MainWindow : Window
    {
        private LumoraCore.LumoraTrayIcon? _tray;
        private Action<string>? _langChangedHandler;
        private Action<LumoraCore.ThemeMode>? _themeChangedHandler;
        private bool _isSyncingUiState;

        private readonly DemoView _demoView;
        private readonly SidebarView _sidebarView;
        private readonly ArchitectureView _architectureView;
        private readonly IconsView _iconsView;
        private readonly AboutView _aboutView;

        private const string MitLicenseText =
@"MIT License

Copyright (c) 2026 Eslam Abdelaziz Elsayed Abdallah (Lumora)

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the ""Software""), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED ""AS IS"", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
SOFTWARE.";

        public MainWindow()
        {
            App.EnsureSettingsLoaded();
            var settings = App.Settings;

            InitializeComponent();

            // 1. TitleBar and Modern Focus are wired automatically via LumoraWindowStyle & LumoraFrame in MainWindow.xaml
            // Apply saved TitleBar customization modes before Show()
            LumoraCore.ConfigureWindow(this,
                captionButtonMode: settings.CaptionButtonMode,
                appMenuMode: settings.AppMenuMode);

            // 1.b Restore and persist window size, position, and maximized state (JSON Persistence Service)
            LumoraCore.AttachWindowPersistence(this, settings.Window, App.SaveSettings);

            // 2. Attach animated collapsible Sidebar (Section 09)
            LumoraCore.AttachSidebar(SidebarBorder, SidebarCol, BtnHamburger,
                collapsedWidth: 52,
                expandedWidth: 168,
                durationMs: 200,
                startExpanded: settings.IsSidebarExpanded,
                toolTipStyle: settings.SidebarToolTipMode,
                selectionStyle: settings.SidebarSelectionMode);

            // 3. Initialize independent views (UserControls under Views/)
            _demoView = new DemoView();
            _sidebarView = new SidebarView();
            _architectureView = new ArchitectureView();
            _iconsView = new IconsView();
            _aboutView = new AboutView();

            _sidebarView.AttachTargetSidebar(SidebarBorder);

            void SetStatus(string message)
            {
                if (txtStatus != null) txtStatus.Text = message;
            }

            _demoView.StatusMessage += SetStatus;
            _demoView.OpenModalRequested += () =>
            {
                testModal.Show();
                SetStatus(IsArabic
                    ? "الحالة: تم فتح الحوار المنبثق الداخلي (ModalDialog). جرّب السحب أو التحجيم بالزاوية."
                    : "Status: Opened ModalDialog. Try dragging or resizing from the corner grip.");
            };
            _demoView.TrayVisibilityChanged += visible =>
            {
                if (_tray != null) _tray.Visible = visible;
                App.Settings.ShowTrayIcon = visible;
                App.SaveSettings();
            };

            _sidebarView.StatusMessage += SetStatus;
            _iconsView.StatusMessage += SetStatus;
            _aboutView.StatusMessage += SetStatus;
            _aboutView.ViewLicenseRequested += () =>
            {
                TxtLicenseFull.Text = MitLicenseText;
                licenseModal.Show();
                SetStatus(IsArabic
                    ? "الحالة: عرض نص ترخيص MIT المفتوح."
                    : "Status: Viewing full MIT License notice.");
            };

            BtnHamburger.Click += (_, _) =>
            {
                _sidebarView.SyncExpandToggle();
                if (SidebarBorder != null)
                {
                    App.Settings.IsSidebarExpanded = SidebarHelper.GetIsExpanded(SidebarBorder);
                    App.SaveSettings();
                }
            };

            // 4. Attach System Tray icon and default context menu (Section 04)
            _tray = LumoraCore.AttachTrayIcon(this, tooltip: "LumoraApp Template", closeToTray: true, checkStartupLaunch: true);
            if (_tray != null)
                _tray.Visible = settings.ShowTrayIcon;

            if (App.LoadedSettingsFromDisk)
            {
                if (LumoraCore.IsStartupWithWindows() != settings.AutoStartup)
                    LumoraCore.SetStartupWithWindows(settings.AutoStartup, args: "--startup");
            }
            else
            {
                settings.AutoStartup = LumoraCore.IsStartupWithWindows();
                App.SaveSettings();
            }

            // Sync more-menu width when CaptionButtonMode changes so it aligns right inside the window edge
            SyncTitleMoreMenuWidth();
            System.ComponentModel.DependencyPropertyDescriptor
                .FromProperty(LumoraCore.CaptionButtonModeProperty, typeof(Window))
                .AddValueChanged(this, (_, _) => SyncTitleMoreMenuWidth());

            // 5. Apply initial language, theme, and sync shell states
            ApplyShowcaseLanguage(LumoraCore.CurrentLanguage);
            SyncShellControlStates();

            _langChangedHandler = lang =>
            {
                App.Settings.Language = LumoraCore.CurrentLanguageMode;
                App.SaveSettings();
                ApplyShowcaseLanguage(lang);
                SyncShellControlStates();
            };
            _themeChangedHandler = mode =>
            {
                App.Settings.Theme = mode;
                App.SaveSettings();
                SyncShellControlStates();
            };

            LumoraCore.LanguageChanged += _langChangedHandler;
            LumoraCore.ThemeChanged += _themeChangedHandler;
            Closed += (_, _) =>
            {
                if (_langChangedHandler != null)
                    LumoraCore.LanguageChanged -= _langChangedHandler;
                if (_themeChangedHandler != null)
                    LumoraCore.ThemeChanged -= _themeChangedHandler;
                App.SaveSettings();
            };
        }

        private bool IsArabic => LumoraCore.CurrentLanguage.Equals("ar", StringComparison.OrdinalIgnoreCase);

        private void SyncShellControlStates()
        {
            _isSyncingUiState = true;
            try
            {
                var settings = App.Settings;
                bool isAr = IsArabic;
                bool trayVisible = _tray?.Visible ?? settings.ShowTrayIcon;
                bool startupOn = LumoraCore.IsStartupWithWindows();

                _demoView.SyncControls(trayVisible, startupOn, isAr);
                _sidebarView.SyncControls(isAr);

                string resolvedNavKey = settings.ActiveNavKey switch
                {
                    "NavShowcase" => "NavDemo",
                    "NavSidebarLab" => "NavSidebar",
                    "NavGuide" => "NavArchitecture",
                    "NavInfo" => "NavAbout",
                    _ => settings.ActiveNavKey
                };

                if (!string.IsNullOrEmpty(resolvedNavKey) && FindName(resolvedNavKey) is RadioButton savedNav)
                {
                    savedNav.IsChecked = true;
                    SwitchActivePage(savedNav);
                }
                else if (PageHost.Content == null)
                {
                    PageHost.Content = _demoView;
                }
            }
            finally
            {
                _isSyncingUiState = false;
            }
        }

        private void NavBtn_Checked(object sender, RoutedEventArgs e)
        {
            if (PageHost == null || _demoView == null) return;
            if (sender is not RadioButton rb) return;

            SwitchActivePage(rb);
            MainContentScroll?.ScrollToTop();

            if (!_isSyncingUiState && !string.IsNullOrEmpty(rb.Name))
            {
                App.Settings.ActiveNavKey = rb.Name;
                App.SaveSettings();
            }

            if (_isSyncingUiState || txtStatus == null) return;
            if (sender == NavDemo)
                txtStatus.Text = IsArabic ? "الحالة: عرض صفحة العرض التجريبي للمكونات." : "Status: Viewing interactive Component Demo.";
            else if (sender == NavSidebar)
                txtStatus.Text = IsArabic ? "الحالة: إعدادات الشريط الجانبي وأزرار الحركة." : "Status: Viewing Sidebar customization and motion controls.";
            else if (sender == NavArchitecture)
                txtStatus.Text = IsArabic ? "الحالة: استعراض البنية المعمارية ذات الأقسام الـ 10 في LumoraWpf." : "Status: Viewing LumoraWpf 10-section Architecture overview.";
            else if (sender == NavIcons)
                txtStatus.Text = IsArabic ? "الحالة: تصفح ونسخ قوالب الأيقونات المتجهة المفتوحة المصدر." : "Status: Browsing & copying open-source vector Path icons.";
            else if (sender == NavAbout)
                txtStatus.Text = IsArabic ? "الحالة: معلومات حول البرنامج وبيانات المطوّر والترخيص." : "Status: Viewing About application info, developer details, and MIT attribution.";
        }

        private void SwitchActivePage(RadioButton activeNav)
        {
            if (PageHost == null || _demoView == null) return;

            if (activeNav == NavSidebar) PageHost.Content = _sidebarView;
            else if (activeNav == NavArchitecture) PageHost.Content = _architectureView;
            else if (activeNav == NavIcons) PageHost.Content = _iconsView;
            else if (activeNav == NavAbout) PageHost.Content = _aboutView;
            else PageHost.Content = _demoView;
        }

        private void ApplyShowcaseLanguage(string lang)
        {
            bool isAr = lang.Equals("ar", StringComparison.OrdinalIgnoreCase);
            var res = Application.Current?.Resources ?? Resources;

            if (isAr)
            {
                res["app_WindowTitle"] = "Lumora";
                res["app_NavMenu"] = "القائمة";
                res["app_NavDemo"] = "العرض التجريبي";
                res["app_NavSidebar"] = "الشريط الجانبي";
                res["app_NavArchitecture"] = "البنية المعمارية";
                res["app_NavIcons"] = "مكتبة الأيقونات";
                res["app_NavAbout"] = "حول البرنامج";
                res["app_NavExit"] = "خروج نهائي";

                res["app_TagShell"] = "العنوان + اللغات + الثيمات + شريط المهام";
                res["app_TagModals"] = "سحب وحصر أبعاد + تحجيم زاوي + نوافذ مستقلة";
                res["app_TagControls"] = "عناصر الإدخال + القوائم + الجداول والقوائم المنحنية";
                res["app_TagFocus"] = "الفوكس العصري واستعادة التركيز";

                res["app_LblLang"] = "اللغة";
                res["app_LblTheme"] = "الثيم";
                res["app_LblSystem"] = "النظام";
                res["app_LblLight"] = "فاتح";
                res["app_LblDark"] = "داكن";
                res["app_LblTray"] = "شريط المهام";
                res["app_LblStartup"] = "الإقلاع التلقائي";
                res["app_LblCaptionStyle"] = "أزرار التحكم";
                res["app_LblClassic"] = "كلاسيكي";
                res["app_LblRounded"] = "منحني";
                res["app_LblAppMenu"] = "قائمة الشريط";
                res["app_LblNone"] = "بدون";
                res["app_LblIconArrow"] = "سهم";
                res["app_LblDots"] = "نقاط";
                res["app_StateVisible"] = "ظاهرة";
                res["app_StateHidden"] = "مخفية";
                res["app_StateEnabled"] = "مفعّل";
                res["app_StateDisabled"] = "معطّل";

                res["app_TipLang"] = "تبديل لغة الواجهة واتجاه RTL / LTR تلقائياً";
                res["app_TipTheme"] = "تبديل لوحة الألوان وتحديث إطار النافذة لحظياً";
                res["app_TipCaptionStyle"] = "تبديل شكل أزرار شريط العنوان بين النمط الكلاسيكي والمنحني";
                res["app_TipAppMenu"] = "اختيار شكل قائمة بداية شريط العنوان: بدون، أيقونة + سهم، أو ثلاث نقاط";
                res["app_TipTray"] = "إظهار أو إخفاء الأيقونة في شريط المهام";
                res["app_TipStartup"] = "تفعيل أو تعطيل التشغيل بالخلفية مع بدء الويندوز";

                res["app_BtnModal"] = "حوار داخلي";
                res["app_SubModal"] = "بطاقة ModalDialog";
                res["app_BtnMsgBox"] = "رسالة Lumora";
                res["app_SubMsgBox"] = "نافذة MsgBox عصرية";
                res["app_BtnReport"] = "تقرير العمليات";
                res["app_SubReport"] = "نافذة ReportWindow";
                res["app_BtnSysMsg"] = "رسالة النظام";
                res["app_SubSysMsg"] = "Win32 القياسية";
                res["app_TipModal"] = "فتح بطاقة ModalDialog محصورة وقابلة للسحب والتحجيم";
                res["app_TipMsgBox"] = "عرض نافذة MsgBox العصرية بديل رسالة النظام";
                res["app_TipReport"] = "فتح نافذة ReportWindow لعرض نتائج الفحص";
                res["app_TipSysMsg"] = "عرض رسالة ويندوز القياسية للمقارنة";

                res["app_TxtDemo"] = "حقل نصي قياسي — جرّب النقر بالزر الأيمن";
                res["app_TipTxtDemo"] = "يفتح قائمة السياق العصرية ثنائية اللغة";
                res["app_TipTxtKey"] = "حقل محمي لاتجاه LTR للرموز ومفاتيح التفعيل";
                res["app_ChkAutoSync"] = "تفعيل المزامنة التلقائية";
                res["app_BtnSave"] = "حفظ التغييرات";
                res["app_TipSave"] = "تطبيق وحفظ الإعدادات الحالية";
                res["app_BtnOptions"] = "خيارات";
                res["app_TipOptions"] = "قائمة منسدلة عصرية بأيقونات";
                res["app_MenuRefresh"] = "تحديث القائمة";
                res["app_MenuExport"] = "تصدير البيانات";
                res["app_MenuReset"] = "إعادة تعيين";
                res["app_BtnRows"] = _demoView.GetRowsButtonLabel(true);
                res["app_TipRows"] = "تبديل عدد الصفوف لاختبار ظهور واختفاء شريط التمرير وتجاوب الأعمدة";

                res["app_FocusHint"] = "اضغط Tab للتنقل بإطار تركيز عصري، أو انقر بالخارج لإلغائه تلقائياً.";
                res["app_BtnPrev"] = "السابق";
                res["app_BtnNext"] = "التالي";
                res["app_BtnApply"] = "تطبيق";
                res["app_BtnDisabled"] = "غير متاح";
                res["app_StatusReady"] = "الحالة: قالب LumoraWpf جاهز للاختبار. اختر أي عنصر لتجربته.";

                res["app_LabSidebarTitle"] = "إعدادات وتخصيص الشريط الجانبي (القسم 9)";
                res["app_LabExpandTitle"] = "توسيع / طي الشريط الجانبي";
                res["app_LabExpandDesc"] = "يتحكم في عرض الشريط الجانبي بانسيابية بين وضع الأيقونات (52px) ووضع التسميات (168px)";
                res["app_LabToolTipTitle"] = "نمط تلميحات الشريط الجانبي";
                res["app_LabToolTipDesc"] = "التبديل بين التلميح المزود بسهم توجيهي (الافتراضي) أو التلميح الناعم بدون سهم";
                res["app_LabTipArrow"] = "بسهم";
                res["app_LabTipPlain"] = "بدون سهم";
                res["app_LabSelTitle"] = "نمط تمييز العنصر النشط";
                res["app_LabSelDesc"] = "التبديل بين شريط المؤشر الجانبي مع التظليل (الافتراضي) أو التظليل فقط";
                res["app_LabSelBar"] = "شريط + تظليل";
                res["app_LabSelFill"] = "تظليل فقط";
                res["app_LabMotionTitle"] = "أزرار التبديل الثلاثية — كثافة المعاينة (القسم 6)";
                res["app_LabSegDesc"] = "تدعم أزرار التبديل المتحركة 3 خيارات مع انعكاس تلقائي للاتجاه — بدّل الخيار لمشاهدة تغيّر الحشوة والتباعد في بطاقات المعاينة بالأسفل:";
                res["app_LabModeAuto"] = "تلقائي";
                res["app_LabModeCompact"] = "مضغوط";
                res["app_LabModeWide"] = "واسع";
                res["app_LabDemoCard1"] = "كارت المعاينة 1";
                res["app_LabDemoCard2"] = "كارت المعاينة 2";
                res["app_LabDemoCard3"] = "كارت المعاينة 3";
                res["app_LabDemoSub"] = "مسافات وحشوة متجاوبة";

                res["app_GuideTitle"] = "البنية المعمارية لقالب LumoraWpf (الأقسام الـ 10)";
                res["app_GuideSub"] = "مكتبة جاهزة لإعادة الاستخدام عبر مجلد LumoraWpf — استدعاء مباشر وموحد لكل العناصر والنوافذ";

                res["app_ModalTitle"] = "بطاقة حوار داخلية (ModalDialog)";
                res["app_ModalHeader"] = "مرحباً بك في الحوار المنبثق المودرن (ModalDialog)!";
                res["app_ModalBody"] = "• يمكنك سحب البطاقة من شريط العنوان بحرية مع حصرها تلقائياً داخل حدود النافذة.\n• يمكنك سحب مقبض التحجيم الزاوي لتغيير أبعادها بحرية.\n• اضغط Escape أو زر (✕) للإغلاق السريع واستعادة التركيز التلقائي النظيف.";

                res["app_InfoVersion"] = "v1.0.0";
                res["app_InfoReleaseDate"] = "نوفمبر 2026";
                res["app_InfoBadgeOss"] = "مفتوح المصدر • MIT";
                res["app_InfoDesc"] = "مكتبة وقالب WPF حديثة ومتكاملة مجانية للاستخدام العام — تدعم الثيمات الفاتحة والداكنة والتدويل RTL / LTR والنوافذ والأشرطة المخصصة.";
                res["app_InfoCopyright"] = "© 2026 إسلام عبدالعزيز السيد عبدالله (Lumora) — متاح للاستخدام العام مع الإسناد";
                res["app_InfoDevTag"] = "المطوّر والإسناد";
                res["app_InfoDevName"] = "إسلام عبدالعزيز السيد عبدالله";
                res["app_InfoDevRole"] = "مطور برمجيات وخبير تطبيقات \u200E.NET / WPF";
                res["app_InfoSiteLabel"] = "الموقع";
                res["app_InfoEmailLabel"] = "البريد";
                res["app_InfoGitHubLabel"] = "GitHub";
                res["app_InfoFacebookLabel"] = "Facebook";
                res["app_InfoTipWebsite"] = "موقع Lumora";
                res["app_InfoTipEmail"] = "البريد الإلكتروني للدعم والتواصل";
                res["app_InfoLicTag"] = "الترخيص المفتوح وإعادة النشر";
                res["app_InfoPermFreeTitle"] = "استخدام عام ومجاني بالكامل";
                res["app_InfoPermFreeDesc"] = "يحق لأي مطور أخذ الأكواد أو نقل أي جزء منها واستخدامه مجاناً في مشاريع شخصية أو تجارية.";
                res["app_InfoPermModTitle"] = "حرية التعديل والتخصيص";
                res["app_InfoPermModDesc"] = "يمكنك تعديل الأنماط والمحركات وتكييفها بحرية تامة لتناسب متطلبات مشروعك.";
                res["app_InfoPermAttrTitle"] = "الإسناد عند إعادة النشر";
                res["app_InfoPermAttrDesc"] = "عند إعادة نشر القالب أو توزيع أجزاء منه، يُرجى الإبقاء على إشعار الرخصة وذكر إسناده إلى: إسلام عبدالعزيز السيد عبدالله (Lumora).";
                res["app_InfoBtnViewLic"] = "عرض نص الرخصة (MIT)";
                res["app_InfoBtnCopyAttr"] = "نسخ إشعار الإسناد";
                res["app_InfoLicModalTitle"] = "نص ترخيص MIT — LumoraWpf";
                res["app_InfoBtnCopyFullLic"] = "نسخ النص الكامل";
                res["app_InfoClose"] = "إغلاق";

                res["app_IconsTitle"] = "معرض الأيقونات الجاهزة (Open Source)";
                res["app_IconsSub"] = "مرجع موحّد لرسومات Path و Geometry مرتبة ومصنفة وجاهزة للنسخ الفوري.";
                res["app_IconsSearchHint"] = "ابحث باسم الأيقونة، المعرف، Fill أو Stroke أو Composite...";
                res["app_IconsCatAll"] = "الكل";
                res["app_IconsCatNav"] = "التنقل والتخطيط";
                res["app_IconsCatWindow"] = "النافذة والخروج";
                res["app_IconsCatActions"] = "الإجراءات والملفات";
                res["app_IconsCatStatus"] = "الحالة والثيمات";
                res["app_IconsCatSocial"] = "التواصل والمطوّر";
                res["app_IconsEmpty"] = "لا توجد أيقونات مطابقة لبحثك الحالي.";
                res["app_IconsCount"] = $"{IconCatalog.All.Count} أيقونة";
                res["app_IconsClearSearch"] = "مسح البحث";
                res["app_IconsCollapseAll"] = "طي الكل";
                res["app_IconsExpandAll"] = "فتح الكل";
                res["app_TipTitleMore"] = "قائمة شريط العنوان السريعة";
                res["app_MenuToggleSidebar"] = "طي / توسيع الشريط الجانبي";
                res["app_MenuTheme"] = "الثيم";
                res["app_MenuLanguage"] = "اللغة";
                res["app_MenuTopmost"] = "تثبيت فوق النوافذ";
                res["app_MenuHideToTray"] = "إخفاء لشريط المهام";
                res["app_MenuReport"] = "تقرير العمليات";
            }
            else
            {
                res["app_WindowTitle"] = "Lumora";
                res["app_NavMenu"] = "Menu";
                res["app_NavDemo"] = "Demo";
                res["app_NavSidebar"] = "Sidebar";
                res["app_NavArchitecture"] = "Architecture";
                res["app_NavIcons"] = "Icons";
                res["app_NavAbout"] = "About";
                res["app_NavExit"] = "Exit App";

                res["app_TagShell"] = "TitleBar + Languages + Themes + System Tray";
                res["app_TagModals"] = "Popups & Modals + Drag & Resize + Standalone Windows";
                res["app_TagControls"] = "Inputs + Dropdown Menus + Rounded Tables & Lists";
                res["app_TagFocus"] = "Modern Focus Engine & Clean Restoration";

                res["app_LblLang"] = "Language";
                res["app_LblTheme"] = "Theme";
                res["app_LblSystem"] = "System";
                res["app_LblLight"] = "Light";
                res["app_LblDark"] = "Dark";
                res["app_LblTray"] = "System Tray";
                res["app_LblStartup"] = "Auto Startup";
                res["app_LblCaptionStyle"] = "Caption Buttons";
                res["app_LblClassic"] = "Classic";
                res["app_LblRounded"] = "Rounded";
                res["app_LblAppMenu"] = "App Menu";
                res["app_LblNone"] = "None";
                res["app_LblIconArrow"] = "Arrow";
                res["app_LblDots"] = "Dots";
                res["app_StateVisible"] = "Visible";
                res["app_StateHidden"] = "Hidden";
                res["app_StateEnabled"] = "Enabled";
                res["app_StateDisabled"] = "Disabled";

                res["app_TipLang"] = "Switch interface language and automatic RTL / LTR direction";
                res["app_TipTheme"] = "Toggle theme palette with instant window border sync";
                res["app_TipCaptionStyle"] = "Switch TitleBar caption buttons between full-height Classic and Rounded inset";
                res["app_TipAppMenu"] = "Switch TitleBar AppMenu style: None, Icon + Arrow, or Leading 3-Dots";
                res["app_TipTray"] = "Show or hide the System Tray icon";
                res["app_TipStartup"] = "Enable or disable background launch with Windows";

                res["app_BtnModal"] = "In-Window Modal";
                res["app_SubModal"] = "ModalDialog Card";
                res["app_BtnMsgBox"] = "Lumora MsgBox";
                res["app_SubMsgBox"] = "Rounded Dialog";
                res["app_BtnReport"] = "Operations Report";
                res["app_SubReport"] = "ReportWindow View";
                res["app_BtnSysMsg"] = "System Message";
                res["app_SubSysMsg"] = "Standard Win32";
                res["app_TipModal"] = "Open clamped draggable and corner-resizable ModalDialog";
                res["app_TipMsgBox"] = "Show custom rounded Lumora MsgBox dialog";
                res["app_TipReport"] = "Open built-in ReportWindow diagnostics viewer";
                res["app_TipSysMsg"] = "Show standard Win32 MessageBox for comparison";

                res["app_TxtDemo"] = "Standard TextBox — Try right-clicking here";
                res["app_TipTxtDemo"] = "Opens bilingual modern context menu";
                res["app_TipTxtKey"] = "LTR-protected input for keys and serial codes";
                res["app_ChkAutoSync"] = "Enable automatic sync";
                res["app_BtnSave"] = "Save Changes";
                res["app_TipSave"] = "Apply and save current settings";
                res["app_BtnOptions"] = "Options";
                res["app_TipOptions"] = "Modern dropdown menu with vector icons";
                res["app_MenuRefresh"] = "Refresh List";
                res["app_MenuExport"] = "Export Data";
                res["app_MenuReset"] = "Reset Defaults";
                res["app_BtnRows"] = _demoView.GetRowsButtonLabel(false);
                res["app_TipRows"] = "Toggle row count to test scrollbar visibility and column auto-fit";

                res["app_FocusHint"] = "Press Tab for rounded modern focus glow, or click outside to clear.";
                res["app_BtnPrev"] = "Previous";
                res["app_BtnNext"] = "Next";
                res["app_BtnApply"] = "Apply";
                res["app_BtnDisabled"] = "Disabled";
                res["app_StatusReady"] = "Status: LumoraWpf showcase is ready. Interact with any component.";

                res["app_LabSidebarTitle"] = "Sidebar Customization & Modes (Section 9)";
                res["app_LabExpandTitle"] = "Expand / Collapse Sidebar";
                res["app_LabExpandDesc"] = "Smoothly animates sidebar width between Icon Rail (52px) and Labeled (168px) modes";
                res["app_LabToolTipTitle"] = "Sidebar ToolTip Style";
                res["app_LabToolTipDesc"] = "Switch between pointer arrow card (Default) and plain floating card without arrow";
                res["app_LabTipArrow"] = "With Arrow";
                res["app_LabTipPlain"] = "No Arrow";
                res["app_LabSelTitle"] = "Active Selection Indicator Style";
                res["app_LabSelDesc"] = "Switch between vertical Accent bar + highlight pill (Default) or highlight pill only";
                res["app_LabSelBar"] = "Bar + Pill";
                res["app_LabSelFill"] = "Pill Only";
                res["app_LabMotionTitle"] = "3-Option SegmentedSwitch — Layout Density (Section 6)";
                res["app_LabSegDesc"] = "Supports 3 animated options with automatic RTL mirroring — switch modes to preview live card padding and spacing:";
                res["app_LabModeAuto"] = "Auto";
                res["app_LabModeCompact"] = "Compact";
                res["app_LabModeWide"] = "Wide";
                res["app_LabDemoCard1"] = "Preview Card 1";
                res["app_LabDemoCard2"] = "Preview Card 2";
                res["app_LabDemoCard3"] = "Preview Card 3";
                res["app_LabDemoSub"] = "Responsive padding & gap";

                res["app_GuideTitle"] = "LumoraWpf Modular Architecture (10 Sections)";
                res["app_GuideSub"] = "Drop-in reusable WPF library folder (LumoraWpf) with unified APIs for every shell and UI feature";

                res["app_ModalTitle"] = "In-Window Modal (ModalDialog)";
                res["app_ModalHeader"] = "Welcome to the Modern ModalDialog!";
                res["app_ModalBody"] = "• Drag freely from the header bar with automatic viewport clamping.\n• Drag the bottom corner grip to resize smoothly within window bounds.\n• Press Escape or (✕) to close and restore clean focus automatically.";

                res["app_InfoVersion"] = "v1.0.0";
                res["app_InfoReleaseDate"] = "Nov 2026";
                res["app_InfoBadgeOss"] = "Open Source • MIT";
                res["app_InfoDesc"] = "Free and open-source modern WPF UI & shell framework for public use — Dark/Light themes, RTL/LTR localization, custom TitleBar, dialogs, and animated sidebar.";
                res["app_InfoCopyright"] = "© 2026 Eslam Abdelaziz Elsayed Abdallah (Lumora) — Free for public use with attribution";
                res["app_InfoDevTag"] = "Developer & Attribution";
                res["app_InfoDevName"] = "Eslam Abdelaziz Elsayed Abdallah";
                res["app_InfoDevRole"] = "Software Developer & .NET / WPF Specialist";
                res["app_InfoSiteLabel"] = "Website";
                res["app_InfoEmailLabel"] = "Email";
                res["app_InfoGitHubLabel"] = "GitHub";
                res["app_InfoFacebookLabel"] = "Facebook";
                res["app_InfoTipWebsite"] = "Lumora Website";
                res["app_InfoTipEmail"] = "Support & Contact Email";
                res["app_InfoLicTag"] = "Open Source License & Redistribution";
                res["app_InfoPermFreeTitle"] = "Free & Public Use";
                res["app_InfoPermFreeDesc"] = "Anyone may freely use, copy, and reuse parts of the code in personal or commercial projects at zero cost.";
                res["app_InfoPermModTitle"] = "Modify & Customize Freely";
                res["app_InfoPermModDesc"] = "Feel free to adapt, extend, and customize the styles and engines to match your own application design.";
                res["app_InfoPermAttrTitle"] = "Attribution on Redistribution";
                res["app_InfoPermAttrDesc"] = "When republishing or redistributing the template or substantial portions, retain the license notice and credit: Eslam Abdelaziz Elsayed Abdallah (Lumora).";
                res["app_InfoBtnViewLic"] = "View MIT License";
                res["app_InfoBtnCopyAttr"] = "Copy Attribution";
                res["app_InfoLicModalTitle"] = "MIT License Text — LumoraWpf";
                res["app_InfoBtnCopyFullLic"] = "Copy Full Text";
                res["app_InfoClose"] = "Close";

                res["app_IconsTitle"] = "Open Source Vector Icons Gallery";
                res["app_IconsSub"] = "Unified catalog of Path & Geometry vector icons — sorted, categorized, and ready to copy.";
                res["app_IconsSearchHint"] = "Search by name, ID, Fill, Stroke, or Composite...";
                res["app_IconsCatAll"] = "All";
                res["app_IconsCatNav"] = "Navigation & Layout";
                res["app_IconsCatWindow"] = "Window & Exit";
                res["app_IconsCatActions"] = "Actions & Files";
                res["app_IconsCatStatus"] = "Status & Themes";
                res["app_IconsCatSocial"] = "Social & Links";
                res["app_IconsEmpty"] = "No icons match your current filter.";
                res["app_IconsCount"] = $"{IconCatalog.All.Count} icons";
                res["app_IconsClearSearch"] = "Clear search";
                res["app_IconsCollapseAll"] = "Collapse All";
                res["app_IconsExpandAll"] = "Expand All";
                res["app_TipTitleMore"] = "Quick TitleBar Menu";
                res["app_MenuToggleSidebar"] = "Toggle Sidebar";
                res["app_MenuTheme"] = "Theme";
                res["app_MenuLanguage"] = "Language";
                res["app_MenuTopmost"] = "Always on Top";
                res["app_MenuHideToTray"] = "Hide to Tray";
                res["app_MenuReport"] = "Operations Report";
            }

            _demoView.ApplyLanguage(isAr);
            _architectureView.ApplyLanguage(isAr);
            _iconsView.RefreshIconsGallery();
            _sidebarView.RefreshDensityMetrics(isAr);
        }

        private void AppMenu_Opened(object sender, RoutedEventArgs e)
        {
            if (sender is not DependencyObject root) return;
            MenuItem? FindMenu(string name) => LogicalTreeHelper.FindLogicalNode(root, name) as MenuItem ?? FindName(name) as MenuItem;

            if (FindMenu("mnuThemeSystem") is { } thSys) thSys.IsChecked = LumoraCore.CurrentTheme == LumoraCore.ThemeMode.System;
            if (FindMenu("mnuThemeLight") is { } thLight) thLight.IsChecked = LumoraCore.CurrentTheme == LumoraCore.ThemeMode.Light;
            if (FindMenu("mnuThemeDark") is { } thDark) thDark.IsChecked = LumoraCore.CurrentTheme == LumoraCore.ThemeMode.Dark;

            string langMode = LumoraCore.CurrentLanguageMode;
            if (FindMenu("mnuLangSystem") is { } lgSys) lgSys.IsChecked = langMode.Equals("system", StringComparison.OrdinalIgnoreCase);
            if (FindMenu("mnuLangAr") is { } lgAr) lgAr.IsChecked = langMode.Equals("ar", StringComparison.OrdinalIgnoreCase);
            if (FindMenu("mnuLangEn") is { } lgEn) lgEn.IsChecked = langMode.Equals("en", StringComparison.OrdinalIgnoreCase);
        }

        private void AppMenuToggleSidebar_Click(object sender, RoutedEventArgs e)
        {
            if (SidebarBorder == null) return;
            LumoraCore.ToggleSidebar(SidebarBorder);
            _sidebarView.SyncExpandToggle();
            App.Settings.IsSidebarExpanded = SidebarHelper.GetIsExpanded(SidebarBorder);
            App.SaveSettings();
        }

        private void AppMenuTheme_Click(object sender, RoutedEventArgs e)
        {
            if (sender is MenuItem mi && mi.Tag is string tag && Enum.TryParse<LumoraCore.ThemeMode>(tag, out var mode))
            {
                LumoraCore.ApplyTheme(mode);
            }
        }

        private void AppMenuLang_Click(object sender, RoutedEventArgs e)
        {
            if (sender is MenuItem mi && mi.Tag is string lang)
            {
                LumoraCore.ApplyLanguage(lang);
            }
        }

        private void AppMenuAbout_Click(object sender, RoutedEventArgs e)
        {
            if (NavAbout != null)
            {
                NavAbout.IsChecked = true;
            }
        }

        private void btnTitleMoreMenu_Opened(object sender, RoutedEventArgs e)
        {
            if (sender is not DependencyObject root) return;
            MenuItem? FindMenu(string name) => LogicalTreeHelper.FindLogicalNode(root, name) as MenuItem ?? FindName(name) as MenuItem;

            if (FindMenu("mnuTitleTopmost") is { } miTop)
                miTop.IsChecked = Topmost;
            if (FindMenu("mnuTitleHideTray") is { } miTray)
                miTray.IsEnabled = _tray != null && _tray.Visible;
        }

        private void btnTitleTopmost_Click(object sender, RoutedEventArgs e)
        {
            Topmost = !Topmost;
            txtStatus.Text = IsArabic
                ? $"الحالة: تم {(Topmost ? "تثبيت" : "إلغاء تثبيت")} النافذة فوق النوافذ من شريط العنوان."
                : $"Status: Always on Top {(Topmost ? "enabled" : "disabled")} from TitleBar.";
        }

        private void btnTitleHideTray_Click(object sender, RoutedEventArgs e)
        {
            if (_tray == null || !_tray.Visible) return;
            Hide();
            txtStatus.Text = IsArabic
                ? "الحالة: تم إخفاء النافذة إلى شريط المهام."
                : "Status: Window hidden to system tray.";
        }

        private void btnTitleReport_Click(object sender, RoutedEventArgs e)
        {
            _demoView.ShowSampleReport();
        }

        private void SyncTitleMoreMenuWidth()
        {
            if (FindName("btnTitleMore") is Button moreBtn && moreBtn.ContextMenu != null)
            {
                moreBtn.ContextMenu.MinWidth = LumoraCore.GetCaptionButtonMode(this) == CaptionStyleMode.Rounded ? 150 : 172;
            }
        }

        private void CloseModal_Click(object sender, RoutedEventArgs e)
        {
            testModal.Close();
            txtStatus.Text = IsArabic
                ? "الحالة: تم إغلاق الحوار المنبثق واستعادة التركيز النظيف."
                : "Status: ModalDialog closed and clean focus restored.";
        }

        private void CloseLicenseModal_Click(object sender, RoutedEventArgs e)
        {
            licenseModal.Close();
        }

        private void BtnCopyLicenseText_Click(object sender, RoutedEventArgs e)
        {
            if (!App.TryCopyText(MitLicenseText))
            {
                txtStatus.Text = IsArabic
                    ? "الحالة: تعذر الوصول إلى الحافظة حاليًا."
                    : "Status: Could not access clipboard right now.";
                return;
            }
            txtStatus.Text = IsArabic
                ? "الحالة: تم نسخ نص رخصة MIT الكامل إلى الحافظة."
                : "Status: Copied full MIT License text to clipboard.";
        }

        private void btnExitApp_Click(object sender, RoutedEventArgs e)
        {
            if (WindowState == WindowState.Normal)
            {
                App.Settings.Window.Left = Left;
                App.Settings.Window.Top = Top;
                App.Settings.Window.Width = Width;
                App.Settings.Window.Height = Height;
                App.Settings.Window.IsMaximized = false;
            }
            else if (WindowState == WindowState.Maximized)
            {
                App.Settings.Window.IsMaximized = true;
                var rb = RestoreBounds;
                if (!rb.IsEmpty && rb.Width >= 200 && rb.Height >= 200)
                {
                    App.Settings.Window.Left = rb.Left;
                    App.Settings.Window.Top = rb.Top;
                    App.Settings.Window.Width = rb.Width;
                    App.Settings.Window.Height = rb.Height;
                }
            }
            App.SaveSettings();
            _tray?.Dispose();
            Application.Current.Shutdown();
        }
    }
}
