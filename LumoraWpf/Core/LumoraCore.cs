using System;
using System.ComponentModel;
using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Shell;
using System.Windows.Threading;

namespace Lumora.Wpf
{
    // =========================================================================
    // LUMORA CORE: UNIFIED SHELL ENGINE, ATTACHED OVERRIDES & MODULE HOOKS
    //
    // Architecture Legend (Closed-Circle Traceability):
    //   [CORE SHELL]    Shared window shell infrastructure (not tied to a single section).
    //   [SECTION 01..10] Integration points linked to Core/0X_*.cs and LumoraStyles.xaml [SECTION XX].
    //   [SERVICE]       Standalone JSON persistence service (independent of UI sections 01..10).
    //
    // Usage in XAML: <Window ... Style="{StaticResource LumoraWindowStyle}">
    // Per-Window XAML Overrides: lumora:LumoraCore.TitleBarHeight="44" Theme="Dark" ...
    // Global C# Defaults (App.xaml.cs): LumoraCore.ConfigureDefaults(...)
    //
    // Optional Modules without hard coupling here: 04 (Tray), 05 (Modals), 10 (Dialogs).
    // =========================================================================
    public static partial class LumoraCore
    {
        #region 1. SHARED HELPERS, TRACKING & MODULE HOOKS

        #region [CORE SHELL] Window Shell State Tracking (General)

        private static readonly DependencyProperty IsShellHookedProperty =
            DependencyProperty.RegisterAttached("IsShellHooked", typeof(bool), typeof(LumoraCore), new PropertyMetadata(false));

        private static readonly DependencyProperty IsShellAppliedProperty =
            DependencyProperty.RegisterAttached("IsShellApplied", typeof(bool), typeof(LumoraCore), new PropertyMetadata(false));

        private static readonly DependencyProperty IsAutoPersistenceAttachedProperty =
            DependencyProperty.RegisterAttached("IsAutoPersistenceAttached", typeof(bool), typeof(LumoraCore), new PropertyMetadata(false));

        public static readonly DependencyProperty HasEmbeddedFrameProperty =
            DependencyProperty.RegisterAttached("HasEmbeddedFrame", typeof(bool), typeof(LumoraCore), new PropertyMetadata(false));

        public static bool GetHasEmbeddedFrame(DependencyObject obj) => (bool)obj.GetValue(HasEmbeddedFrameProperty);
        public static void SetHasEmbeddedFrame(DependencyObject obj, bool value) => obj.SetValue(HasEmbeddedFrameProperty, value);

        private static bool _autoControlsApplied;

        #endregion

        #region [SECTION 02] Localization RTL Hook (Core/02_Localization.cs)
        static partial void TryInitContextMenuRtlFixHook();
        #endregion

        #region [SECTION 06] Enhanced Controls Hook (Core/06_Controls.cs)
        static partial void TryEnableControlsStyleHook(bool enableToolTips);
        #endregion

        #region [SECTION 07] Modern Focus Helpers & Hook (Core/07_FocusEngine.cs)

        private static readonly DependencyProperty IsFocusVisualExplicitlyNullProperty =
            DependencyProperty.RegisterAttached(
                "IsFocusVisualExplicitlyNull",
                typeof(bool?),
                typeof(LumoraCore),
                new PropertyMetadata(null));

        private static bool IsExplicitlyNullFocusStyleStatic(FrameworkElement fe)
        {
            bool? cached = (bool?)fe.GetValue(IsFocusVisualExplicitlyNullProperty);
            if (cached.HasValue)
                return cached.Value;

            bool isNull = fe.FocusVisualStyle == null;
            fe.SetValue(IsFocusVisualExplicitlyNullProperty, isNull);
            return isNull;
        }

        /// <summary>
        /// Safely restores actual focus back to a caller button upon closing a dialog or popup (so pressing Enter/Space still works),
        /// while strictly hiding the visual focus outline (FocusVisualStyle) until the user explicitly presses Tab.
        /// </summary>
        public static void RestoreFocus(UIElement? element)
        {
            if (element != null && element.Focusable && element.IsEnabled)
            {
                element.Dispatcher.BeginInvoke(DispatcherPriority.Input, () =>
                {
                    if (element is FrameworkElement callerFe && !IsExplicitlyNullFocusStyleStatic(callerFe))
                        callerFe.FocusVisualStyle = null;

                    Keyboard.ClearFocus();
                    Keyboard.Focus(element);
                });
            }
        }

        static partial void TryAttachModernFocusHook(Window window, bool enableModernStyle, bool suppressOnModalExit, bool clearOnClickAnywhere);

        #endregion

        #region [SECTION 08 / 09] ToolTip & Sidebar Pointer Sync Hooks (08_ToolTips.cs <-> 09_Sidebar.cs)

        static partial void TryInitToolTipsHook();
        static partial void TrySyncSidebarToolTipModeHook(ToolTip toolTip, ref SidebarTipMode? resolvedMode);

        internal static void InvokeSyncSidebarToolTipMode(ToolTip toolTip, ref SidebarTipMode? resolvedMode)
            => TrySyncSidebarToolTipModeHook(toolTip, ref resolvedMode);

        #endregion

        #endregion

        #region 2. GLOBAL SHELL DEFAULTS & CONFIGURE API

        #region [SECTION 01] Theme Defaults (Core/01_Themes.cs)
        /// <summary>Optional default theme applied if the app did not already call ApplyTheme().</summary>
        public static ThemeMode? DefaultTheme { get; set; }
        #endregion

        #region [SECTION 02] Localization Defaults (Core/02_Localization.cs)
        /// <summary>Optional default language ("system" / "ar" / "en") applied if the app did not already call ApplyLanguage().</summary>
        public static string? DefaultLanguage { get; set; }

        /// <summary>Default RTL ContextMenu HWND fix activation (true by default).</summary>
        public static bool DefaultEnableContextMenuRtlFix { get; set; } = true;
        #endregion

        #region [SECTION 03] TitleBar Engine Defaults (Core/03_TitleBar.cs)
        /// <summary>Default TitleBar visibility &amp; chrome engine activation (true by default).</summary>
        public static bool DefaultEnableTitleBar { get; set; } = true;

        /// <summary>Default custom TitleBar height in pixels (38.0 by default).</summary>
        public static double DefaultTitleBarHeight { get; set; } = 38.0;

        /// <summary>Default TitleBar right-click system menu mode (Modern by default).</summary>
        public static TitleBarMenuMode DefaultTitleBarMenuMode { get; set; } = TitleBarMenuMode.Modern;

        /// <summary>Default TitleBar inactive window dimming mode (ElementsOnly by default).</summary>
        public static TitleBarInactiveEffect DefaultInactiveEffect { get; set; } = TitleBarInactiveEffect.ElementsOnly;

        /// <summary>Default visibility of the window icon in the custom TitleBar (true by default).</summary>
        public static bool DefaultShowWindowIcon { get; set; } = true;

        /// <summary>Default visibility of the window title text in the custom TitleBar (true by default).</summary>
        public static bool DefaultShowWindowTitle { get; set; } = true;

        /// <summary>Default visibility of the TitleBar leading slot when populated (true by default).</summary>
        public static bool DefaultShowTitleBarLeading { get; set; } = true;

        /// <summary>Default visibility of the TitleBar center slot when populated (true by default).</summary>
        public static bool DefaultShowTitleBarCenter { get; set; } = true;

        /// <summary>Default visibility of the TitleBar trailing slot when populated (true by default).</summary>
        public static bool DefaultShowTitleBarTrailing { get; set; } = true;

        /// <summary>Default visibility of the entire caption buttons container (Minimize/Maximize/Close; true by default).</summary>
        public static bool DefaultShowCaptionButtons { get; set; } = true;

        /// <summary>Default visibility and interactivity state of the Minimize caption button (Visible by default).</summary>
        public static CaptionButtonState DefaultMinimizeButtonState { get; set; } = CaptionButtonState.Visible;

        /// <summary>Default visibility and interactivity state of the Maximize/Restore caption button (Visible by default).</summary>
        public static CaptionButtonState DefaultMaximizeButtonState { get; set; } = CaptionButtonState.Visible;

        /// <summary>Default visibility and interactivity state of the Close caption button (Visible by default).</summary>
        public static CaptionButtonState DefaultCloseButtonState { get; set; } = CaptionButtonState.Visible;

        /// <summary>Default visibility of the Minimize caption button (true by default).</summary>
        public static bool DefaultCanMinimize { get; set; } = true;

        /// <summary>Default visibility of the Maximize/Restore caption button (true by default).</summary>
        public static bool DefaultCanMaximize { get; set; } = true;

        /// <summary>Default TitleBar caption button visual style (Classic full-height rectangular vs Rounded inset).</summary>
        public static CaptionStyleMode DefaultCaptionButtonMode { get; set; } = CaptionStyleMode.Classic;

        /// <summary>Default TitleBar AppMenu button mode (None, IconWithArrow, or DotsBeforeIcon).</summary>
        public static TitleBarAppMenuMode DefaultAppMenuMode { get; set; } = TitleBarAppMenuMode.None;
        #endregion

        #region [SECTION 06] Enhanced Controls Defaults (Core/06_Controls.cs)
        /// <summary>Default automatic global styling for TextBox/Button/DataGrid/ListView/ScrollViewer (true by default).</summary>
        public static bool DefaultAutoControlsStyle { get; set; } = true;
        #endregion

        #region [SECTION 07] Modern Focus Engine Defaults (Core/07_FocusEngine.cs)
        /// <summary>Default Modern Focus engine activation (true by default).</summary>
        public static bool DefaultEnableModernFocus { get; set; } = true;

        /// <summary>Default modal focus suppression behavior (true by default).</summary>
        public static bool DefaultSuppressFocusOnModalExit { get; set; } = true;

        /// <summary>Default click-anywhere focus clear behavior (true by default).</summary>
        public static bool DefaultClearFocusOnClickAnywhere { get; set; } = true;
        #endregion

        #region [SECTION 08 / 09] ToolTips & Sidebar Pointer Defaults (Core/08_ToolTips.cs & 09_Sidebar.cs)
        /// <summary>Default modern ToolTip styling activation (Section 08, true by default).</summary>
        public static bool DefaultEnableToolTips { get; set; } = true;

        /// <summary>Default Sidebar ToolTip style mode across windows/sidebars (Section 08/09, WithArrow by default).</summary>
        public static SidebarTipMode DefaultSidebarToolTipMode { get; set; } = SidebarTipMode.WithArrow;
        #endregion

        #region [SERVICE] Persistence Defaults (Region 5)
        /// <summary>Default automatic window size/position persistence (false by default; opt-in).</summary>
        public static bool DefaultPersistWindowState { get; set; } = false;

        /// <summary>Default folder name for automatic window persistence (defaults to entry assembly name).</summary>
        public static string? DefaultPersistAppName { get; set; }
        #endregion

        #region [CORE SHELL] Unified ConfigureDefaults API
        /// <summary>
        /// Configures global defaults for all windows using <c>LumoraWindowStyle</c>.
        /// Call optionally in <c>App.xaml.cs</c> OnStartup; omitted parameters keep their current default.
        /// Individual windows or App.xaml Styles can still override any setting via <c>lumora:LumoraCore.*</c> in XAML.
        /// </summary>
        public static void ConfigureDefaults(
            // [SECTION 01] Themes
            ThemeMode? theme = null,
            // [SECTION 02] Localization
            string? language = null,
            bool? enableContextMenuRtlFix = null,
            // [SECTION 03] TitleBar Engine
            bool? enableTitleBar = null,
            double? titleBarHeight = null,
            TitleBarMenuMode? titleBarMenuMode = null,
            TitleBarInactiveEffect? inactiveEffect = null,
            bool? showWindowIcon = null,
            bool? showWindowTitle = null,
            bool? showTitleBarLeading = null,
            bool? showTitleBarCenter = null,
            bool? showTitleBarTrailing = null,
            bool? showCaptionButtons = null,
            CaptionButtonState? minimizeButtonState = null,
            CaptionButtonState? maximizeButtonState = null,
            CaptionButtonState? closeButtonState = null,
            bool? canMinimize = null,
            bool? canMaximize = null,
            CaptionStyleMode? captionButtonMode = null,
            TitleBarAppMenuMode? appMenuMode = null,
            // [SECTION 06] Enhanced Controls
            bool? autoControlsStyle = null,
            // [SECTION 07] Modern Focus Engine
            bool? enableModernFocus = null,
            bool? suppressFocusOnModalExit = null,
            bool? clearFocusOnClickAnywhere = null,
            // [SECTION 08 / 09] ToolTips & Sidebar Pointer
            bool? enableToolTips = null,
            SidebarTipMode? sidebarToolTipMode = null,
            // [SERVICE] Persistence
            bool? persistWindowState = null,
            string? persistAppName = null)
        {
            // [SECTION 01]
            if (theme.HasValue) DefaultTheme = theme.Value;
            // [SECTION 02]
            if (language != null) DefaultLanguage = language;
            if (enableContextMenuRtlFix.HasValue) DefaultEnableContextMenuRtlFix = enableContextMenuRtlFix.Value;
            // [SECTION 03]
            if (enableTitleBar.HasValue) DefaultEnableTitleBar = enableTitleBar.Value;
            if (titleBarHeight.HasValue) DefaultTitleBarHeight = titleBarHeight.Value;
            if (titleBarMenuMode.HasValue) DefaultTitleBarMenuMode = titleBarMenuMode.Value;
            if (inactiveEffect.HasValue) DefaultInactiveEffect = inactiveEffect.Value;
            if (showWindowIcon.HasValue) DefaultShowWindowIcon = showWindowIcon.Value;
            if (showWindowTitle.HasValue) DefaultShowWindowTitle = showWindowTitle.Value;
            if (showTitleBarLeading.HasValue) DefaultShowTitleBarLeading = showTitleBarLeading.Value;
            if (showTitleBarCenter.HasValue) DefaultShowTitleBarCenter = showTitleBarCenter.Value;
            if (showTitleBarTrailing.HasValue) DefaultShowTitleBarTrailing = showTitleBarTrailing.Value;
            if (showCaptionButtons.HasValue) DefaultShowCaptionButtons = showCaptionButtons.Value;
            if (minimizeButtonState.HasValue) DefaultMinimizeButtonState = minimizeButtonState.Value;
            if (maximizeButtonState.HasValue) DefaultMaximizeButtonState = maximizeButtonState.Value;
            if (closeButtonState.HasValue) DefaultCloseButtonState = closeButtonState.Value;
            if (canMinimize.HasValue) DefaultCanMinimize = canMinimize.Value;
            if (canMaximize.HasValue) DefaultCanMaximize = canMaximize.Value;
            if (captionButtonMode.HasValue) DefaultCaptionButtonMode = captionButtonMode.Value;
            if (appMenuMode.HasValue) DefaultAppMenuMode = appMenuMode.Value;
            // [SECTION 06]
            if (autoControlsStyle.HasValue) DefaultAutoControlsStyle = autoControlsStyle.Value;
            // [SECTION 07]
            if (enableModernFocus.HasValue) DefaultEnableModernFocus = enableModernFocus.Value;
            if (suppressFocusOnModalExit.HasValue) DefaultSuppressFocusOnModalExit = suppressFocusOnModalExit.Value;
            if (clearFocusOnClickAnywhere.HasValue) DefaultClearFocusOnClickAnywhere = clearFocusOnClickAnywhere.Value;
            // [SECTION 08 / 09]
            if (enableToolTips.HasValue) DefaultEnableToolTips = enableToolTips.Value;
            if (sidebarToolTipMode.HasValue) DefaultSidebarToolTipMode = sidebarToolTipMode.Value;
            // [SERVICE]
            if (persistWindowState.HasValue) DefaultPersistWindowState = persistWindowState.Value;
            if (persistAppName != null) DefaultPersistAppName = persistAppName;
        }

        /// <summary>
        /// Configures all shell options for a single <see cref="Window"/> in one C# call (counterpart to <see cref="ConfigureDefaults"/>).
        /// Call in the window constructor before <c>InitializeComponent()</c> or before <c>Show()</c>; omitted parameters keep their inherited/default value.
        /// </summary>
        public static void ConfigureWindow(
            Window window,
            // [CORE SHELL]
            bool? isShellEnabled = null,
            // [SECTION 01] Themes
            ThemeMode? theme = null,
            // [SECTION 02] Localization
            string? language = null,
            // [SECTION 03] TitleBar Engine
            bool? enableTitleBar = null,
            double? titleBarHeight = null,
            TitleBarMenuMode? titleBarMenuMode = null,
            TitleBarInactiveEffect? inactiveEffect = null,
            bool? showWindowIcon = null,
            bool? showWindowTitle = null,
            bool? showTitleBarLeading = null,
            bool? showTitleBarCenter = null,
            bool? showTitleBarTrailing = null,
            bool? showCaptionButtons = null,
            CaptionButtonState? minimizeButtonState = null,
            CaptionButtonState? maximizeButtonState = null,
            CaptionButtonState? closeButtonState = null,
            bool? canMinimize = null,
            bool? canMaximize = null,
            CaptionStyleMode? captionButtonMode = null,
            TitleBarAppMenuMode? appMenuMode = null,
            ContextMenu? appMenu = null,
            object? titleBarLeading = null,
            object? titleBarCenter = null,
            object? titleBarTrailing = null,
            // [SECTION 06] Enhanced Controls
            bool? autoControlsStyle = null,
            // [SECTION 07] Modern Focus Engine
            bool? enableModernFocus = null,
            bool? suppressFocusOnModalExit = null,
            bool? clearFocusOnClickAnywhere = null,
            // [SECTION 08 / 09] ToolTips & Sidebar Pointer
            bool? enableToolTips = null,
            SidebarTipMode? sidebarToolTipMode = null,
            // [Core Region 5] Persistence
            bool? persistWindowState = null,
            string? persistAppName = null)
        {
            if (window == null) throw new ArgumentNullException(nameof(window));

            // [SECTION 01]
            if (theme.HasValue) SetTheme(window, theme.Value);
            // [SECTION 02]
            if (language != null) SetLanguage(window, language);
            // [SECTION 03]
            if (enableTitleBar.HasValue) SetEnableTitleBar(window, enableTitleBar.Value);
            if (titleBarHeight.HasValue) SetTitleBarHeight(window, titleBarHeight.Value);
            if (titleBarMenuMode.HasValue) SetTitleBarMenuMode(window, titleBarMenuMode.Value);
            if (inactiveEffect.HasValue) SetInactiveEffect(window, inactiveEffect.Value);
            if (showWindowIcon.HasValue) SetShowWindowIcon(window, showWindowIcon.Value);
            if (showWindowTitle.HasValue) SetShowWindowTitle(window, showWindowTitle.Value);
            if (showTitleBarLeading.HasValue) SetShowTitleBarLeading(window, showTitleBarLeading.Value);
            if (showTitleBarCenter.HasValue) SetShowTitleBarCenter(window, showTitleBarCenter.Value);
            if (showTitleBarTrailing.HasValue) SetShowTitleBarTrailing(window, showTitleBarTrailing.Value);
            if (showCaptionButtons.HasValue) SetShowCaptionButtons(window, showCaptionButtons.Value);
            if (minimizeButtonState.HasValue) SetMinimizeButtonState(window, minimizeButtonState.Value);
            if (maximizeButtonState.HasValue) SetMaximizeButtonState(window, maximizeButtonState.Value);
            if (closeButtonState.HasValue) SetCloseButtonState(window, closeButtonState.Value);
            if (canMinimize.HasValue) SetCanMinimize(window, canMinimize.Value);
            if (canMaximize.HasValue) SetCanMaximize(window, canMaximize.Value);
            if (captionButtonMode.HasValue) SetCaptionButtonMode(window, captionButtonMode.Value);
            if (appMenuMode.HasValue) SetAppMenuMode(window, appMenuMode.Value);
            if (appMenu != null) SetAppMenu(window, appMenu);
            if (titleBarLeading != null) SetTitleBarLeading(window, titleBarLeading);
            if (titleBarCenter != null) SetTitleBarCenter(window, titleBarCenter);
            if (titleBarTrailing != null) SetTitleBarTrailing(window, titleBarTrailing);
            // [SECTION 06]
            if (autoControlsStyle.HasValue) SetAutoControlsStyle(window, autoControlsStyle.Value);
            // [SECTION 07]
            if (enableModernFocus.HasValue) SetEnableModernFocus(window, enableModernFocus.Value);
            if (suppressFocusOnModalExit.HasValue) SetSuppressFocusOnModalExit(window, suppressFocusOnModalExit.Value);
            if (clearFocusOnClickAnywhere.HasValue) SetClearFocusOnClickAnywhere(window, clearFocusOnClickAnywhere.Value);
            // [SECTION 08 / 09]
            if (enableToolTips.HasValue) SetEnableToolTips(window, enableToolTips.Value);
            if (sidebarToolTipMode.HasValue) SetSidebarToolTipMode(window, sidebarToolTipMode.Value);
            // [Core Region 5]
            if (persistAppName != null) SetPersistAppName(window, persistAppName);
            if (persistWindowState.HasValue) SetPersistWindowState(window, persistWindowState.Value);

            if (isShellEnabled == true)
            {
                if (window.Style == null && Application.Current?.TryFindResource("LumoraWindowStyle") is Style shellStyle)
                    window.Style = shellStyle;
                else
                    SetIsShellEnabled(window, true);
            }
            else if (isShellEnabled.HasValue)
            {
                SetIsShellEnabled(window, isShellEnabled.Value);
            }

            if (enableTitleBar == false && window.IsInitialized)
                window.WindowStyle = WindowStyle.None;

            if (persistWindowState == true && window.IsInitialized && !window.IsLoaded)
                AttachWindowPersistenceIfEnabled(window);
        }
        #endregion

        #endregion

        #region 3. SHELL & WINDOW ATTACHED PROPERTIES

        #region [CORE SHELL] Root Shell Activation (General)

        public static readonly DependencyProperty IsShellEnabledProperty =
            DependencyProperty.RegisterAttached(
                "IsShellEnabled",
                typeof(bool),
                typeof(LumoraCore),
                new PropertyMetadata(false, OnIsShellEnabledChanged));

        public static bool GetIsShellEnabled(DependencyObject obj) => (bool)obj.GetValue(IsShellEnabledProperty);
        public static void SetIsShellEnabled(DependencyObject obj, bool value) => obj.SetValue(IsShellEnabledProperty, value);

        #endregion

        #region [SECTION 01] Theme Override (Core/01_Themes.cs)

        public static readonly DependencyProperty ThemeProperty =
            DependencyProperty.RegisterAttached(
                "Theme",
                typeof(ThemeMode?),
                typeof(LumoraCore),
                new PropertyMetadata(null, OnThemePropertyChanged));

        public static ThemeMode? GetTheme(DependencyObject obj) => (ThemeMode?)obj.GetValue(ThemeProperty);
        public static void SetTheme(DependencyObject obj, ThemeMode? value) => obj.SetValue(ThemeProperty, value);

        #endregion

        #region [SECTION 02] Language Override (Core/02_Localization.cs)

        public static readonly DependencyProperty LanguageProperty =
            DependencyProperty.RegisterAttached(
                "Language",
                typeof(string),
                typeof(LumoraCore),
                new PropertyMetadata(null, OnLanguagePropertyChanged));

        public static string? GetLanguage(DependencyObject obj) => (string?)obj.GetValue(LanguageProperty);
        public static void SetLanguage(DependencyObject obj, string? value) => obj.SetValue(LanguageProperty, value);

        #endregion

        #region [SECTION 03] TitleBar Overrides (Core/03_TitleBar.cs + LumoraStyles.xaml TitleBar Template)
        // Note: InactiveEffectProperty is also registered inside Core/03_TitleBar.cs.

        public static readonly DependencyProperty EnableTitleBarProperty =
            DependencyProperty.RegisterAttached(
                "EnableTitleBar",
                typeof(bool),
                typeof(LumoraCore),
                new PropertyMetadata(true, OnTitleBarLayoutChanged));

        public static bool GetEnableTitleBar(DependencyObject obj) => (bool)obj.GetValue(EnableTitleBarProperty);
        public static void SetEnableTitleBar(DependencyObject obj, bool value) => obj.SetValue(EnableTitleBarProperty, value);

        public static readonly DependencyProperty TitleBarHeightProperty =
            DependencyProperty.RegisterAttached(
                "TitleBarHeight",
                typeof(double),
                typeof(LumoraCore),
                new PropertyMetadata(38.0, OnTitleBarLayoutChanged));

        public static double GetTitleBarHeight(DependencyObject obj) => (double)obj.GetValue(TitleBarHeightProperty);
        public static void SetTitleBarHeight(DependencyObject obj, double value) => obj.SetValue(TitleBarHeightProperty, value);

        public static readonly DependencyProperty TitleBarMenuModeProperty =
            DependencyProperty.RegisterAttached(
                "TitleBarMenuMode",
                typeof(TitleBarMenuMode),
                typeof(LumoraCore),
                new PropertyMetadata(TitleBarMenuMode.Modern));

        public static TitleBarMenuMode GetTitleBarMenuMode(DependencyObject obj) => (TitleBarMenuMode)obj.GetValue(TitleBarMenuModeProperty);
        public static void SetTitleBarMenuMode(DependencyObject obj, TitleBarMenuMode value) => obj.SetValue(TitleBarMenuModeProperty, value);

        public static readonly DependencyProperty ShowWindowIconProperty =
            DependencyProperty.RegisterAttached(
                "ShowWindowIcon",
                typeof(bool),
                typeof(LumoraCore),
                new PropertyMetadata(true));

        public static bool GetShowWindowIcon(DependencyObject obj) => (bool)obj.GetValue(ShowWindowIconProperty);
        public static void SetShowWindowIcon(DependencyObject obj, bool value) => obj.SetValue(ShowWindowIconProperty, value);

        public static readonly DependencyProperty ShowWindowTitleProperty =
            DependencyProperty.RegisterAttached(
                "ShowWindowTitle",
                typeof(bool),
                typeof(LumoraCore),
                new PropertyMetadata(true));

        public static bool GetShowWindowTitle(DependencyObject obj) => (bool)obj.GetValue(ShowWindowTitleProperty);
        public static void SetShowWindowTitle(DependencyObject obj, bool value) => obj.SetValue(ShowWindowTitleProperty, value);

        public static readonly DependencyProperty ShowTitleBarLeadingProperty =
            DependencyProperty.RegisterAttached(
                "ShowTitleBarLeading",
                typeof(bool),
                typeof(LumoraCore),
                new PropertyMetadata(true));

        public static bool GetShowTitleBarLeading(DependencyObject obj) => (bool)obj.GetValue(ShowTitleBarLeadingProperty);
        public static void SetShowTitleBarLeading(DependencyObject obj, bool value) => obj.SetValue(ShowTitleBarLeadingProperty, value);

        public static readonly DependencyProperty ShowTitleBarCenterProperty =
            DependencyProperty.RegisterAttached(
                "ShowTitleBarCenter",
                typeof(bool),
                typeof(LumoraCore),
                new PropertyMetadata(true));

        public static bool GetShowTitleBarCenter(DependencyObject obj) => (bool)obj.GetValue(ShowTitleBarCenterProperty);
        public static void SetShowTitleBarCenter(DependencyObject obj, bool value) => obj.SetValue(ShowTitleBarCenterProperty, value);

        public static readonly DependencyProperty ShowTitleBarTrailingProperty =
            DependencyProperty.RegisterAttached(
                "ShowTitleBarTrailing",
                typeof(bool),
                typeof(LumoraCore),
                new PropertyMetadata(true));

        public static bool GetShowTitleBarTrailing(DependencyObject obj) => (bool)obj.GetValue(ShowTitleBarTrailingProperty);
        public static void SetShowTitleBarTrailing(DependencyObject obj, bool value) => obj.SetValue(ShowTitleBarTrailingProperty, value);

        public static readonly DependencyProperty ShowCaptionButtonsProperty =
            DependencyProperty.RegisterAttached(
                "ShowCaptionButtons",
                typeof(bool),
                typeof(LumoraCore),
                new PropertyMetadata(true));

        public static bool GetShowCaptionButtons(DependencyObject obj) => (bool)obj.GetValue(ShowCaptionButtonsProperty);
        public static void SetShowCaptionButtons(DependencyObject obj, bool value) => obj.SetValue(ShowCaptionButtonsProperty, value);

        public static readonly DependencyProperty MinimizeButtonStateProperty =
            DependencyProperty.RegisterAttached(
                "MinimizeButtonState",
                typeof(CaptionButtonState),
                typeof(LumoraCore),
                new PropertyMetadata(CaptionButtonState.Visible));

        public static CaptionButtonState GetMinimizeButtonState(DependencyObject obj) =>
            (CaptionButtonState)obj.GetValue(MinimizeButtonStateProperty);
        public static void SetMinimizeButtonState(DependencyObject obj, CaptionButtonState value) =>
            obj.SetValue(MinimizeButtonStateProperty, value);

        public static readonly DependencyProperty MaximizeButtonStateProperty =
            DependencyProperty.RegisterAttached(
                "MaximizeButtonState",
                typeof(CaptionButtonState),
                typeof(LumoraCore),
                new PropertyMetadata(CaptionButtonState.Visible));

        public static CaptionButtonState GetMaximizeButtonState(DependencyObject obj) =>
            (CaptionButtonState)obj.GetValue(MaximizeButtonStateProperty);
        public static void SetMaximizeButtonState(DependencyObject obj, CaptionButtonState value) =>
            obj.SetValue(MaximizeButtonStateProperty, value);

        public static readonly DependencyProperty CloseButtonStateProperty =
            DependencyProperty.RegisterAttached(
                "CloseButtonState",
                typeof(CaptionButtonState),
                typeof(LumoraCore),
                new PropertyMetadata(CaptionButtonState.Visible));

        public static CaptionButtonState GetCloseButtonState(DependencyObject obj) =>
            (CaptionButtonState)obj.GetValue(CloseButtonStateProperty);
        public static void SetCloseButtonState(DependencyObject obj, CaptionButtonState value) =>
            obj.SetValue(CloseButtonStateProperty, value);

        internal static bool IsWindowMinimizeAllowed(Window window) =>
            window.ResizeMode != ResizeMode.NoResize
            && GetShowCaptionButtons(window)
            && GetCanMinimize(window)
            && GetMinimizeButtonState(window) == CaptionButtonState.Visible;

        internal static bool IsWindowMaximizeAllowed(Window window) =>
            window.ResizeMode is not (ResizeMode.NoResize or ResizeMode.CanMinimize)
            && GetShowCaptionButtons(window)
            && GetCanMaximize(window)
            && GetMaximizeButtonState(window) == CaptionButtonState.Visible;

        internal static bool IsWindowCloseAllowed(Window window) =>
            GetShowCaptionButtons(window)
            && GetCloseButtonState(window) == CaptionButtonState.Visible;

        public static readonly DependencyProperty CanMinimizeProperty =
            DependencyProperty.RegisterAttached(
                "CanMinimize",
                typeof(bool),
                typeof(LumoraCore),
                new PropertyMetadata(true));

        public static bool GetCanMinimize(DependencyObject obj) => (bool)obj.GetValue(CanMinimizeProperty);
        public static void SetCanMinimize(DependencyObject obj, bool value) => obj.SetValue(CanMinimizeProperty, value);

        public static readonly DependencyProperty CanMaximizeProperty =
            DependencyProperty.RegisterAttached(
                "CanMaximize",
                typeof(bool),
                typeof(LumoraCore),
                new PropertyMetadata(true));

        public static bool GetCanMaximize(DependencyObject obj) => (bool)obj.GetValue(CanMaximizeProperty);
        public static void SetCanMaximize(DependencyObject obj, bool value) => obj.SetValue(CanMaximizeProperty, value);

        /// <summary>
        /// Optional leading/start-side TitleBar content placed after the start identity block (AppMenu + Icon + Title).
        /// Use <c>&lt;lumora:LumoraFrame.TitleBarLeading&gt;</c> in XAML or <c>lumora:LumoraCore.TitleBarLeading</c>.
        /// </summary>
        public static readonly DependencyProperty TitleBarLeadingProperty =
            DependencyProperty.RegisterAttached(
                "TitleBarLeading",
                typeof(object),
                typeof(LumoraCore),
                new PropertyMetadata(null));

        public static object? GetTitleBarLeading(DependencyObject obj) => obj.GetValue(TitleBarLeadingProperty);
        public static void SetTitleBarLeading(DependencyObject obj, object? value) => obj.SetValue(TitleBarLeadingProperty, value);

        /// <summary>
        /// Optional centered TitleBar content hosted in the flexible middle area (e.g., search box or centered status badge).
        /// Use <c>&lt;lumora:LumoraFrame.TitleBarCenter&gt;</c> in XAML or <c>lumora:LumoraCore.TitleBarCenter</c>.
        /// </summary>
        public static readonly DependencyProperty TitleBarCenterProperty =
            DependencyProperty.RegisterAttached(
                "TitleBarCenter",
                typeof(object),
                typeof(LumoraCore),
                new PropertyMetadata(null));

        public static object? GetTitleBarCenter(DependencyObject obj) => obj.GetValue(TitleBarCenterProperty);
        public static void SetTitleBarCenter(DependencyObject obj, object? value) => obj.SetValue(TitleBarCenterProperty, value);

        /// <summary>
        /// Optional trailing/end-side TitleBar content placed beside the standard caption buttons (e.g., <c>TitleMoreButtonStyle</c> or action buttons).
        /// Use <c>&lt;lumora:LumoraFrame.TitleBarTrailing&gt;</c> in XAML or <c>lumora:LumoraCore.TitleBarTrailing</c>.
        /// </summary>
        public static readonly DependencyProperty TitleBarTrailingProperty =
            DependencyProperty.RegisterAttached(
                "TitleBarTrailing",
                typeof(object),
                typeof(LumoraCore),
                new PropertyMetadata(null));

        public static object? GetTitleBarTrailing(DependencyObject obj) => obj.GetValue(TitleBarTrailingProperty);
        public static void SetTitleBarTrailing(DependencyObject obj, object? value) => obj.SetValue(TitleBarTrailingProperty, value);

        public static readonly DependencyProperty CaptionButtonModeProperty =
            DependencyProperty.RegisterAttached(
                "CaptionButtonMode",
                typeof(CaptionStyleMode),
                typeof(LumoraCore),
                new PropertyMetadata(CaptionStyleMode.Classic));

        public static CaptionStyleMode GetCaptionButtonMode(DependencyObject obj) => (CaptionStyleMode)obj.GetValue(CaptionButtonModeProperty);
        public static void SetCaptionButtonMode(DependencyObject obj, CaptionStyleMode value) => obj.SetValue(CaptionButtonModeProperty, value);

        public static readonly DependencyProperty AppMenuModeProperty =
            DependencyProperty.RegisterAttached(
                "AppMenuMode",
                typeof(TitleBarAppMenuMode),
                typeof(LumoraCore),
                new PropertyMetadata(TitleBarAppMenuMode.None));

        public static TitleBarAppMenuMode GetAppMenuMode(DependencyObject obj) => (TitleBarAppMenuMode)obj.GetValue(AppMenuModeProperty);
        public static void SetAppMenuMode(DependencyObject obj, TitleBarAppMenuMode value) => obj.SetValue(AppMenuModeProperty, value);

        /// <summary>
        /// Optional custom <see cref="ContextMenu"/> opened by the TitleBar AppMenu button (IconWithArrow or DotsBeforeIcon).
        /// </summary>
        public static readonly DependencyProperty AppMenuProperty =
            DependencyProperty.RegisterAttached(
                "AppMenu",
                typeof(ContextMenu),
                typeof(LumoraCore),
                new PropertyMetadata(null));

        public static ContextMenu? GetAppMenu(DependencyObject obj) => (ContextMenu?)obj.GetValue(AppMenuProperty);
        public static void SetAppMenu(DependencyObject obj, ContextMenu? value) => obj.SetValue(AppMenuProperty, value);

        #endregion

        #region [SECTION 06] Enhanced Controls Override (Core/06_Controls.cs)

        public static readonly DependencyProperty AutoControlsStyleProperty =
            DependencyProperty.RegisterAttached(
                "AutoControlsStyle",
                typeof(bool),
                typeof(LumoraCore),
                new PropertyMetadata(true));

        public static bool GetAutoControlsStyle(DependencyObject obj) => (bool)obj.GetValue(AutoControlsStyleProperty);
        public static void SetAutoControlsStyle(DependencyObject obj, bool value) => obj.SetValue(AutoControlsStyleProperty, value);

        #endregion

        #region [SECTION 07] Modern Focus Engine Overrides (Core/07_FocusEngine.cs)

        public static readonly DependencyProperty EnableModernFocusProperty =
            DependencyProperty.RegisterAttached(
                "EnableModernFocus",
                typeof(bool),
                typeof(LumoraCore),
                new PropertyMetadata(true));

        public static bool GetEnableModernFocus(DependencyObject obj) => (bool)obj.GetValue(EnableModernFocusProperty);
        public static void SetEnableModernFocus(DependencyObject obj, bool value) => obj.SetValue(EnableModernFocusProperty, value);

        public static readonly DependencyProperty SuppressFocusOnModalExitProperty =
            DependencyProperty.RegisterAttached(
                "SuppressFocusOnModalExit",
                typeof(bool),
                typeof(LumoraCore),
                new PropertyMetadata(true));

        public static bool GetSuppressFocusOnModalExit(DependencyObject obj) => (bool)obj.GetValue(SuppressFocusOnModalExitProperty);
        public static void SetSuppressFocusOnModalExit(DependencyObject obj, bool value) => obj.SetValue(SuppressFocusOnModalExitProperty, value);

        public static readonly DependencyProperty ClearFocusOnClickAnywhereProperty =
            DependencyProperty.RegisterAttached(
                "ClearFocusOnClickAnywhere",
                typeof(bool),
                typeof(LumoraCore),
                new PropertyMetadata(true));

        public static bool GetClearFocusOnClickAnywhere(DependencyObject obj) => (bool)obj.GetValue(ClearFocusOnClickAnywhereProperty);
        public static void SetClearFocusOnClickAnywhere(DependencyObject obj, bool value) => obj.SetValue(ClearFocusOnClickAnywhereProperty, value);

        #endregion

        #region [SECTION 08 / 09] ToolTips & Sidebar Pointer Overrides (Core/08_ToolTips.cs & 09_Sidebar.cs)

        public static readonly DependencyProperty EnableToolTipsProperty =
            DependencyProperty.RegisterAttached(
                "EnableToolTips",
                typeof(bool),
                typeof(LumoraCore),
                new PropertyMetadata(true, OnEnableToolTipsChanged));

        public static bool GetEnableToolTips(DependencyObject obj) => (bool)obj.GetValue(EnableToolTipsProperty);
        public static void SetEnableToolTips(DependencyObject obj, bool value) => obj.SetValue(EnableToolTipsProperty, value);

        public static readonly DependencyProperty SidebarToolTipModeProperty =
            DependencyProperty.RegisterAttached(
                "SidebarToolTipMode",
                typeof(SidebarTipMode),
                typeof(LumoraCore),
                new FrameworkPropertyMetadata(SidebarTipMode.WithArrow, FrameworkPropertyMetadataOptions.Inherits));

        public static SidebarTipMode GetSidebarToolTipMode(DependencyObject obj) => (SidebarTipMode)obj.GetValue(SidebarToolTipModeProperty);
        public static void SetSidebarToolTipMode(DependencyObject obj, SidebarTipMode value) => obj.SetValue(SidebarToolTipModeProperty, value);

        #endregion

        #region [SERVICE] Window Persistence Overrides (Region 5)

        public static readonly DependencyProperty PersistWindowStateProperty =
            DependencyProperty.RegisterAttached(
                "PersistWindowState",
                typeof(bool),
                typeof(LumoraCore),
                new PropertyMetadata(false));

        public static bool GetPersistWindowState(DependencyObject obj) => (bool)obj.GetValue(PersistWindowStateProperty);
        public static void SetPersistWindowState(DependencyObject obj, bool value) => obj.SetValue(PersistWindowStateProperty, value);

        public static readonly DependencyProperty PersistAppNameProperty =
            DependencyProperty.RegisterAttached(
                "PersistAppName",
                typeof(string),
                typeof(LumoraCore),
                new PropertyMetadata(null));

        public static string? GetPersistAppName(DependencyObject obj) => (string?)obj.GetValue(PersistAppNameProperty);
        public static void SetPersistAppName(DependencyObject obj, string? value) => obj.SetValue(PersistAppNameProperty, value);

        #endregion

        #endregion

        #region 4. INITIALIZATION & RUNTIME WIRING PIPELINE

        #region [CORE SHELL] Property Resolution & Shell Entry (General)

        private static bool IsDefaultValue(DependencyObject obj, DependencyProperty prop)
            => DependencyPropertyHelper.GetValueSource(obj, prop).BaseValueSource == BaseValueSource.Default;

        private static T ResolveOption<T>(DependencyObject obj, DependencyProperty prop, T defaultValue)
            => IsDefaultValue(obj, prop) ? defaultValue : (T)obj.GetValue(prop);

        private static void OnIsShellEnabledChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is not Window win || (bool)e.NewValue != true)
                return;

            // Designer preview is rendered natively inside Window.Content via <lumora:LumoraFrame>; skip runtime Win32 hooks.
            if (DesignerProperties.GetIsInDesignMode(win))
            {
                win.WindowStyle = WindowStyle.None;
                return;
            }

            if ((bool)win.GetValue(IsShellHookedProperty))
                return;

            win.SetValue(IsShellHookedProperty, true);

            if (win.IsInitialized)
                PrepareWindowBeforeShow(win);
            else
                win.Initialized += (_, _) => PrepareWindowBeforeShow(win);

            if (new WindowInteropHelper(win).Handle != IntPtr.Zero)
                ApplyShellRuntime(win);
            else
                win.SourceInitialized += (_, _) => ApplyShellRuntime(win);

            if (win.IsLoaded)
                ApplyShellRuntime(win);
            else
                win.Loaded += (_, _) => ApplyShellRuntime(win);
        }

        #endregion

        #region [SECTION 01..03, 08] Module Property Change Handlers

        // [SECTION 01] Theme change callback
        private static void OnThemePropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is Window win && !DesignerProperties.GetIsInDesignMode(win) && win.IsInitialized && e.NewValue is ThemeMode mode)
            {
                ApplyTheme(mode);
            }
        }

        // [SECTION 02] Language change callback
        private static void OnLanguagePropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is Window win && !DesignerProperties.GetIsInDesignMode(win) && win.IsInitialized && e.NewValue is string lang && !string.IsNullOrWhiteSpace(lang))
            {
                ApplyLanguage(lang);
            }
        }

        // [SECTION 03] TitleBar chrome layout callback & sync
        private static void OnTitleBarLayoutChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is Window win && !DesignerProperties.GetIsInDesignMode(win))
            {
                SyncWindowChromeHeight(win);
                if (e.Property == EnableTitleBarProperty
                    && (bool)win.GetValue(IsShellAppliedProperty)
                    && ResolveOption(win, EnableTitleBarProperty, DefaultEnableTitleBar))
                {
                    TryAttachShellTitleBar(win);
                }
            }
        }

        private static void SyncWindowChromeHeight(Window win)
        {
            bool enableTitleBar = ResolveOption(win, EnableTitleBarProperty, DefaultEnableTitleBar);
            double height = ResolveOption(win, TitleBarHeightProperty, DefaultTitleBarHeight);
            double targetCaption = enableTitleBar ? Math.Max(0, height) : 0;

            var current = WindowChrome.GetWindowChrome(win);
            if (current == null)
            {
                WindowChrome.SetWindowChrome(win, new WindowChrome
                {
                    CaptionHeight = targetCaption,
                    ResizeBorderThickness = new Thickness(6),
                    GlassFrameThickness = new Thickness(0),
                    CornerRadius = new CornerRadius(0),
                    UseAeroCaptionButtons = false
                });
                return;
            }

            if (Math.Abs(current.CaptionHeight - targetCaption) > 0.01 || current.GlassFrameThickness != new Thickness(0))
            {
                if (current.IsFrozen)
                {
                    WindowChrome.SetWindowChrome(win, new WindowChrome
                    {
                        CaptionHeight = targetCaption,
                        ResizeBorderThickness = current.ResizeBorderThickness,
                        GlassFrameThickness = new Thickness(0),
                        CornerRadius = current.CornerRadius,
                        UseAeroCaptionButtons = false
                    });
                }
                else
                {
                    current.CaptionHeight = targetCaption;
                    current.GlassFrameThickness = new Thickness(0);
                    current.UseAeroCaptionButtons = false;
                }
            }
        }

        // [SECTION 08] Per-window ToolTips enable/disable override
        private static void OnEnableToolTipsChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is Window win && !DesignerProperties.GetIsInDesignMode(win) && e.NewValue is bool enabled)
            {
                ApplyWindowToolTipSetting(win, enabled);
            }
        }

        private static void ApplyWindowToolTipSetting(Window win, bool enabled)
        {
            if (!enabled)
            {
                win.Resources[typeof(ToolTip)] = new Style(typeof(ToolTip));
            }
            else if (win.Resources.Contains(typeof(ToolTip)))
            {
                win.Resources.Remove(typeof(ToolTip));
            }
        }

        #endregion

        #region [CORE SHELL] Window Initialization & Runtime Wiring

        private static void PrepareWindowBeforeShow(Window win)
        {
            void SyncDefault<T>(DependencyProperty prop, T defaultValue)
            {
                if (IsDefaultValue(win, prop))
                    win.SetCurrentValue(prop, defaultValue);
            }

            // Sync defaults by Section
            // [SECTION 03] TitleBar
            SyncDefault(EnableTitleBarProperty, DefaultEnableTitleBar);
            SyncDefault(TitleBarHeightProperty, DefaultTitleBarHeight);
            SyncDefault(TitleBarMenuModeProperty, DefaultTitleBarMenuMode);
            SyncDefault(InactiveEffectProperty, DefaultInactiveEffect);
            SyncDefault(ShowWindowIconProperty, DefaultShowWindowIcon);
            SyncDefault(ShowWindowTitleProperty, DefaultShowWindowTitle);
            SyncDefault(ShowTitleBarLeadingProperty, DefaultShowTitleBarLeading);
            SyncDefault(ShowTitleBarCenterProperty, DefaultShowTitleBarCenter);
            SyncDefault(ShowTitleBarTrailingProperty, DefaultShowTitleBarTrailing);
            SyncDefault(ShowCaptionButtonsProperty, DefaultShowCaptionButtons);
            SyncDefault(MinimizeButtonStateProperty, DefaultMinimizeButtonState);
            SyncDefault(MaximizeButtonStateProperty, DefaultMaximizeButtonState);
            SyncDefault(CloseButtonStateProperty, DefaultCloseButtonState);
            SyncDefault(CanMinimizeProperty, DefaultCanMinimize);
            SyncDefault(CanMaximizeProperty, DefaultCanMaximize);
            SyncDefault(CaptionButtonModeProperty, DefaultCaptionButtonMode);
            SyncDefault(AppMenuModeProperty, DefaultAppMenuMode);
            // [SECTION 06] Enhanced Controls
            SyncDefault(AutoControlsStyleProperty, DefaultAutoControlsStyle);
            // [SECTION 07] Modern Focus Engine
            SyncDefault(EnableModernFocusProperty, DefaultEnableModernFocus);
            SyncDefault(SuppressFocusOnModalExitProperty, DefaultSuppressFocusOnModalExit);
            SyncDefault(ClearFocusOnClickAnywhereProperty, DefaultClearFocusOnClickAnywhere);
            // [SECTION 08 / 09] ToolTips & Sidebar Pointer
            SyncDefault(EnableToolTipsProperty, DefaultEnableToolTips);
            SyncDefault(SidebarToolTipModeProperty, DefaultSidebarToolTipMode);
            // [SERVICE] Persistence
            SyncDefault(PersistWindowStateProperty, DefaultPersistWindowState);

            // [SECTION 02 / 08] ContextMenu RTL fix & ToolTips engine initialization
            if (DefaultEnableContextMenuRtlFix)
                TryInitContextMenuRtlFixHook();
            TryInitToolTipsHook();

            // [SECTION 01] Theme resolution (per-window override > DefaultTheme when App hasn't set theme explicitly)
            ThemeMode? winTheme = GetTheme(win);
            if (winTheme.HasValue)
            {
                ApplyTheme(winTheme.Value);
            }
            else if (DefaultTheme.HasValue && !HasExplicitTheme)
            {
                ApplyTheme(DefaultTheme.Value);
            }

            // [SECTION 02] Language resolution (per-window override > DefaultLanguage when App hasn't set language explicitly)
            string? winLang = GetLanguage(win);
            if (!string.IsNullOrWhiteSpace(winLang))
            {
                ApplyLanguage(winLang, win);
            }
            else if (!string.IsNullOrWhiteSpace(DefaultLanguage) && !HasExplicitLanguage)
            {
                ApplyLanguage(DefaultLanguage, win);
            }

            // [SECTION 06 / 08] Global control styles (respecting DefaultEnableToolTips / window EnableToolTips)
            bool effectiveToolTips = ResolveOption(win, EnableToolTipsProperty, DefaultEnableToolTips);
            if (!_autoControlsApplied && ResolveOption(win, AutoControlsStyleProperty, DefaultAutoControlsStyle))
            {
                _autoControlsApplied = true;
                TryEnableControlsStyleHook(effectiveToolTips);
            }

            // [SECTION 08] Apply per-window ToolTip override if explicitly disabled on this Window
            if (!effectiveToolTips)
                ApplyWindowToolTipSetting(win, enabled: false);

            // [SECTION 03] Sync WindowChrome CaptionHeight & prepare WindowStyle before HWND creation.
            // Layered transparent windows (AllowsTransparency=True) cannot use SingleBorderWindow or WindowChrome.
            if (win.AllowsTransparency)
            {
                if (WindowChrome.GetWindowChrome(win) != null)
                    WindowChrome.SetWindowChrome(win, null);
            }
            else
            {
                SyncWindowChromeHeight(win);
                if (ResolveOption(win, EnableTitleBarProperty, DefaultEnableTitleBar))
                {
                    win.WindowStyle = WindowStyle.SingleBorderWindow;
                }
            }

            // [Core Region 5] Optional per-window state persistence (restores size/position BEFORE Show renders)
            AttachWindowPersistenceIfEnabled(win);
        }

        private static void AttachWindowPersistenceIfEnabled(Window win)
        {
            if ((bool)win.GetValue(IsAutoPersistenceAttachedProperty))
                return;

            if (ResolveOption(win, PersistWindowStateProperty, DefaultPersistWindowState))
            {
                win.SetValue(IsAutoPersistenceAttachedProperty, true);
                string appName = GetPersistAppName(win)
                    ?? DefaultPersistAppName
                    ?? (Assembly.GetEntryAssembly()?.GetName().Name ?? "LumoraApp");
                AttachAutoWindowPersistence(win, appName, machineWide: true);
            }
        }

        private static void ApplyShellRuntime(Window win)
        {
            if ((bool)win.GetValue(IsShellAppliedProperty))
                return;

            // [CORE SHELL] Bind host template (LumoraFrame when embedded, else LumoraWindowControlTemplate)
            var embeddedFrame = win.Content as LumoraFrame;
            FrameworkElement templateHost = win;
            if (embeddedFrame != null)
            {
                SetHasEmbeddedFrame(win, true);
                win.ApplyTemplate();
                embeddedFrame.ApplyTemplate();
                templateHost = embeddedFrame;
            }
            else if (!win.AllowsTransparency && win.TryFindResource("LumoraWindowControlTemplate") is ControlTemplate shellTemplate)
            {
                win.Template = shellTemplate;
                win.ApplyTemplate();
            }
            else
            {
                win.ApplyTemplate();
            }

            // [SECTION 03] Bind TitleBarHeight & TitleBar slots onto active template host
            ControlTemplate? hostTemplate = (templateHost as Control)?.Template;
            if (hostTemplate?.FindName("PART_TitleBarArea", templateHost) is FrameworkElement partTitleBar)
            {
                BindingOperations.SetBinding(
                    partTitleBar,
                    FrameworkElement.HeightProperty,
                    new Binding { Source = win, Path = new PropertyPath("(0)", TitleBarHeightProperty) });
            }
            if (embeddedFrame == null
                && hostTemplate?.FindName("PART_TitleBarLeading", templateHost) is ContentPresenter partTitleLeading)
            {
                BindingOperations.SetBinding(
                    partTitleLeading,
                    ContentPresenter.ContentProperty,
                    new Binding { Source = win, Path = new PropertyPath("(0)", TitleBarLeadingProperty) });
            }
            if (embeddedFrame == null
                && hostTemplate?.FindName("PART_TitleBarCenter", templateHost) is ContentPresenter partTitleCenter)
            {
                BindingOperations.SetBinding(
                    partTitleCenter,
                    ContentPresenter.ContentProperty,
                    new Binding { Source = win, Path = new PropertyPath("(0)", TitleBarCenterProperty) });
            }
            if (embeddedFrame == null
                && hostTemplate?.FindName("PART_TitleBarTrailing", templateHost) is ContentPresenter partTitleTrailing)
            {
                BindingOperations.SetBinding(
                    partTitleTrailing,
                    ContentPresenter.ContentProperty,
                    new Binding { Source = win, Path = new PropertyPath("(0)", TitleBarTrailingProperty) });
            }

            // [SECTION 03 / 07] Wire custom TitleBar chrome + Modern Focus engine
            bool enableTitleBar = ResolveOption(win, EnableTitleBarProperty, DefaultEnableTitleBar);
            bool enableFocus = ResolveOption(win, EnableModernFocusProperty, DefaultEnableModernFocus);
            bool suppressModal = ResolveOption(win, SuppressFocusOnModalExitProperty, DefaultSuppressFocusOnModalExit);
            bool clearClick = ResolveOption(win, ClearFocusOnClickAnywhereProperty, DefaultClearFocusOnClickAnywhere);

            if (enableTitleBar && !win.AllowsTransparency)
            {
                TryAttachShellTitleBar(win, templateHost, hostTemplate);
            }
            else if (enableFocus)
            {
                TryAttachModernFocusHook(win, enableModernStyle: true, suppressOnModalExit: suppressModal, clearOnClickAnywhere: clearClick);
            }

            win.SetValue(IsShellAppliedProperty, true);
        }

        private static void TryAttachShellTitleBar(Window win, FrameworkElement? templateHost = null, ControlTemplate? hostTemplate = null)
        {
            if (win.AllowsTransparency || (bool)win.GetValue(IsTitleBarAttachedProperty))
                return;

            if (templateHost == null)
            {
                if (win.Content is LumoraFrame embeddedFrame)
                {
                    if (!embeddedFrame.IsLoaded) embeddedFrame.ApplyTemplate();
                    templateHost = embeddedFrame;
                }
                else
                {
                    templateHost = win;
                }
            }
            hostTemplate ??= (templateHost as Control)?.Template;

            var btnMin = (hostTemplate?.FindName("PART_BtnMin", templateHost) ?? win.Template?.FindName("PART_BtnMin", win) ?? win.FindName("btnMin")) as Button;
            var btnMax = (hostTemplate?.FindName("PART_BtnMax", templateHost) ?? win.Template?.FindName("PART_BtnMax", win) ?? win.FindName("btnMax")) as Button;
            var btnClose = (hostTemplate?.FindName("PART_BtnClose", templateHost) ?? win.Template?.FindName("PART_BtnClose", win) ?? win.FindName("btnClose")) as Button;
            var titleBar = (hostTemplate?.FindName("PART_TitleBarArea", templateHost) ?? win.Template?.FindName("PART_TitleBarArea", win) ?? win.FindName("TitleBarArea") ?? win.FindName("TitleBar")) as FrameworkElement;

            if (btnClose != null || titleBar != null)
            {
                bool enableFocus = ResolveOption(win, EnableModernFocusProperty, DefaultEnableModernFocus);
                bool suppressModal = ResolveOption(win, SuppressFocusOnModalExitProperty, DefaultSuppressFocusOnModalExit);
                bool clearClick = ResolveOption(win, ClearFocusOnClickAnywhereProperty, DefaultClearFocusOnClickAnywhere);
                var menuMode = ResolveOption(win, TitleBarMenuModeProperty, DefaultTitleBarMenuMode);
                var inactiveEffect = ResolveOption(win, InactiveEffectProperty, DefaultInactiveEffect);

                AttachTitleBar(
                    win,
                    btnMin,
                    btnMax,
                    btnClose,
                    titleBar,
                    menuMode: menuMode,
                    enableModernFocus: enableFocus,
                    suppressOnModalExit: suppressModal,
                    clearOnClickAnywhere: clearClick,
                    inactiveEffect: inactiveEffect);

                var btnAppMenu = (hostTemplate?.FindName("PART_BtnAppMenu", templateHost) ?? win.Template?.FindName("PART_BtnAppMenu", win)) as Button;
                var btnAppDots = (hostTemplate?.FindName("PART_BtnAppDots", templateHost) ?? win.Template?.FindName("PART_BtnAppDots", win)) as Button;
                AttachTitleBarAppMenuButton(win, btnAppMenu, null);
                AttachTitleBarAppMenuButton(win, btnAppDots, null);
            }
        }

        #endregion

        #endregion

        #region 5. [SERVICE] PERSISTENCE SERVICE (JSON SETTINGS & WINDOW STATE)

        private static readonly JsonSerializerOptions _settingsJsonOptions = new()
        {
            WriteIndented = true,
            NumberHandling = JsonNumberHandling.AllowNamedFloatingPointLiterals,
            Converters = { new JsonStringEnumConverter() }
        };

        /// <summary>
        /// Represents persisted Window size, position, and maximized state.
        /// </summary>
        public sealed class LumoraWindowState
        {
            public double Left { get; set; } = double.NaN;
            public double Top { get; set; } = double.NaN;
            public double Width { get; set; } = double.NaN;
            public double Height { get; set; } = double.NaN;
            public bool IsMaximized { get; set; }
        }

        private static string? _resolvedSettingsPath;

        /// <summary>
        /// Resolves the JSON settings file path. When <paramref name="machineWide"/> is true (default),
        /// targets CommonApplicationData (C:\ProgramData\{appName}\settings.json) for shared non-user storage
        /// with automatic fallback to LocalApplicationData if write access is denied.
        /// </summary>
        public static string GetSettingsFilePath(string? appName = null, bool machineWide = true, string fileName = "settings.json")
        {
            if (_resolvedSettingsPath != null)
                return _resolvedSettingsPath;

            string name = string.IsNullOrWhiteSpace(appName)
                ? (Assembly.GetEntryAssembly()?.GetName().Name ?? "LumoraApp")
                : appName;

            var preferredRoot = machineWide
                ? Environment.SpecialFolder.CommonApplicationData
                : Environment.SpecialFolder.LocalApplicationData;

            string preferredDir = System.IO.Path.Combine(Environment.GetFolderPath(preferredRoot), name);
            string preferredFile = System.IO.Path.Combine(preferredDir, fileName);

            if (machineWide && !CanWriteDirectory(preferredDir))
            {
                string fallbackDir = System.IO.Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    name);
                try { System.IO.Directory.CreateDirectory(fallbackDir); } catch { }
                _resolvedSettingsPath = System.IO.Path.Combine(fallbackDir, fileName);
                return _resolvedSettingsPath;
            }

            _resolvedSettingsPath = preferredFile;
            return _resolvedSettingsPath;
        }

        private static bool CanWriteDirectory(string directory)
        {
            try
            {
                System.IO.Directory.CreateDirectory(directory);
                string probe = System.IO.Path.Combine(directory, $".write_{Guid.NewGuid():N}.tmp");
                System.IO.File.WriteAllText(probe, "");
                System.IO.File.Delete(probe);
                return true;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Loads settings from JSON (creating defaults on disk if missing or unreadable).
        /// </summary>
        public static T LoadSettings<T>(string? appName = null, bool machineWide = true) where T : class, new()
            => LoadSettings<T>(appName, machineWide, out _);

        /// <summary>
        /// Loads settings from JSON (creating defaults on disk if missing or unreadable)
        /// and reports whether an existing file was successfully parsed.
        /// </summary>
        public static T LoadSettings<T>(string? appName, bool machineWide, out bool loadedFromDisk) where T : class, new()
        {
            string path = GetSettingsFilePath(appName, machineWide);
            loadedFromDisk = false;

            try
            {
                if (System.IO.File.Exists(path))
                {
                    string json = System.IO.File.ReadAllText(path);
                    var parsed = JsonSerializer.Deserialize<T>(json, _settingsJsonOptions);
                    if (parsed != null)
                    {
                        loadedFromDisk = true;
                        return parsed;
                    }
                }
            }
            catch { }

            var defaults = new T();
            SaveSettings(defaults, appName, machineWide);
            return defaults;
        }

        /// <summary>
        /// Atomically saves settings to JSON using readable indented formatting.
        /// </summary>
        public static void SaveSettings<T>(T settings, string? appName = null, bool machineWide = true) where T : class
        {
            if (settings == null) return;
            try
            {
                string path = GetSettingsFilePath(appName, machineWide);
                string? dir = System.IO.Path.GetDirectoryName(path);
                if (!string.IsNullOrEmpty(dir) && !System.IO.Directory.Exists(dir))
                    System.IO.Directory.CreateDirectory(dir);

                string json = JsonSerializer.Serialize(settings, _settingsJsonOptions);
                string tmp = path + ".tmp";
                System.IO.File.WriteAllText(tmp, json);
                System.IO.File.Move(tmp, path, overwrite: true);
            }
            catch { }
        }

        /// <summary>
        /// Restores saved Window size, screen-clamped position, and Maximized state,
        /// then tracks live changes and invokes <paramref name="saveCallback"/> on close.
        /// Call after AttachTitleBar so custom DWM maximize bounds stay intact.
        /// </summary>
        public static void AttachWindowPersistence(Window window, LumoraWindowState state, Action? saveCallback = null)
        {
            if (window == null || state == null) return;

            bool isValidWidth = !double.IsNaN(state.Width) && !double.IsInfinity(state.Width) && state.Width >= 200;
            bool isValidHeight = !double.IsNaN(state.Height) && !double.IsInfinity(state.Height) && state.Height >= 200;
            bool isValidPos = !double.IsNaN(state.Left) && !double.IsInfinity(state.Left)
                           && !double.IsNaN(state.Top) && !double.IsInfinity(state.Top);

            double screenLeft = SystemParameters.VirtualScreenLeft;
            double screenTop = SystemParameters.VirtualScreenTop;
            double screenWidth = Math.Max(320, SystemParameters.VirtualScreenWidth);
            double screenHeight = Math.Max(240, SystemParameters.VirtualScreenHeight);

            if (isValidWidth)
            {
                double minW = window.MinWidth > 0 ? window.MinWidth : 200;
                window.Width = Math.Clamp(state.Width, minW, screenWidth);
            }
            if (isValidHeight)
            {
                double minH = window.MinHeight > 0 ? window.MinHeight : 200;
                window.Height = Math.Clamp(state.Height, minH, screenHeight);
            }

            if (isValidPos)
            {
                double targetW = !double.IsNaN(window.Width) && window.Width > 0 ? window.Width : 900;
                double targetH = !double.IsNaN(window.Height) && window.Height > 0 ? window.Height : 600;
                double maxLeft = screenLeft + Math.Max(0, screenWidth - targetW);
                double maxTop = screenTop + Math.Max(0, screenHeight - targetH);

                window.WindowStartupLocation = WindowStartupLocation.Manual;
                window.Left = Math.Clamp(state.Left, screenLeft, maxLeft);
                window.Top = Math.Clamp(state.Top, screenTop, maxTop);
            }

            bool applyMaximized = state.IsMaximized;
            bool isRestoring = true;

            RoutedEventHandler? loadedHandler = null;
            loadedHandler = (_, _) =>
            {
                window.Loaded -= loadedHandler;
                if (applyMaximized)
                    window.WindowState = WindowState.Maximized;
                isRestoring = false;
            };
            window.Loaded += loadedHandler;

            void CaptureNormalBounds()
            {
                if (isRestoring) return;
                if (window.WindowState == WindowState.Normal)
                {
                    if (!double.IsNaN(window.Left) && !double.IsInfinity(window.Left)) state.Left = window.Left;
                    if (!double.IsNaN(window.Top) && !double.IsInfinity(window.Top)) state.Top = window.Top;
                    if (window.ActualWidth > 0) state.Width = window.ActualWidth;
                    if (window.ActualHeight > 0) state.Height = window.ActualHeight;
                    state.IsMaximized = false;
                }
                else if (window.WindowState == WindowState.Maximized)
                {
                    state.IsMaximized = true;
                    Rect rb = window.RestoreBounds;
                    if (!rb.IsEmpty && rb.Width >= 200 && rb.Height >= 200 && !double.IsInfinity(rb.Left) && !double.IsInfinity(rb.Top))
                    {
                        state.Left = rb.Left;
                        state.Top = rb.Top;
                        state.Width = rb.Width;
                        state.Height = rb.Height;
                    }
                }
            }

            window.LocationChanged += (_, _) => CaptureNormalBounds();
            window.SizeChanged += (_, _) => CaptureNormalBounds();
            window.StateChanged += (_, _) => CaptureNormalBounds();
            window.Closing += (_, _) =>
            {
                isRestoring = false;
                CaptureNormalBounds();
                saveCallback?.Invoke();
            };
        }

        private static void AttachAutoWindowPersistence(Window window, string? appName, bool machineWide)
        {
            if (window == null) return;
            try
            {
                string settingsFile = GetSettingsFilePath(appName, machineWide);
                string dir = System.IO.Path.GetDirectoryName(settingsFile) ?? ".";
                string safeType = window.GetType().Name;
                foreach (char c in System.IO.Path.GetInvalidFileNameChars())
                    safeType = safeType.Replace(c, '_');
                string winPath = System.IO.Path.Combine(dir, $"window_{safeType}.json");

                LumoraWindowState state = new();
                try
                {
                    if (System.IO.File.Exists(winPath))
                    {
                        string json = System.IO.File.ReadAllText(winPath);
                        var parsed = JsonSerializer.Deserialize<LumoraWindowState>(json, _settingsJsonOptions);
                        if (parsed != null) state = parsed;
                    }
                }
                catch { }

                AttachWindowPersistence(window, state, () =>
                {
                    try
                    {
                        if (!System.IO.Directory.Exists(dir))
                            System.IO.Directory.CreateDirectory(dir);
                        string json = JsonSerializer.Serialize(state, _settingsJsonOptions);
                        string tmp = winPath + ".tmp";
                        System.IO.File.WriteAllText(tmp, json);
                        System.IO.File.Move(tmp, winPath, overwrite: true);
                    }
                    catch { }
                });
            }
            catch { }
        }

        #endregion
    }

    #region 6. [CORE SHELL HOST] EMBEDDED FRAME HOST (LumoraFrame)

    /// <summary>
    /// Embedded modern shell host placed inside <c>&lt;Window WindowStyle="None" Style="{StaticResource LumoraWindowStyle}"&gt;</c>.
    /// Because Visual Studio's WPF XAML Designer renders controls inside <c>Window.Content</c> (not root <c>Window.Template</c>),
    /// wrapping window content in <c>&lt;lumora:LumoraFrame&gt;</c> displays the full custom TitleBar, slots, and Caption Buttons live at Design Time AND Runtime.
    /// </summary>
    public class LumoraFrame : ContentControl
    {
        public static readonly DependencyProperty TitleBarLeadingProperty =
            DependencyProperty.Register(
                nameof(TitleBarLeading),
                typeof(object),
                typeof(LumoraFrame),
                new PropertyMetadata(null));

        public object? TitleBarLeading
        {
            get => GetValue(TitleBarLeadingProperty);
            set => SetValue(TitleBarLeadingProperty, value);
        }

        public static readonly DependencyProperty TitleBarCenterProperty =
            DependencyProperty.Register(
                nameof(TitleBarCenter),
                typeof(object),
                typeof(LumoraFrame),
                new PropertyMetadata(null));

        public object? TitleBarCenter
        {
            get => GetValue(TitleBarCenterProperty);
            set => SetValue(TitleBarCenterProperty, value);
        }

        public static readonly DependencyProperty TitleBarTrailingProperty =
            DependencyProperty.Register(
                nameof(TitleBarTrailing),
                typeof(object),
                typeof(LumoraFrame),
                new PropertyMetadata(null));

        public object? TitleBarTrailing
        {
            get => GetValue(TitleBarTrailingProperty);
            set => SetValue(TitleBarTrailingProperty, value);
        }

        public static readonly DependencyProperty AppMenuProperty =
            DependencyProperty.Register(
                nameof(AppMenu),
                typeof(ContextMenu),
                typeof(LumoraFrame),
                new PropertyMetadata(null));

        public ContextMenu? AppMenu
        {
            get => (ContextMenu?)GetValue(AppMenuProperty);
            set => SetValue(AppMenuProperty, value);
        }

        static LumoraFrame()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(LumoraFrame), new FrameworkPropertyMetadata(typeof(LumoraFrame)));
        }

        public LumoraFrame()
        {
            Focusable = false;
            IsTabStop = false;
            FocusVisualStyle = null;
        }
    }

    /// <summary>
    /// Safely converts Window.Icon values to ImageSource without throwing in XAML Designer surrogates.
    /// </summary>
    public sealed class SafeImageSourceConverter : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, System.Globalization.CultureInfo culture)
        {
            if (value is System.Windows.Media.ImageSource imageSource)
                return imageSource;

            if (value is string path && !string.IsNullOrWhiteSpace(path))
            {
                try
                {
                    if (Uri.TryCreate(path, UriKind.RelativeOrAbsolute, out var uri))
                    {
                        var bmp = new System.Windows.Media.Imaging.BitmapImage();
                        bmp.BeginInit();
                        bmp.UriSource = uri;
                        bmp.CacheOption = System.Windows.Media.Imaging.BitmapCacheOption.OnLoad;
                        bmp.EndInit();
                        return bmp;
                    }
                }
                catch
                {
                    return null;
                }
            }

            return null;
        }

        public object ConvertBack(object? value, Type targetType, object? parameter, System.Globalization.CultureInfo culture)
            => Binding.DoNothing;
    }

    #endregion
}
