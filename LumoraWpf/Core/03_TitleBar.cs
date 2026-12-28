using System;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Threading;
using Point = System.Windows.Point;

namespace Lumora.Wpf
{
    /// <summary>
    /// Specifies the right-click context menu mode for the custom TitleBar.
    /// </summary>
    public enum TitleBarMenuMode
    {
        /// <summary>
        /// Modern bilingual vector-styled context menu with smooth animations and DWM drop shadow.
        /// </summary>
        Modern,

        /// <summary>
        /// Standard native Windows Win32 system menu (via SystemCommands.ShowSystemMenu).
        /// </summary>
        Classic,

        /// <summary>
        /// No context menu; right-clicking on the title bar is completely suppressed.
        /// </summary>
        None
    }

    /// <summary>
    /// Specifies the visual dimming effect applied to the TitleBar when the Window is inactive (deactivated).
    /// </summary>
    public enum TitleBarInactiveEffect
    {
        /// <summary>
        /// No inactive effect - TitleBar and elements retain full opacity when unfocused.
        /// </summary>
        None = 0,

        /// <summary>
        /// Dims title, icon, and caption buttons (0.55 opacity) while keeping the TitleBar background intact.
        /// Standard modern Windows 11 Fluent UX convention.
        /// </summary>
        ElementsOnly = 1,

        /// <summary>
        /// Dims elements (0.55 opacity) AND dims the TitleBar background itself (0.70 opacity) when inactive.
        /// </summary>
        Full = 2,

        /// <summary>
        /// Alias for Full.
        /// </summary>
        TitleBarAndElements = 2
    }

    /// <summary>
    /// Specifies the visual style and hit-area geometry of TitleBar caption buttons (Minimize, Maximize, Close).
    /// </summary>
    public enum CaptionStyleMode
    {
        /// <summary>
        /// Standard full-height rectangular Windows 11 caption buttons (Default).
        /// </summary>
        Classic,

        /// <summary>
        /// Modern rounded-corner inset buttons with a calm soft-red hover on Close.
        /// </summary>
        Rounded
    }

    /// <summary>
    /// Specifies the visibility and interactivity state of an individual TitleBar caption button (Minimize, Maximize, Close).
    /// </summary>
    public enum CaptionButtonState
    {
        /// <summary>
        /// The button is visible and enabled (Default).
        /// </summary>
        Visible,

        /// <summary>
        /// The button remains visible in the TitleBar layout but appears dimmed and is non-interactive.
        /// </summary>
        Disabled,

        /// <summary>
        /// The button is completely hidden and takes no layout space.
        /// </summary>
        Collapsed
    }

    /// <summary>
    /// Specifies the placement and visual style of the optional TitleBar AppMenu button.
    /// </summary>
    public enum TitleBarAppMenuMode
    {
        /// <summary>
        /// No AppMenu button is shown; the window icon stays static (Default).
        /// </summary>
        None,

        /// <summary>
        /// Clickable AppMenu button wrapping the window icon and a subtle dropdown chevron (shows chevron alone if ShowWindowIcon=False).
        /// </summary>
        IconWithArrow,

        /// <summary>
        /// Vertical 3-dots AppMenu button positioned before the window icon and title.
        /// </summary>
        DotsBeforeIcon
    }

    /// <summary>
    /// Specifies whether the application allows multiple instances or enforces a single instance.
    /// </summary>
    public enum InstanceMode
    {
        /// <summary>
        /// Default OS behavior: Allows opening multiple instances/windows simultaneously.
        /// </summary>
        Multiple,

        /// <summary>
        /// Single instance only: Brings existing window to the front and prevents duplicate launch.
        /// </summary>
        Single
    }

    // =========================================================================
    // SECTION 03: Custom TitleBar, Chrome, Snap Layouts & System Menu [CORE SHELL MODULE]
    // Circle: LumoraStyles.xaml [SECTION 03 + CORE SHELL Template] <-> Core/03_TitleBar.cs <-> LumoraCore.cs [SECTION 03]
    // Automatically attached by Style="{StaticResource LumoraWindowStyle}".
    // Disable or customize per-window via lumora:LumoraCore.* in XAML or ConfigureDefaults() in C#.
    // =========================================================================
    public static partial class LumoraCore
    {
        #region SECTION 03: TITLEBAR ENGINE

        private const int WM_NCHITTEST = 0x0084;
        private const int WM_NCLBUTTONDBLCLK = 0x00A3;
        private const int WM_NCRBUTTONDOWN = 0x00A4;
        private const int WM_NCRBUTTONUP = 0x00A5;
        private const int WM_NCLBUTTONDOWN = 0x00A1;
        private const int WM_NCLBUTTONUP = 0x00A2;
        private const int WM_NCMOUSEMOVE = 0x00A0;
        private const int WM_MOUSEMOVE = 0x0200;
        private const int WM_NCMOUSELEAVE = 0x02A2;
        private const int WM_MOUSELEAVE = 0x02A3;
        private const int HTMAXBUTTON = 9;

        public enum DWMWINDOWATTRIBUTE
        {
            DWMWA_WINDOW_CORNER_PREFERENCE = 33,
            DWMWA_BORDER_COLOR = 34
        }

        public enum DWM_WINDOW_CORNER_PREFERENCE
        {
            DWMWCP_DEFAULT = 0,
            DWMWCP_DONOTROUND = 1,
            DWMWCP_ROUND = 2,
            DWMWCP_ROUNDSMALL = 3
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct MARGINS
        {
            public int cxLeftWidth;
            public int cxRightWidth;
            public int cyTopHeight;
            public int cyBottomHeight;
        }

        [DllImport("dwmapi.dll", CharSet = CharSet.Unicode, PreserveSig = false)]
        internal static extern void DwmSetWindowAttribute(IntPtr hwnd, DWMWINDOWATTRIBUTE attribute, ref DWM_WINDOW_CORNER_PREFERENCE pvAttribute, uint cbAttribute);

        [DllImport("dwmapi.dll", CharSet = CharSet.Unicode, PreserveSig = false)]
        internal static extern void DwmSetWindowAttribute(IntPtr hwnd, DWMWINDOWATTRIBUTE attribute, ref uint pvAttribute, uint cbAttribute);

        [DllImport("dwmapi.dll")]
        private static extern int DwmExtendFrameIntoClientArea(IntPtr hWnd, ref MARGINS pMarInset);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter, int X, int Y, int cx, int cy, uint uFlags);

        private const uint SWP_NOSIZE = 0x0001;
        private const uint SWP_NOMOVE = 0x0002;
        private const uint SWP_NOZORDER = 0x0004;
        private const uint SWP_NOACTIVATE = 0x0010;
        private const uint SWP_FRAMECHANGED = 0x0020;

        [DllImport("user32.dll")]
        private static extern bool TrackMouseEvent(ref TRACKMOUSEEVENT lpEventTrack);

        [StructLayout(LayoutKind.Sequential)]
        private struct TRACKMOUSEEVENT
        {
            public uint cbSize;
            public uint dwFlags;
            public IntPtr hwndTrack;
            public uint dwHoverTime;
        }

        private const uint TME_LEAVE = 0x00000002;
        private const uint TME_NONCLIENT = 0x00000010;

        [DllImport("user32.dll")]
        private static extern IntPtr SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);

        [DllImport("user32.dll")]
        private static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

        [DllImport("user32.dll")]
        private static extern bool IsIconic(IntPtr hWnd);

        [DllImport("user32.dll")]
        private static extern bool SetForegroundWindow(IntPtr hWnd);

        [DllImport("user32.dll")]
        private static extern bool AllowSetForegroundWindow(int dwProcessId);

        [DllImport("user32.dll")]
        private static extern bool PostMessage(IntPtr hWnd, int Msg, IntPtr wParam, IntPtr lParam);

        [StructLayout(LayoutKind.Sequential)]
        private struct POINT
        {
            public int X;
            public int Y;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct MONITOR_RECT
        {
            public int Left;
            public int Top;
            public int Right;
            public int Bottom;
        }

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
        private sealed class MONITORINFO
        {
            public int cbSize = Marshal.SizeOf(typeof(MONITORINFO));
            public MONITOR_RECT rcMonitor;
            public MONITOR_RECT rcWork;
            public int dwFlags;
        }

        [DllImport("user32.dll")]
        private static extern IntPtr MonitorFromPoint(POINT pt, uint dwFlags);

        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        private static extern bool GetMonitorInfo(IntPtr hMonitor, MONITORINFO lpmi);

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool GetCursorPos(out POINT lpPoint);

        [DllImport("user32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool IsWindowArranged(IntPtr hwnd);

        private static bool? _isWindowArrangedSupported = null;

        private static bool IsWindowSnapped(IntPtr hwnd)
        {
            if (hwnd == IntPtr.Zero) return false;

            if (_isWindowArrangedSupported != false)
            {
                try
                {
                    bool arranged = IsWindowArranged(hwnd);
                    _isWindowArrangedSupported = true;
                    return arranged;
                }
                catch (EntryPointNotFoundException)
                {
                    _isWindowArrangedSupported = false;
                }
                catch
                {
                    return false;
                }
            }

            return false;
        }

        private const int WM_SYSCOMMAND = 0x0112;
        private const int SC_MOVE = 0xF010;
        private const int SC_SIZE = 0xF000;
        private const int SC_MAXIMIZE = 0xF030;
        private const int SC_RESTORE = 0xF120;
        private const int WM_ENTERSIZEMOVE = 0x0231;
        private const int WM_EXITSIZEMOVE = 0x0232;

        /// <summary>
        /// Represents persisted window position, dimensions, and state for settings storage.
        /// </summary>
        public struct WindowBoundsState
        {
            public double Width { get; set; }
            public double Height { get; set; }
            public double Top { get; set; }
            public double Left { get; set; }
            public bool IsMaximized { get; set; }

            public WindowBoundsState(double width, double height, double top = double.NaN, double left = double.NaN, bool isMaximized = false)
            {
                Width = width;
                Height = height;
                Top = top;
                Left = left;
                IsMaximized = isMaximized;
            }
        }

        /// <summary>
        /// One-line window bounds persistence: accepts any settings object (e.g. AppSettings.Current, Properties.Settings.Default)
        /// containing properties for Width/Height/Top/Left/IsMaximized (or WindowWidth/WindowHeight/WindowTop/WindowLeft)
        /// and an optional Save() method.
        /// </summary>
        public static void AttachWindowBounds(Window window, object? settings)
        {
            if (settings == null) return;

            var type = settings.GetType();
            var propWidth = type.GetProperty("WindowWidth") ?? type.GetProperty("Width");
            var propHeight = type.GetProperty("WindowHeight") ?? type.GetProperty("Height");
            var propTop = type.GetProperty("WindowTop") ?? type.GetProperty("Top");
            var propLeft = type.GetProperty("WindowLeft") ?? type.GetProperty("Left");
            var propMax = type.GetProperty("IsMaximized") ?? type.GetProperty("Maximized");
            var methodSave = type.GetMethod("Save", Type.EmptyTypes);

            AttachWindowBounds(window,
                loadBounds: () =>
                {
                    double w = propWidth != null ? Convert.ToDouble(propWidth.GetValue(settings)) : 0;
                    double h = propHeight != null ? Convert.ToDouble(propHeight.GetValue(settings)) : 0;
                    double top = propTop != null ? Convert.ToDouble(propTop.GetValue(settings)) : double.NaN;
                    double left = propLeft != null ? Convert.ToDouble(propLeft.GetValue(settings)) : double.NaN;
                    bool isMax = propMax != null && Convert.ToBoolean(propMax.GetValue(settings));
                    return new WindowBoundsState(w, h, top, left, isMax);
                },
                saveBounds: state =>
                {
                    if (propWidth != null && propWidth.CanWrite) propWidth.SetValue(settings, Convert.ChangeType(state.Width, propWidth.PropertyType));
                    if (propHeight != null && propHeight.CanWrite) propHeight.SetValue(settings, Convert.ChangeType(state.Height, propHeight.PropertyType));
                    if (propTop != null && propTop.CanWrite) propTop.SetValue(settings, Convert.ChangeType(state.Top, propTop.PropertyType));
                    if (propLeft != null && propLeft.CanWrite) propLeft.SetValue(settings, Convert.ChangeType(state.Left, propLeft.PropertyType));
                    if (propMax != null && propMax.CanWrite) propMax.SetValue(settings, Convert.ChangeType(state.IsMaximized, propMax.PropertyType));
                    methodSave?.Invoke(settings, null);
                });
        }

        /// <summary>
        /// Restores window dimensions/position on startup and automatically saves them on drag/resize completion (WM_EXITSIZEMOVE) or state change.
        /// Matches KeyStatus & XLUnlocker persistence pattern.
        /// </summary>
        public static void AttachWindowBounds(
            Window window,
            Func<WindowBoundsState> loadBounds,
            Action<WindowBoundsState> saveBounds)
        {
            // 1. Restore bounds immediately before window is shown
            var initial = loadBounds();
            if (initial.Width > 0 && initial.Height > 0)
            {
                window.Width = initial.Width;
                window.Height = initial.Height;
            }

            if (!double.IsNaN(initial.Top) && !double.IsNaN(initial.Left))
            {
                window.WindowStartupLocation = WindowStartupLocation.Manual;
                window.Top = initial.Top;
                window.Left = initial.Left;
            }
            else
            {
                window.WindowStartupLocation = WindowStartupLocation.CenterScreen;
            }

            if (initial.IsMaximized)
            {
                window.SourceInitialized += (s, e) => { window.WindowState = WindowState.Maximized; };
            }

            void PerformSave()
            {
                if (window.WindowState == WindowState.Minimized)
                    return;

                bool isMax = window.WindowState == WindowState.Maximized;
                Rect bounds = (window.WindowState == WindowState.Normal)
                    ? new Rect(window.Left, window.Top, window.Width, window.Height)
                    : window.RestoreBounds;

                saveBounds(new WindowBoundsState(bounds.Width, bounds.Height, bounds.Top, bounds.Left, isMax));
            }

            // 2. Save on state change (Maximize / Restore)
            window.StateChanged += (s, e) => PerformSave();

            // 3. Save on WM_EXITSIZEMOVE (fires once when user releases mouse after dragging/resizing)
            window.SourceInitialized += (s, e) =>
            {
                var hwnd = new WindowInteropHelper(window).Handle;
                var source = HwndSource.FromHwnd(hwnd);
                source?.AddHook((IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled) =>
                {
                    if (msg == WM_EXITSIZEMOVE)
                    {
                        PerformSave();
                    }
                    return IntPtr.Zero;
                });
            };
        }

        /// <summary>
        /// Creates a modern, high-performance WPF ContextMenu for the TitleBar matching KeyStatus & XLUnlocker.
        /// Includes Restore, Move, Size, Minimize, Maximize, Close, wired to native system commands and icons.
        /// </summary>
        public static ContextMenu CreateTitleMenu(Window window)
        {
            var menu = new ContextMenu
            {
                MinWidth = 170,
                FontSize = 11.5
            };

            if (Application.Current?.TryFindResource("TitleMenuStyle") is Style menuStyle)
            {
                menu.Style = menuStyle;
            }

            var itemStyle = Application.Current?.TryFindResource("TitleItemStyle") as Style;
            var sepStyle = Application.Current?.TryFindResource("TitleSeparatorStyle") as Style;

            MenuItem CreateItem(string resourceKey, string defaultAr, string defaultEn, string pathData, double strokeThickness, Action onClick)
            {
                string header = GetString(resourceKey, window.FlowDirection == FlowDirection.RightToLeft ? defaultAr : defaultEn);
                var item = new MenuItem
                {
                    Header = header,
                    MinHeight = 24
                };
                if (itemStyle != null) item.Style = itemStyle;

                var path = new System.Windows.Shapes.Path
                {
                    Data = Geometry.Parse(pathData),
                    Stretch = Stretch.Uniform,
                    Width = 10,
                    Height = 10,
                    StrokeThickness = strokeThickness,
                    Fill = Brushes.Transparent,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    VerticalAlignment = VerticalAlignment.Center,
                    SnapsToDevicePixels = true
                };
                path.SetResourceReference(System.Windows.Shapes.Shape.StrokeProperty, "TextPrimary");
                item.Icon = path;

                item.Click += (s, e) => onClick();
                return item;
            }

            var menuRestore = CreateItem(
                "str_Restore", "استعادة", "Restore",
                "M 1.625 3.375 h 4.5 a 0.5 0.5 0 0 1 0.5 0.5 v 4.5 a 0.5 0.5 0 0 1 -0.5 0.5 h -4.5 a 0.5 0.5 0 0 1 -0.5 -0.5 v -4.5 a 0.5 0.5 0 0 1 0.5 -0.5 z M 3.375 1.625 a 0.5 0.5 0 0 1 0.5 -0.5 h 3.5 a 1.5 1.5 0 0 1 1.5 1.5 v 3.5 a 0.5 0.5 0 0 1 -0.5 0.5",
                1.0,
                () => { if (window.WindowState == WindowState.Maximized) SystemCommands.RestoreWindow(window); });

            var menuMove = CreateItem(
                "str_Move", "نقل", "Move",
                "M 3.5 2.5 L 5 1 L 6.5 2.5 M 3.5 7.5 L 5 9 L 6.5 7.5 M 2.5 3.5 L 1 5 L 2.5 6.5 M 7.5 3.5 L 9 5 L 7.5 6.5",
                1.0,
                () => { if (window.WindowState != WindowState.Maximized) SendMessage(new WindowInteropHelper(window).Handle, WM_SYSCOMMAND, SC_MOVE, 0); });

            var menuSize = CreateItem(
                "str_Size", "الحجم", "Size",
                window.FlowDirection == FlowDirection.RightToLeft
                    ? "M 9 1 L 1 9 M 7 1 L 9 1 L 9 3 M 3 9 L 1 9 L 1 7"
                    : "M 1 1 L 9 9 M 3 1 L 1 1 L 1 3 M 7 9 L 9 9 L 9 7",
                1.0,
                () => { if (window.WindowState != WindowState.Maximized) SendMessage(new WindowInteropHelper(window).Handle, WM_SYSCOMMAND, SC_SIZE, 0); });

            var menuMinimize = CreateItem(
                "str_Minimize", "تصغير", "Minimize",
                "M 1,5 L 9,5",
                1.0,
                () => { if (IsWindowMinimizeAllowed(window)) SystemCommands.MinimizeWindow(window); });

            var menuMaximize = CreateItem(
                "str_Maximize", "تكبير", "Maximize",
                "M 2.75 2.25 h 4.5 a 0.5 0.5 0 0 1 0.5 0.5 v 4.5 a 0.5 0.5 0 0 1 -0.5 0.5 h -4.5 a 0.5 0.5 0 0 1 -0.5 -0.5 v -4.5 a 0.5 0.5 0 0 1 0.5 -0.5 z",
                1.0,
                () => { if (IsWindowMaximizeAllowed(window) && window.WindowState != WindowState.Maximized) SystemCommands.MaximizeWindow(window); });

            var sep = new Separator();
            if (sepStyle != null) sep.Style = sepStyle;

            var menuClose = CreateItem(
                "str_Close", "إغلاق", "Close",
                "M 1,1 L 9,9 M 1,9 L 9,1",
                2.0,
                () => { if (IsWindowCloseAllowed(window)) window.Close(); });
            menuClose.InputGestureText = "Alt+F4";

            menu.Items.Add(menuRestore);
            menu.Items.Add(menuMove);
            menu.Items.Add(menuSize);
            menu.Items.Add(menuMinimize);
            menu.Items.Add(menuMaximize);
            menu.Items.Add(sep);
            menu.Items.Add(menuClose);

            menu.Opened += (s, e) =>
            {
                bool isRtl = window.FlowDirection == FlowDirection.RightToLeft;
                menuRestore.Header = GetString("str_Restore", isRtl ? "استعادة" : "Restore");
                menuMove.Header = GetString("str_Move", isRtl ? "نقل" : "Move");
                menuSize.Header = GetString("str_Size", isRtl ? "الحجم" : "Size");
                menuMinimize.Header = GetString("str_Minimize", isRtl ? "تصغير" : "Minimize");
                menuMaximize.Header = GetString("str_Maximize", isRtl ? "تكبير" : "Maximize");
                menuClose.Header = GetString("str_Close", isRtl ? "إغلاق" : "Close");

                bool isMax = window.WindowState == WindowState.Maximized;
                bool canMin = IsWindowMinimizeAllowed(window);
                bool canMax = IsWindowMaximizeAllowed(window);
                bool canSize = window.ResizeMode is ResizeMode.CanResize or ResizeMode.CanResizeWithGrip;
                bool canClose = IsWindowCloseAllowed(window);

                menuRestore.IsEnabled = canMax;
                menuRestore.Tag = (!canMax || !isMax) ? "Disabled" : null;
                menuRestore.FontWeight = (canMax && isMax) ? FontWeights.Bold : FontWeights.Normal;
                if (menuRestore.Icon as System.Windows.Shapes.Path is var pathRestore && pathRestore != null)
                    pathRestore.StrokeThickness = (canMax && isMax) ? 1.5 : 1.0;

                menuMove.Tag = isMax ? "Disabled" : null;
                menuSize.IsEnabled = canSize;
                menuSize.Tag = (!canSize || isMax) ? "Disabled" : null;
                if (menuSize.Icon as System.Windows.Shapes.Path is var pathSize && pathSize != null)
                {
                    pathSize.FlowDirection = FlowDirection.LeftToRight;
                    pathSize.Data = Geometry.Parse(
                        isRtl
                        ? "M 9 1 L 1 9 M 7 1 L 9 1 L 9 3 M 3 9 L 1 9 L 1 7"
                        : "M 1 1 L 9 9 M 3 1 L 1 1 L 1 3 M 7 9 L 9 9 L 9 7"
                    );
                }

                menuMinimize.IsEnabled = canMin;
                menuMaximize.IsEnabled = canMax;
                menuMaximize.Tag = (!canMax || isMax) ? "Disabled" : null;
                menuMaximize.FontWeight = (canMax && !isMax) ? FontWeights.Bold : FontWeights.Normal;
                if (menuMaximize.Icon as System.Windows.Shapes.Path is var pathMax && pathMax != null)
                    pathMax.StrokeThickness = (canMax && !isMax) ? 1.5 : 1.0;

                menuClose.IsEnabled = canClose;
            };

            return menu;
        }

        /// <summary>
        /// Attaches the battle-tested Lumora TitleBar Engine to an arbitrary WPF Window.
        /// - Restores native DWM minimize/maximize/restore animation via WindowStyle.SingleBorderWindow.
        /// - Enables Windows 11 rounded corners.
        /// - Fixes 8px multi-monitor maximize clipping bleed.
        /// - Prioritizes top resize cursor hit tests.
        internal static readonly DependencyProperty IsTitleBarAttachedProperty =
            DependencyProperty.RegisterAttached("IsTitleBarAttached", typeof(bool), typeof(LumoraCore), new PropertyMetadata(false));

        /// <summary>
        /// Attached property defining the TitleBarInactiveEffect on the Window, inherited by visual children.
        /// </summary>
        public static readonly DependencyProperty InactiveEffectProperty =
            DependencyProperty.RegisterAttached(
                "InactiveEffect",
                typeof(TitleBarInactiveEffect),
                typeof(LumoraCore),
                new FrameworkPropertyMetadata(TitleBarInactiveEffect.ElementsOnly, FrameworkPropertyMetadataOptions.Inherits));

        public static TitleBarInactiveEffect GetInactiveEffect(DependencyObject obj) =>
            (TitleBarInactiveEffect)obj.GetValue(InactiveEffectProperty);

        public static void SetInactiveEffect(DependencyObject obj, TitleBarInactiveEffect value) =>
            obj.SetValue(InactiveEffectProperty, value);

        private static Mutex? _instanceMutex;
        private static EventWaitHandle? _instanceEvent;
        private static Thread? _instanceWaitThread;

        /// <summary>
        /// Controls whether the application allows multiple instances or enforces a single instance.
        /// In Single mode, attempting to launch another instance brings the existing window to the front and closes the duplicate.
        /// Returns false if another instance was already running and this instance is shutting down.
        /// </summary>
        public static bool SetInstanceMode(InstanceMode mode = InstanceMode.Single, string? appIdentifier = null)
        {
            if (mode == InstanceMode.Multiple) return true;

            string id = appIdentifier 
                ?? Assembly.GetEntryAssembly()?.GetName().Name 
                ?? Process.GetCurrentProcess().ProcessName;

            string mutexName = $"Global\\{id}_Lumora_Instance_Mutex";
            string eventName = $"Global\\{id}_Lumora_Instance_Event";

            _instanceMutex = new Mutex(true, mutexName, out bool createdNew);
            if (!createdNew)
            {
                // Grant foreground activation permission and activate existing process window cleanly
                try
                {
                    Process currentProcess = Process.GetCurrentProcess();
                    foreach (Process process in Process.GetProcessesByName(currentProcess.ProcessName))
                    {
                        if (process.Id != currentProcess.Id)
                        {
                            AllowSetForegroundWindow(process.Id);
                            IntPtr hWnd = process.MainWindowHandle;
                            if (hWnd != IntPtr.Zero)
                            {
                                if (IsIconic(hWnd))
                                    ShowWindow(hWnd, 9 /* SW_RESTORE */);
                                SetForegroundWindow(hWnd);
                            }
                            break;
                        }
                    }
                }
                catch { }

                // Signal first instance to bring its window to front (handles hidden-in-tray state too)
                try
                {
                    using var showEvent = EventWaitHandle.OpenExisting(eventName);
                    showEvent.Set();
                }
                catch { }

                Application.Current?.Shutdown();
                return false;
            }

            // First instance: listen for secondary launches
            try
            {
                _instanceEvent = new EventWaitHandle(false, EventResetMode.AutoReset, eventName);
                _instanceWaitThread = new Thread(() =>
                {
                    while (true)
                    {
                        if (_instanceEvent.WaitOne())
                        {
                            Application.Current?.Dispatcher.BeginInvoke(() =>
                            {
                                var win = Application.Current.MainWindow;
                                if (win != null)
                                {
                                    if (!win.IsVisible)
                                        win.Show();
                                    if (win.WindowState == WindowState.Minimized)
                                    {
                                        IntPtr hwnd = new WindowInteropHelper(win).Handle;
                                        if (hwnd != IntPtr.Zero)
                                            ShowWindow(hwnd, 9 /* SW_RESTORE */);
                                        else
                                            win.WindowState = WindowState.Normal;
                                    }
                                    win.Activate();
                                    win.Focus();
                                }
                            });
                        }
                    }
                })
                { IsBackground = true };
                _instanceWaitThread.Start();
            }
            catch { }

            return true;
        }

        /// <summary>
        /// Enables custom TitleBar handling globally across all current and future windows in the application.
        /// Automatically hooks windows with WindowStyle="None" that define standard controls (btnMin, btnMax, btnClose, TitleBarArea).
        /// If a window omits btnMin or btnMax, those buttons are safely ignored without error.
        /// </summary>
        public static void EnableGlobalTitleBar(
            TitleBarMenuMode menuMode = TitleBarMenuMode.Modern,
            InstanceMode instanceMode = InstanceMode.Multiple,
            bool enableModernFocus = false,
            bool suppressOnModalExit = false,
            bool clearOnClickAnywhere = false,
            TitleBarInactiveEffect inactiveEffect = TitleBarInactiveEffect.ElementsOnly)
        {
            if (instanceMode == InstanceMode.Single && !SetInstanceMode(InstanceMode.Single))
                return;
            EventManager.RegisterClassHandler(typeof(Window), FrameworkElement.LoadedEvent, new RoutedEventHandler((s, e) =>
            {
                if (s is Window win && win.WindowStyle == WindowStyle.None && !(bool)win.GetValue(IsTitleBarAttachedProperty))
                {
                    var btnMin = (win.FindName("btnMin") ?? win.Template?.FindName("PART_BtnMin", win)) as Button;
                    var btnMax = (win.FindName("btnMax") ?? win.Template?.FindName("PART_BtnMax", win)) as Button;
                    var btnClose = (win.FindName("btnClose") ?? win.Template?.FindName("PART_BtnClose", win)) as Button;
                    var titleBar = (win.FindName("TitleBarArea") ?? win.FindName("TitleBar") ?? win.Template?.FindName("PART_TitleBarArea", win)) as FrameworkElement;

                    if (btnClose != null || titleBar != null)
                    {
                        AttachTitleBar(win, btnMin, btnMax, btnClose, titleBar, menuMode,
                            enableModernFocus: enableModernFocus,
                            suppressOnModalExit: suppressOnModalExit,
                            clearOnClickAnywhere: clearOnClickAnywhere,
                            inactiveEffect: inactiveEffect);
                    }
                }
            }));
        }

        /// <summary>
        /// Overload allowing the caller to pass the single word 'ContextMenu' (Window.ContextMenu) as the 6th argument:
        /// LumoraCore.AttachTitleBar(this, btnMin, btnMax, btnClose, TitleBarArea, ContextMenu);
        /// </summary>
        public static void AttachTitleBar(
            Window window,
            Button? btnMin,
            Button? btnMax,
            Button? btnClose,
            FrameworkElement? TitleBarArea,
            ContextMenu? ContextMenu,
            TitleBarInactiveEffect inactiveEffect = TitleBarInactiveEffect.ElementsOnly)
        {
            AttachTitleBar(window, btnMin, btnMax, btnClose, TitleBarArea,
                menuMode: ContextMenu != null ? TitleBarMenuMode.Modern : TitleBarMenuMode.None,
                customContextMenu: ContextMenu,
                inactiveEffect: inactiveEffect);
        }

        /// <summary>
        /// Backward-compatible overload allowing passing boolean sysMenu as the 6th parameter.
        /// </summary>
        public static void AttachTitleBar(
            Window window,
            Button? btnMin,
            Button? btnMax,
            Button? btnClose,
            FrameworkElement? TitleBarArea,
            bool sysMenu,
            ContextMenu? customSysMenu = null,
            bool enableModernFocus = false,
            bool suppressOnModalExit = false,
            bool clearOnClickAnywhere = false,
            TitleBarInactiveEffect inactiveEffect = TitleBarInactiveEffect.ElementsOnly)
        {
            AttachTitleBar(window, btnMin, btnMax, btnClose, TitleBarArea,
                menuMode: sysMenu ? TitleBarMenuMode.Modern : TitleBarMenuMode.None,
                customContextMenu: customSysMenu,
                enableModernFocus: enableModernFocus,
                suppressOnModalExit: suppressOnModalExit,
                clearOnClickAnywhere: clearOnClickAnywhere,
                inactiveEffect: inactiveEffect);
        }

        /// <summary>
        /// Attaches the battle-tested Lumora TitleBar Engine to an arbitrary WPF Window.
        /// Supports 3 Menu Modes: Modern (default styled popup), Classic (native Win32 menu), None (suppressed).
        /// Supports 3 Inactive Effects: ElementsOnly (default), Full / TitleBarAndElements, None.
        /// </summary>
        public static void AttachTitleBar(
            Window window,
            Button? btnMin,
            Button? btnMax,
            Button? btnClose,
            FrameworkElement? TitleBarArea = null,
            TitleBarMenuMode menuMode = TitleBarMenuMode.Modern,
            ContextMenu? customContextMenu = null,
            bool enableModernFocus = false,
            bool suppressOnModalExit = false,
            bool clearOnClickAnywhere = false,
            TitleBarInactiveEffect inactiveEffect = TitleBarInactiveEffect.ElementsOnly)
        {
            window.SetValue(IsTitleBarAttachedProperty, true);
            window.SetValue(InactiveEffectProperty, inactiveEffect);

            // Only create/attach Modern SysMenu when TitleBarMenuMode.Modern is active
            ContextMenu? activeSysMenu = (menuMode == TitleBarMenuMode.Modern)
                ? (customContextMenu ?? ((window.Resources["SysMenu"] as ContextMenu) ?? CreateTitleMenu(window)))
                : null;

            // Ensure GlassFrameThickness is 0 (not 1) so Windows 11 DWM allows native Snap Layouts flyout on hover (HTMAXBUTTON)
            if (System.Windows.Shell.WindowChrome.GetWindowChrome(window) is System.Windows.Shell.WindowChrome chrome
                && chrome.GlassFrameThickness != new Thickness(0))
            {
                chrome.GlassFrameThickness = new Thickness(0);
            }

            bool isCurrentlySnapped = false;

            Border? FindWindowOverlayBorder()
            {
                if (window.Content is LumoraFrame frame)
                {
                    if (frame.Template?.FindName("PART_WindowBorder", frame) is Border frameBorder)
                        return frameBorder;
                }
                return (window.FindName("WindowBorder") as Border)
                    ?? (window.Template?.FindName("PART_WindowBorder", window) as Border)
                    ?? (window.Template?.FindName("WindowBorder", window) as Border);
            }

            FrameworkElement? ResolveMaximizePaddingTarget()
            {
                if (window.Content is LumoraFrame frame)
                {
                    if (frame.Template?.FindName("PART_LayoutRoot", frame) is FrameworkElement frameRoot)
                        return frameRoot;
                }
                return (window.Template?.FindName("PART_LayoutRoot", window) as FrameworkElement)
                    ?? (window.Content as FrameworkElement);
            }

            string ResolveWindowBorderResourceKey()
            {
                return (window.TryFindResource("WindowBorderBrush") ?? Application.Current?.TryFindResource("WindowBorderBrush")) != null
                    ? "WindowBorderBrush"
                    : "BorderColor";
            }

            void ApplyWindowBorder(bool showBorder)
            {
                string borderKey = ResolveWindowBorderResourceKey();

                // 1. Preferred: Zero-Layout-Shift Overlay Border explicitly declared in XAML or LumoraWindowStyle template
                if (FindWindowOverlayBorder() is Border overlayBorder)
                {
                    if (showBorder)
                    {
                        overlayBorder.BorderThickness = new Thickness(1);
                        if (window.TryFindResource(borderKey) != null)
                            overlayBorder.SetResourceReference(Border.BorderBrushProperty, borderKey);
                    }
                    else
                    {
                        overlayBorder.BorderThickness = new Thickness(0);
                    }
                }
                // 2. Auto-injection: if root is Grid and no WindowBorder in XAML, inject overlay border automatically
                else if (window.Content is Grid rootGrid)
                {
                    Border? autoBorder = null;
                    foreach (UIElement child in rootGrid.Children)
                    {
                        if (child is Border b && b.Name == "_LumoraAutoWindowBorder")
                        {
                            autoBorder = b;
                            break;
                        }
                    }

                    if (autoBorder == null && showBorder)
                    {
                        autoBorder = new Border
                        {
                            Name = "_LumoraAutoWindowBorder",
                            BorderThickness = new Thickness(1),
                            SnapsToDevicePixels = true,
                            IsHitTestVisible = false
                        };
                        var borderStyle = new Style(typeof(Border));
                        borderStyle.Setters.Add(new Setter(UIElement.OpacityProperty, 1.0));
                        var inactiveTrigger = new DataTrigger
                        {
                            Binding = new Binding("IsActive") { RelativeSource = new RelativeSource(RelativeSourceMode.FindAncestor, typeof(Window), 1) },
                            Value = false
                        };
                        inactiveTrigger.Setters.Add(new Setter(UIElement.OpacityProperty, 0.6));
                        borderStyle.Triggers.Add(inactiveTrigger);
                        autoBorder.Style = borderStyle;

                        if (window.TryFindResource(borderKey) != null)
                            autoBorder.SetResourceReference(Border.BorderBrushProperty, borderKey);

                        if (rootGrid.RowDefinitions.Count > 0)
                            Grid.SetRowSpan(autoBorder, rootGrid.RowDefinitions.Count);
                        if (rootGrid.ColumnDefinitions.Count > 0)
                            Grid.SetColumnSpan(autoBorder, rootGrid.ColumnDefinitions.Count);

                        Panel.SetZIndex(autoBorder, 99999);
                        rootGrid.Children.Add(autoBorder);
                    }
                    else if (autoBorder != null)
                    {
                        autoBorder.BorderThickness = showBorder ? new Thickness(1) : new Thickness(0);
                        if (showBorder && window.TryFindResource(borderKey) != null)
                            autoBorder.SetResourceReference(Border.BorderBrushProperty, borderKey);
                    }
                }
                // 3. Fallback: if WindowRoot is a Border
                else if (window.FindName("WindowRoot") is Border rootBorder)
                {
                    if (showBorder)
                    {
                        rootBorder.BorderThickness = new Thickness(1);
                        if (window.TryFindResource(borderKey) != null)
                            rootBorder.SetResourceReference(Border.BorderBrushProperty, borderKey);
                    }
                    else
                    {
                        rootBorder.BorderThickness = new Thickness(0);
                    }
                }
            }

            void UpdateSnapAndBorderState()
            {
                if (window.WindowState == WindowState.Maximized)
                {
                    if (isCurrentlySnapped)
                    {
                        isCurrentlySnapped = false;
                        ApplyWindowBorder(false);
                    }
                    return;
                }

                try
                {
                    IntPtr hwnd = new WindowInteropHelper(window).Handle;
                    if (hwnd == IntPtr.Zero) return;

                    bool isSnapped = IsWindowSnapped(hwnd);
                    if (isSnapped != isCurrentlySnapped)
                    {
                        isCurrentlySnapped = isSnapped;
                        ApplyWindowBorder(isSnapped);
                    }
                }
                catch { }
            }

            // The Secret: tricks OS into animating window natively while WindowChrome hides standard title bar
            window.WindowStyle = WindowStyle.SingleBorderWindow;

            // Enforce safe minimum window dimensions if not explicitly specified in XAML
            if (window.MinWidth <= 0) window.MinWidth = 600;
            if (window.MinHeight <= 0) window.MinHeight = 450;

            // Automatically attach Modern Focus Visual & Click-Anywhere Focus Clear
            if (enableModernFocus)
            {
                TryAttachModernFocusHook(window, enableModernStyle: true, suppressOnModalExit: suppressOnModalExit, clearOnClickAnywhere: clearOnClickAnywhere);
            }

            void UpdateMaximizeIcon()
            {
                if (btnMax == null) return;
                if (window.WindowState == WindowState.Maximized)
                {
                    btnMax.Tag = Application.Current?.TryFindResource("Geometry_Restore")
                        ?? Geometry.Parse("M 1.625 3.375 h 4.5 a 0.5 0.5 0 0 1 0.5 0.5 v 4.5 a 0.5 0.5 0 0 1 -0.5 0.5 h -4.5 a 0.5 0.5 0 0 1 -0.5 -0.5 v -4.5 a 0.5 0.5 0 0 1 0.5 -0.5 z M 3.375 1.625 a 0.5 0.5 0 0 1 0.5 -0.5 h 3.5 a 1.5 1.5 0 0 1 1.5 1.5 v 3.5 a 0.5 0.5 0 0 1 -0.5 0.5");
                    if (Environment.OSVersion.Version.Build < 22000)
                        btnMax.SetResourceReference(FrameworkElement.ToolTipProperty, "str_Restore");
                }
                else
                {
                    btnMax.Tag = Application.Current?.TryFindResource("Geometry_Maximize")
                        ?? Geometry.Parse("M 2.75 2.25 h 4.5 a 0.5 0.5 0 0 1 0.5 0.5 v 4.5 a 0.5 0.5 0 0 1 -0.5 0.5 h -4.5 a 0.5 0.5 0 0 1 -0.5 -0.5 v -4.5 a 0.5 0.5 0 0 1 0.5 -0.5 z");
                    if (Environment.OSVersion.Version.Build < 22000)
                        btnMax.SetResourceReference(FrameworkElement.ToolTipProperty, "str_Maximize");
                }
            }

            void SyncMaximizeLayoutPadding()
            {
                if (ResolveMaximizePaddingTarget() is FrameworkElement root)
                {
                    if (window.WindowState == WindowState.Maximized)
                    {
                        double bleed = SystemParameters.WindowResizeBorderThickness.Left + 4;
                        root.Margin = new Thickness(bleed);
                        ApplyWindowBorder(false);
                    }
                    else
                    {
                        root.Margin = new Thickness(0);
                        UpdateSnapAndBorderState();
                    }
                }
            }

            if (window.IsLoaded)
            {
                SyncMaximizeLayoutPadding();
                UpdateMaximizeIcon();
                UpdateInactiveEffect(window.IsActive);
            }

            window.Loaded += (s, e) =>
            {
                SyncMaximizeLayoutPadding();
                UpdateMaximizeIcon();
                UpdateInactiveEffect(window.IsActive);
            };

            // Fix Maximize Clipping Bleed & Update Maximize/Restore Icon & Snapped Border
            window.StateChanged += (s, e) =>
            {
                SyncMaximizeLayoutPadding();
                UpdateMaximizeIcon();
            };

            window.SizeChanged += (s, e) =>
            {
                if (window.WindowState != WindowState.Maximized)
                {
                    UpdateSnapAndBorderState();
                }
            };

            // Wire Native Window Commands & exclude the 3 caption control buttons from Keyboard Focus / Tab
            if (btnMin != null)
            {
                btnMin.Focusable = false;
                btnMin.IsTabStop = false;
                btnMin.FocusVisualStyle = null;
                if (btnMin.ToolTip == null)
                    btnMin.SetResourceReference(FrameworkElement.ToolTipProperty, "str_Minimize");
                btnMin.Click += (s, e) => { if (IsWindowMinimizeAllowed(window)) SystemCommands.MinimizeWindow(window); };
            }

            if (btnMax != null)
            {
                btnMax.Focusable = false;
                btnMax.IsTabStop = false;
                btnMax.FocusVisualStyle = null;
                btnMax.Click += (s, e) =>
                {
                    if (!IsWindowMaximizeAllowed(window)) return;
                    IntPtr hwnd = new WindowInteropHelper(window).Handle;
                    if (window.WindowState == WindowState.Maximized)
                        SendMessage(hwnd, WM_SYSCOMMAND, SC_RESTORE, 0);
                    else
                        SendMessage(hwnd, WM_SYSCOMMAND, SC_MAXIMIZE, 0);
                };

                // Win11 Snap Layouts Compatibility: suppress custom tooltip on Win 11 so it doesn't overlap Snap flyout
                if (Environment.OSVersion.Version.Build >= 22000)
                {
                    ToolTipService.SetIsEnabled(btnMax, false);
                    btnMax.ToolTip = null;
                }
                else
                {
                    if (btnMax.ToolTip == null)
                        btnMax.SetResourceReference(FrameworkElement.ToolTipProperty, "str_Maximize");
                }
            }

            if (btnClose != null)
            {
                btnClose.Focusable = false;
                btnClose.IsTabStop = false;
                btnClose.FocusVisualStyle = null;
                if (btnClose.ToolTip == null)
                    btnClose.SetResourceReference(FrameworkElement.ToolTipProperty, "str_Close");
                btnClose.Click += (s, e) => { if (IsWindowCloseAllowed(window)) window.Close(); };
            }

            if (TitleBarArea != null)
            {
                TitleBarArea.MouseLeftButtonDown += (s, e) =>
                {
                    if (e.ClickCount == 2)
                    {
                        if (!IsWindowMaximizeAllowed(window)) return;
                        if (window.WindowState == WindowState.Maximized)
                            SystemCommands.RestoreWindow(window);
                        else
                            SystemCommands.MaximizeWindow(window);
                    }
                    else if (e.LeftButton == MouseButtonState.Pressed)
                    {
                        window.DragMove();
                    }
                };
            }

            // Inactive Window Visual Dimming Effect
            void UpdateInactiveEffect(bool isActive)
            {
                var currentInactiveEffect = (TitleBarInactiveEffect)window.GetValue(InactiveEffectProperty);
                if (currentInactiveEffect == TitleBarInactiveEffect.None)
                {
                    if (TitleBarArea != null) TitleBarArea.Opacity = 1.0;
                    if (TitleBarArea is Panel pReset)
                    {
                        foreach (UIElement child in pReset.Children)
                            child.ClearValue(UIElement.OpacityProperty);
                    }
                    return;
                }

                if (currentInactiveEffect == TitleBarInactiveEffect.Full)
                {
                    if (TitleBarArea != null)
                    {
                        TitleBarArea.Opacity = isActive ? 1.0 : 0.70;
                    }
                }
                else // ElementsOnly
                {
                    if (TitleBarArea != null)
                    {
                        TitleBarArea.Opacity = 1.0;

                        if (TitleBarArea is Panel panel)
                        {
                            foreach (UIElement child in panel.Children)
                            {
                                if (child == btnMin || child == btnMax || child == btnClose)
                                    continue;
                                if (child is Panel p && (p.Children.Contains(btnMin) || p.Children.Contains(btnMax) || p.Children.Contains(btnClose)))
                                    continue;
                                // LumoraWindowControlTemplate / LumoraFrame children (TitleContainer, TitleBarLeading, TitleBarCenter & TitleBarTrailing) handle InactiveEffect natively via style triggers.
                                if (child is FrameworkElement fe && (fe.Name == "PART_TitleBarTrailing" || fe.Name == "PART_TitleBarCenter" || fe.Name == "PART_TitleBarLeading" || fe.Style == (fe.TryFindResource("TitleBarTitleContainerStyle") as Style)))
                                    continue;

                                if (!isActive)
                                {
                                    child.Opacity = 0.55;
                                }
                                else
                                {
                                    child.ClearValue(UIElement.OpacityProperty);
                                }
                            }
                        }
                    }
                }
            }

            EventHandler actHandler = (s, e) => UpdateInactiveEffect(true);
            EventHandler deactHandler = (s, e) => UpdateInactiveEffect(false);
            window.Activated += actHandler;
            window.Deactivated += deactHandler;
            window.Closed += (s, e) =>
            {
                window.Activated -= actHandler;
                window.Deactivated -= deactHandler;
            };

            // Outside click handler for SysMenu (shared instance to prevent duplicate hook stacking)
            MouseButtonEventHandler outsideClickHandler = (sender, e) =>
            {
                if (sender is ContextMenu cm)
                {
                    if (PresentationSource.FromVisual(cm) is HwndSource src)
                    {
                        ShowWindow(src.Handle, 0 /* SW_HIDE */);
                    }
                    cm.IsOpen = false;
                }

                if (e.ChangedButton == MouseButton.Left)
                {
                    if (GetCursorPos(out POINT p))
                    {
                        IntPtr wHwnd = new WindowInteropHelper(window).Handle;
                        IntPtr lp = (IntPtr)((((short)p.Y) << 16) | (((short)p.X) & 0xffff));
                        IntPtr ht = SendMessage(wHwnd, WM_NCHITTEST, 0, lp.ToInt32());
                        if (ht.ToInt32() != 1 && ht.ToInt32() != 0)
                        {
                            PostMessage(wHwnd, WM_NCLBUTTONDOWN, ht, lp);
                        }
                    }
                }
            };

            RoutedEventHandler menuClosedHandler = null!;
            menuClosedHandler = (sender, e) =>
            {
                if (sender is ContextMenu cm)
                {
                    Mouse.RemovePreviewMouseDownOutsideCapturedElementHandler(cm, outsideClickHandler);
                }
            };

            RoutedEventHandler menuOpenedHandler = null!;
            menuOpenedHandler = (sender, e) =>
            {
                if (sender is ContextMenu cm && PresentationSource.FromVisual(cm) is HwndSource src)
                {
                    try
                    {
                        if (Environment.OSVersion.Version.Build >= 22000)
                        {
                            var preference = DWM_WINDOW_CORNER_PREFERENCE.DWMWCP_ROUND;
                            DwmSetWindowAttribute(src.Handle, DWMWINDOWATTRIBUTE.DWMWA_WINDOW_CORNER_PREFERENCE, ref preference, sizeof(uint));
                        }
                    }
                    catch { }
                }
            };

            // Hook HwndSource for DWM and Win32 Messages (supports attaching both before and during SourceInitialized)
            bool hwndHooked = false;
            void HookHwndSource()
            {
                if (hwndHooked) return;
                var hwnd = new WindowInteropHelper(window).Handle;
                if (hwnd == IntPtr.Zero) return;
                var source = HwndSource.FromHwnd(hwnd);
                if (source == null) return;
                hwndHooked = true;

                void SyncNativeBorderColor()
                {
                    try
                    {
                        // Pin DWMWA_BORDER_COLOR (34) on Win11 so Snap Layout borders match the soft Normal Mode border shade
                        // (Keep GlassFrameThickness=1 intact so DWM never drops the border when Snapped)
                        if (Environment.OSVersion.Version.Build >= 22000)
                        {
                            Color borderCol = Color.FromRgb(0xD4, 0xD7, 0xDD);
                            if (window.TryFindResource("WindowBorderBrush") is SolidColorBrush winBrush)
                                borderCol = winBrush.Color;
                            else if (Application.Current?.TryFindResource("WindowBorderBrush") is SolidColorBrush appWinBrush)
                                borderCol = appWinBrush.Color;
                            else if (window.TryFindResource("BorderColor") is SolidColorBrush bBrush)
                                borderCol = bBrush.Color;
                            else if (Application.Current?.TryFindResource("BorderColor") is SolidColorBrush appBrush)
                                borderCol = appBrush.Color;

                            uint colorRef = (uint)(borderCol.R | (borderCol.G << 8) | (borderCol.B << 16));
                            DwmSetWindowAttribute(hwnd, DWMWINDOWATTRIBUTE.DWMWA_BORDER_COLOR, ref colorRef, sizeof(uint));

                            // Force DWM to immediately redraw the non-client frame with the new border color
                            SetWindowPos(hwnd, IntPtr.Zero, 0, 0, 0, 0, SWP_NOMOVE | SWP_NOSIZE | SWP_NOZORDER | SWP_NOACTIVATE | SWP_FRAMECHANGED);
                        }
                    }
                    catch { }
                }

                // Win11 Rounded Corners & Unified Border Color
                try
                {
                    var preference = DWM_WINDOW_CORNER_PREFERENCE.DWMWCP_ROUND;
                    DwmSetWindowAttribute(hwnd, DWMWINDOWATTRIBUTE.DWMWA_WINDOW_CORNER_PREFERENCE, ref preference, sizeof(uint));
                }
                catch { }

                SyncNativeBorderColor();
                UpdateSnapAndBorderState();
                Action<ThemeMode> themeHandler = _ =>
                {
                    SyncNativeBorderColor();
                    string borderKey = ResolveWindowBorderResourceKey();
                    if (FindWindowOverlayBorder() is Border overlayBorder)
                    {
                        overlayBorder.SetResourceReference(Border.BorderBrushProperty, borderKey);
                    }
                    else if (window.Content is Grid rootGrid)
                    {
                        foreach (UIElement child in rootGrid.Children)
                        {
                            if (child is Border b && b.Name == "_LumoraAutoWindowBorder")
                            {
                                b.SetResourceReference(Border.BorderBrushProperty, borderKey);
                                break;
                            }
                        }
                    }
                    else if (window.FindName("WindowRoot") is Border rootBorder)
                    {
                        rootBorder.SetResourceReference(Border.BorderBrushProperty, borderKey);
                    }
                };
                ThemeChanged += themeHandler;
                window.Closed += ( _, _ ) => ThemeChanged -= themeHandler;

                bool isMaxHovered = false;
                bool isMaxPressed = false;
                System.Windows.Threading.DispatcherTimer? toolTipTimer = null;
                System.Windows.Controls.ToolTip? manualToolTip = null;

                void ClearMaximizeHover()
                {
                    if (isMaxHovered && btnMax != null)
                    {
                        isMaxHovered = false;
                        isMaxPressed = false;
                        btnMax.ClearValue(Control.BackgroundProperty);
                        btnMax.ClearValue(Control.ForegroundProperty);
                        if (btnMax.Template?.FindName("btnGlyph", btnMax) is Path glyph)
                        {
                            glyph.ClearValue(Path.OpacityProperty);
                        }

                        if (toolTipTimer != null) toolTipTimer.Stop();
                        if (manualToolTip != null) manualToolTip.IsOpen = false;
                    }
                }

                source.AddHook((IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled) =>
                {
                    if (msg == WM_EXITSIZEMOVE || msg == 0x0047 /* WM_WINDOWPOSCHANGED */)
                    {
                        UpdateSnapAndBorderState();
                    }

                    // Double Click on Caption (respect disabled/collapsed Maximize state & ResizeMode)
                    if (msg == WM_NCLBUTTONDBLCLK && wParam.ToInt32() == 2)
                    {
                        if (!IsWindowMaximizeAllowed(window))
                        {
                            handled = true;
                            return IntPtr.Zero;
                        }
                        if (window.WindowState == WindowState.Maximized)
                            SystemCommands.RestoreWindow(window);
                        else
                            SystemCommands.MaximizeWindow(window);
                        handled = true;
                        return IntPtr.Zero;
                    }

                    // Suppress WM_NCRBUTTONDOWN (0x00A4) so DefWindowProc doesn't show standard menu when Modern or None is selected
                    if (msg == WM_NCRBUTTONDOWN)
                    {
                        int hitTest = wParam.ToInt32();
                        if (hitTest == 2 || hitTest == 3 || hitTest == 8 || hitTest == 9 || hitTest == 20 || (hitTest >= 10 && hitTest <= 17))
                        {
                            if (menuMode != TitleBarMenuMode.Classic)
                            {
                                handled = true;
                                return IntPtr.Zero;
                            }
                        }
                    }

                    // Handle WM_NCRBUTTONUP (0x00A5) according to TitleBarMenuMode
                    if (msg == WM_NCRBUTTONUP)
                    {
                        int hitTest = wParam.ToInt32();
                        if (hitTest >= 10 && hitTest <= 17) // Sizing borders HTLEFT to HTBOTTOMRIGHT
                        {
                            handled = true;
                            return IntPtr.Zero;
                        }

                        if (hitTest == 2 || hitTest == 3 || hitTest == 8 || hitTest == 9 || hitTest == 20)
                        {
                            // Suppress context menu entirely for Maximize button to avoid conflict with Snap Layouts
                            if (hitTest == 9) // HTMAXBUTTON
                            {
                                handled = true;
                                return IntPtr.Zero;
                            }

                            if (menuMode == TitleBarMenuMode.Modern && activeSysMenu != null)
                            {
                                int x = (short)(lParam.ToInt32() & 0xFFFF);
                                int y = (short)((lParam.ToInt32() >> 16) & 0xFFFF);

                                // Set FlowDirection BEFORE opening, so WPF calculates popup layout correctly!
                                activeSysMenu.FlowDirection = window.FlowDirection;

                                activeSysMenu.PlacementTarget = window;
                                activeSysMenu.Placement = PlacementMode.Custom;
                                activeSysMenu.CustomPopupPlacementCallback = (popupSize, targetSize, offset) =>
                                {
                                    // CustomPopupPlacement coordinates & sizes are in physical device pixels
                                    // relative to PlacementTarget's physical top-left corner.
                                    Point winTopLeftPx = window.PointToScreen(new Point(0, 0));

                                    var hMon = MonitorFromPoint(new POINT { X = x, Y = y }, 2 /* MONITOR_DEFAULTTONEAREST */);
                                    var mi = new MONITORINFO();
                                    double workLeft = SystemParameters.VirtualScreenLeft;
                                    double workTop = SystemParameters.VirtualScreenTop;
                                    double workRight = workLeft + SystemParameters.VirtualScreenWidth;
                                    if (hMon != IntPtr.Zero && GetMonitorInfo(hMon, mi))
                                    {
                                        workLeft = mi.rcWork.Left;
                                        workTop = mi.rcWork.Top;
                                        workRight = mi.rcWork.Right;
                                    }

                                    // Arabic (RTL): top-right edge at cursor (extends left); English (LTR): top-left at cursor (extends right).
                                    // Clamp horizontally to the monitor work area so the menu stops at screen edges without flipping.
                                    bool isRtl = window.FlowDirection == FlowDirection.RightToLeft;
                                    double menuLeftPx = isRtl ? x - popupSize.Width : x;
                                    double maxLeftPx = Math.Max(workLeft, workRight - popupSize.Width);
                                    menuLeftPx = Math.Max(workLeft, Math.Min(menuLeftPx, maxLeftPx));

                                    double relX = menuLeftPx - winTopLeftPx.X;
                                    double relYDown = y - winTopLeftPx.Y;
                                    double relYUp = Math.Max(workTop, y - popupSize.Height) - winTopLeftPx.Y;
                                    return new CustomPopupPlacement[]
                                    {
                                        new CustomPopupPlacement(new Point(relX, relYDown), PopupPrimaryAxis.Vertical),
                                        new CustomPopupPlacement(new Point(relX, relYUp), PopupPrimaryAxis.Vertical)
                                    };
                                };

                                Mouse.RemovePreviewMouseDownOutsideCapturedElementHandler(activeSysMenu, outsideClickHandler);
                                Mouse.AddPreviewMouseDownOutsideCapturedElementHandler(activeSysMenu, outsideClickHandler);
                                activeSysMenu.Closed -= menuClosedHandler;
                                activeSysMenu.Closed += menuClosedHandler;
                                activeSysMenu.Opened -= menuOpenedHandler;
                                activeSysMenu.Opened += menuOpenedHandler;

                                activeSysMenu.IsOpen = true;
                                handled = true;
                                return IntPtr.Zero;
                            }
                            else if (menuMode == TitleBarMenuMode.Classic)
                            {
                                int x = (short)(lParam.ToInt32() & 0xFFFF);
                                int y = (short)((lParam.ToInt32() >> 16) & 0xFFFF);
                                SystemCommands.ShowSystemMenu(window, new Point(x, y));
                                handled = true;
                                return IntPtr.Zero;
                            }
                            else // TitleBarMenuMode.None
                            {
                                handled = true;
                                return IntPtr.Zero;
                            }
                        }
                    }

                    // Top Edge Resize Cursor Priority
                    if (msg == WM_NCHITTEST)
                    {
                        try
                        {
                            int x = unchecked((short)(long)lParam);
                            int y = unchecked((short)((long)lParam >> 16));
                            Point ptScreen = new Point(x, y);
                            Point ptClient = window.PointFromScreen(ptScreen);

                            if (window.WindowState == WindowState.Normal)
                            {
                                int border = 6;
                                bool isTop = ptClient.Y <= border;
                                bool isBottom = ptClient.Y >= window.ActualHeight - border;
                                bool isLeft = ptClient.X <= border;
                                bool isRight = ptClient.X >= window.ActualWidth - border;

                                if (isTop || isBottom || isLeft || isRight)
                                {
                                    handled = true;
                                    if (isTop && isLeft) return new IntPtr(13); // HTTOPLEFT
                                    if (isTop && isRight) return new IntPtr(14); // HTTOPRIGHT
                                    if (isBottom && isLeft) return new IntPtr(16); // HTBOTTOMLEFT
                                    if (isBottom && isRight) return new IntPtr(17); // HTBOTTOMRIGHT
                                    if (isTop) return new IntPtr(12); // HTTOP
                                    if (isBottom) return new IntPtr(15); // HTBOTTOM
                                    if (isLeft) return new IntPtr(10); // HTLEFT
                                    if (isRight) return new IntPtr(11); // HTRIGHT
                                }
                            }

                            // Return HTMAXBUTTON for Win11 Snap Layout flyout support (only when Maximize is enabled & visible)
                            if (btnMax != null && btnMax.IsVisible && btnMax.IsEnabled && IsWindowMaximizeAllowed(window))
                            {
                                var transform = btnMax.TransformToAncestor(window);
                                var bounds = transform.TransformBounds(new Rect(0, 0, btnMax.ActualWidth, btnMax.ActualHeight));
                                if (bounds.Contains(ptClient))
                                {
                                    if (isMaxPressed)
                                    {
                                        // INFO: HTCAPTION (2) hides the menu on click, HTMAXBUTTON keeps it visible.
                                        handled = true;
                                        return new IntPtr(2);
                                    }
                                    handled = true;
                                    return new IntPtr(HTMAXBUTTON);
                                }
                                else
                                {
                                    ClearMaximizeHover();
                                }
                            }
                            else
                            {
                                ClearMaximizeHover();
                            }
                        }
                        catch { }
                    }

                    // Custom Snap Layouts Hover/Click Trick
                    if (btnMax != null)
                    {
                        if (msg == WM_NCMOUSEMOVE && wParam.ToInt32() == HTMAXBUTTON)
                        {
                            if (!isMaxHovered)
                            {
                                isMaxHovered = true;
                                btnMax.SetResourceReference(Control.BackgroundProperty, "ButtonHoverBrush");
                                btnMax.SetResourceReference(Control.ForegroundProperty, "TextPrimary");

                                TRACKMOUSEEVENT tme = new TRACKMOUSEEVENT
                                {
                                    cbSize = (uint)Marshal.SizeOf<TRACKMOUSEEVENT>(),
                                    dwFlags = TME_LEAVE | TME_NONCLIENT,
                                    hwndTrack = hWnd,
                                    dwHoverTime = 0
                                };
                                TrackMouseEvent(ref tme);

                                // Fallback ToolTip for Windows 10
                                if (Environment.OSVersion.Version.Build < 22000)
                                {
                                    if (toolTipTimer == null)
                                    {
                                        toolTipTimer = new System.Windows.Threading.DispatcherTimer();
                                        toolTipTimer.Interval = TimeSpan.FromMilliseconds(400);
                                        toolTipTimer.Tick += (s, ev) =>
                                        {
                                            toolTipTimer.Stop();
                                            if (isMaxHovered && btnMax != null)
                                            {
                                                if (manualToolTip == null)
                                                {
                                                    manualToolTip = new System.Windows.Controls.ToolTip();
                                                    manualToolTip.PlacementTarget = btnMax;
                                                    manualToolTip.Placement = PlacementMode.Bottom;
                                                }
                                                manualToolTip.Content = btnMax.ToolTip ?? (window.WindowState == WindowState.Maximized
                                                    ? (Application.Current?.TryFindResource("str_Restore") ?? "استعادة")
                                                    : (Application.Current?.TryFindResource("str_Maximize") ?? "تكبير"));
                                                manualToolTip.IsOpen = true;
                                            }
                                        };
                                    }
                                    toolTipTimer.Start();
                                }
                            }
                            // Do NOT set handled=true so Windows can trigger the Snap Layouts menu!
                        }
                        else if (msg == WM_NCMOUSEMOVE || msg == WM_MOUSEMOVE || msg == WM_NCMOUSELEAVE || msg == WM_MOUSELEAVE)
                        {
                            if (isMaxPressed)
                            {
                                int x = unchecked((short)(long)lParam);
                                int y = unchecked((short)((long)lParam >> 16));
                                Point ptScreen = new Point(x, y);
                                Point ptClient = window.PointFromScreen(ptScreen);
                                var transform = btnMax.TransformToAncestor(window);
                                var bounds = transform.TransformBounds(new Rect(0, 0, btnMax.ActualWidth, btnMax.ActualHeight));

                                if (bounds.Contains(ptClient))
                                    btnMax.SetResourceReference(Control.BackgroundProperty, "ButtonPressedBrush");
                                else
                                    btnMax.ClearValue(Control.BackgroundProperty);
                            }
                            else if (msg != WM_NCMOUSEMOVE || wParam.ToInt32() != HTMAXBUTTON)
                            {
                                ClearMaximizeHover();
                            }
                        }
                        else if (msg == WM_NCLBUTTONDOWN && wParam.ToInt32() == HTMAXBUTTON)
                        {
                            isMaxPressed = true;
                            btnMax.SetResourceReference(Control.BackgroundProperty, "ButtonPressedBrush");
                            handled = true;
                            return IntPtr.Zero;
                        }
                        else if (msg == WM_NCLBUTTONUP)
                        {
                            if (isMaxPressed)
                            {
                                isMaxPressed = false;
                                int x = unchecked((short)(long)lParam);
                                int y = unchecked((short)((long)lParam >> 16));
                                Point ptScreen = new Point(x, y);
                                Point ptClient = window.PointFromScreen(ptScreen);
                                var transform = btnMax.TransformToAncestor(window);
                                var bounds = transform.TransformBounds(new Rect(0, 0, btnMax.ActualWidth, btnMax.ActualHeight));

                                if (bounds.Contains(ptClient))
                                {
                                    btnMax.SetResourceReference(Control.BackgroundProperty, "ButtonHoverBrush");
                                    if (window.WindowState == WindowState.Maximized)
                                        SendMessage(hWnd, WM_SYSCOMMAND, SC_RESTORE, 0);
                                    else
                                        SendMessage(hWnd, WM_SYSCOMMAND, SC_MAXIMIZE, 0);
                                }
                                else
                                {
                                    ClearMaximizeHover();
                                }
                                handled = true;
                                return IntPtr.Zero;
                            }
                        }
                    }

                    return IntPtr.Zero;
                });
            }

            if (new WindowInteropHelper(window).Handle != IntPtr.Zero)
                HookHwndSource();
            else
                window.SourceInitialized += (_, _) => HookHwndSource();
        }

        private static readonly DependencyProperty IsAppMenuButtonWiredProperty =
            DependencyProperty.RegisterAttached("IsAppMenuButtonWired", typeof(bool), typeof(LumoraCore), new PropertyMetadata(false));

        internal static void AttachTitleBarAppMenuButton(Window window, Button? button, ContextMenu? fallbackMenu)
        {
            if (window == null || button == null || (bool)button.GetValue(IsAppMenuButtonWiredProperty))
                return;

            button.SetValue(IsAppMenuButtonWiredProperty, true);
            button.Focusable = false;
            button.IsTabStop = false;
            button.FocusVisualStyle = null;

            ContextMenu? lazyDefaultMenu = null;

            button.Click += (_, _) =>
            {
                ContextMenu? menu = (window.Content as LumoraFrame)?.AppMenu
                    ?? GetAppMenu(window)
                    ?? fallbackMenu;

                if (menu == null)
                {
                    menu = (window.Resources["SysMenu"] as ContextMenu)
                        ?? (lazyDefaultMenu ??= CreateAppMenu(window));
                }

                var flow = (Application.Current?.TryFindResource("AppFlowDirection") is FlowDirection fd)
                    ? fd
                    : window.FlowDirection;
                menu.FlowDirection = flow;
                menu.PlacementTarget = button;
                menu.Placement = PlacementMode.Bottom;
                menu.HorizontalOffset = 0;
                menu.VerticalOffset = 4;

                void OnOpened(object? s, RoutedEventArgs e)
                {
                    menu.Opened -= OnOpened;
                    if (PresentationSource.FromVisual(menu) is HwndSource src)
                    {
                        try
                        {
                            if (Environment.OSVersion.Version.Build >= 22000)
                            {
                                var pref = DWM_WINDOW_CORNER_PREFERENCE.DWMWCP_ROUND;
                                DwmSetWindowAttribute(src.Handle, DWMWINDOWATTRIBUTE.DWMWA_WINDOW_CORNER_PREFERENCE, ref pref, sizeof(uint));
                            }
                        }
                        catch { }
                    }
                }

                menu.Opened -= OnOpened;
                menu.Opened += OnOpened;
                menu.IsOpen = true;
            };
        }

        /// <summary>
        /// Built-in default AppMenu adapter (opened when AppMenuMode is enabled and no custom AppMenu is provided).
        /// Provides self-contained Theme, Language, and Window controls using only LumoraWpf core APIs.
        /// </summary>
        public static ContextMenu CreateAppMenu(Window window)
        {
            var menu = new ContextMenu
            {
                MinWidth = 175,
                FontSize = 11.5
            };

            if (Application.Current?.TryFindResource("TitleMenuStyle") is Style menuStyle)
                menu.Style = menuStyle;

            var itemStyle = Application.Current?.TryFindResource("TitleItemStyle") as Style;
            var sepStyle = Application.Current?.TryFindResource("TitleSeparatorStyle") as Style;

            static System.Windows.Shapes.Path MakeMenuIcon(string pathData, bool isStroke, bool keepLtr = true, string brushKey = "AccentBrush")
            {
                var p = new System.Windows.Shapes.Path
                {
                    Data = Geometry.Parse(pathData),
                    Stretch = Stretch.Uniform,
                    Width = 12,
                    Height = 12,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    VerticalAlignment = VerticalAlignment.Center,
                    SnapsToDevicePixels = true
                };
                if (keepLtr) p.FlowDirection = FlowDirection.LeftToRight;
                if (isStroke)
                {
                    p.Fill = Brushes.Transparent;
                    p.StrokeThickness = 1.2;
                    p.SetResourceReference(System.Windows.Shapes.Shape.StrokeProperty, brushKey);
                }
                else
                {
                    p.SetResourceReference(System.Windows.Shapes.Shape.FillProperty, brushKey);
                }
                return p;
            }

            MenuItem CreateAction(string en, string ar, string? pathData, bool isStroke, Action? onClick, string brushKey = "AccentBrush", bool keepLtr = false)
            {
                var mi = new MenuItem { MinHeight = 24 };
                if (itemStyle != null) mi.Style = itemStyle;
                if (!string.IsNullOrEmpty(pathData)) mi.Icon = MakeMenuIcon(pathData, isStroke, keepLtr, brushKey);
                if (onClick != null) mi.Click += (_, _) => onClick();
                mi.Tag = (en, ar);
                return mi;
            }

            var themeRoot = CreateAction("Theme", "الثيم", "M12,2A10,10 0 0,0 2,12A10,10 0 0,0 12,22A10,10 0 0,0 22,12A10,10 0 0,0 12,2M12,4A8,8 0 0,1 20,12A8,8 0 0,1 12,20V4Z", false, null);
            var thSys = CreateAction("System", "النظام", null, false, () => ApplyTheme(ThemeMode.System));
            var thLight = CreateAction("Light", "فاتح", null, false, () => ApplyTheme(ThemeMode.Light));
            var thDark = CreateAction("Dark", "داكن", null, false, () => ApplyTheme(ThemeMode.Dark));
            themeRoot.Items.Add(thSys);
            themeRoot.Items.Add(thLight);
            themeRoot.Items.Add(thDark);

            var langRoot = CreateAction("Language", "اللغة", "M12,2A10,10 0 0,0 2,12A10,10 0 0,0 12,22A10,10 0 0,0 22,12A10,10 0 0,0 12,2M11,19.93C7.05,19.44 4,16.08 4,12C4,11.38 4.08,10.79 4.21,10.21L9,15V16A2,2 0 0,0 11,18V19.93M17.9,17.39C17.64,16.58 16.9,16 16,16H15V13A1,1 0 0,0 14,12H8V10H10A1,1 0 0,0 11,9V7H13A2,2 0 0,0 15,5V4.59C17.93,5.78 20,8.65 20,12C20,14.08 19.2,15.97 17.9,17.39Z", false, null);
            var lgSys = CreateAction("System", "النظام", null, false, () => ApplyLanguage("system"));
            var lgAr = CreateAction("العربية", "العربية", null, false, () => ApplyLanguage("ar"));
            var lgEn = CreateAction("English", "English", null, false, () => ApplyLanguage("en"));
            langRoot.Items.Add(lgSys);
            langRoot.Items.Add(lgAr);
            langRoot.Items.Add(lgEn);

            var sep = new Separator();
            if (sepStyle != null) sep.Style = sepStyle;

            var miMin = CreateAction("Minimize", "تصغير", "M 1,5 L 9,5", true, () =>
            {
                if (IsWindowMinimizeAllowed(window)) SystemCommands.MinimizeWindow(window);
            }, "TextPrimary", true);
            var miMaxRestore = CreateAction("Maximize", "تكبير", "M 2.75 2.25 h 4.5 a 0.5 0.5 0 0 1 0.5 0.5 v 4.5 a 0.5 0.5 0 0 1 -0.5 0.5 h -4.5 a 0.5 0.5 0 0 1 -0.5 -0.5 v -4.5 a 0.5 0.5 0 0 1 0.5 -0.5 z", true, () =>
            {
                if (!IsWindowMaximizeAllowed(window)) return;
                if (window.WindowState == WindowState.Maximized) SystemCommands.RestoreWindow(window);
                else SystemCommands.MaximizeWindow(window);
            }, "TextPrimary", true);
            var miClose = CreateAction("Close", "إغلاق", "M 1,1 L 9,9 M 1,9 L 9,1", true, () =>
            {
                if (IsWindowCloseAllowed(window)) window.Close();
            }, "RedColor", true);

            menu.Items.Add(themeRoot);
            menu.Items.Add(langRoot);
            menu.Items.Add(sep);
            menu.Items.Add(miMin);
            menu.Items.Add(miMaxRestore);
            menu.Items.Add(miClose);

            menu.Opened += (_, _) =>
            {
                bool isAr = CurrentLanguage.Equals("ar", StringComparison.OrdinalIgnoreCase);
                void SyncHeader(MenuItem item)
                {
                    if (item.Tag is ValueTuple<string, string> t)
                        item.Header = isAr ? t.Item2 : t.Item1;
                }

                foreach (var obj in menu.Items)
                    if (obj is MenuItem m) SyncHeader(m);
                foreach (var obj in themeRoot.Items)
                    if (obj is MenuItem m) SyncHeader(m);
                foreach (var obj in langRoot.Items)
                    if (obj is MenuItem m) SyncHeader(m);

                thSys.IsChecked = CurrentTheme == ThemeMode.System;
                thLight.IsChecked = CurrentTheme == ThemeMode.Light;
                thDark.IsChecked = CurrentTheme == ThemeMode.Dark;

                lgSys.IsChecked = CurrentLanguageMode.Equals("system", StringComparison.OrdinalIgnoreCase);
                lgAr.IsChecked = CurrentLanguageMode.Equals("ar", StringComparison.OrdinalIgnoreCase);
                lgEn.IsChecked = CurrentLanguageMode.Equals("en", StringComparison.OrdinalIgnoreCase);

                bool isMax = window.WindowState == WindowState.Maximized;
                miMaxRestore.Header = isMax
                    ? GetString("str_Restore", isAr ? "استعادة" : "Restore")
                    : GetString("str_Maximize", isAr ? "تكبير" : "Maximize");
                if (miMaxRestore.Icon is System.Windows.Shapes.Path p)
                {
                    p.Data = Geometry.Parse(isMax
                        ? "M 1.625 3.375 h 4.5 a 0.5 0.5 0 0 1 0.5 0.5 v 4.5 a 0.5 0.5 0 0 1 -0.5 0.5 h -4.5 a 0.5 0.5 0 0 1 -0.5 -0.5 v -4.5 a 0.5 0.5 0 0 1 0.5 -0.5 z M 3.375 1.625 a 0.5 0.5 0 0 1 0.5 -0.5 h 3.5 a 1.5 1.5 0 0 1 1.5 1.5 v 3.5 a 0.5 0.5 0 0 1 -0.5 0.5"
                        : "M 2.75 2.25 h 4.5 a 0.5 0.5 0 0 1 0.5 0.5 v 4.5 a 0.5 0.5 0 0 1 -0.5 0.5 h -4.5 a 0.5 0.5 0 0 1 -0.5 -0.5 v -4.5 a 0.5 0.5 0 0 1 0.5 -0.5 z");
                }
                miMin.Header = GetString("str_Minimize", isAr ? "تصغير" : "Minimize");
                miClose.Header = GetString("str_Close", isAr ? "إغلاق" : "Close");

                miMin.IsEnabled = IsWindowMinimizeAllowed(window);
                miMaxRestore.IsEnabled = IsWindowMaximizeAllowed(window);
                miClose.IsEnabled = IsWindowCloseAllowed(window);
            };

            return menu;
        }

        /// <summary>
        /// Built-in default Quick Menu adapter used automatically by <c>TitleMoreButtonStyle</c>
        /// when placed in a TitleBar slot without a custom <c>ContextMenu</c>.
        /// Provides Always on Top, Rounded Caption Buttons toggle, and Center Window using only LumoraWpf core APIs.
        /// </summary>
        public static ContextMenu CreateMoreMenu(Window? window = null)
        {
            var menu = new ContextMenu
            {
                MinWidth = 170,
                FontSize = 11.5
            };

            if (Application.Current?.TryFindResource("TitleMenuStyle") is Style menuStyle)
                menu.Style = menuStyle;

            var itemStyle = Application.Current?.TryFindResource("TitleItemStyle") as Style;
            var sepStyle = Application.Current?.TryFindResource("TitleSeparatorStyle") as Style;

            static System.Windows.Shapes.Path MakeFillIcon(string data, string brushKey = "AccentBrush")
            {
                var p = new System.Windows.Shapes.Path
                {
                    Data = Geometry.Parse(data),
                    Stretch = Stretch.Uniform,
                    Width = 12,
                    Height = 12,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    VerticalAlignment = VerticalAlignment.Center,
                    SnapsToDevicePixels = true
                };
                p.SetResourceReference(System.Windows.Shapes.Shape.FillProperty, brushKey);
                return p;
            }

            Window? ResolveWin() => window ?? Application.Current?.MainWindow;

            // 1. Always on Top (Topmost toggle)
            var miTopmost = new MenuItem
            {
                MinHeight = 24,
                Icon = MakeFillIcon("M16,12V4H17V2H7V4H8V12L6,14V16H11.2V22H12.8V16H18V14L16,12Z")
            };
            if (itemStyle != null) miTopmost.Style = itemStyle;
            miTopmost.Click += (_, _) =>
            {
                if (ResolveWin() is Window w)
                    w.Topmost = !w.Topmost;
            };

            // 2. Rounded Caption Buttons toggle (Classic <-> Rounded)
            var miRounded = new MenuItem
            {
                MinHeight = 24,
                Icon = MakeFillIcon("M5,4 H19 A2,2 0 0,1 21,6 V18 A2,2 0 0,1 19,20 H5 A2,2 0 0,1 3,18 V6 A2,2 0 0,1 5,4 Z M6.5,8 V16 A1,1 0 0,0 7.5,17 H16.5 A1,1 0 0,0 17.5,16 V8 Z")
            };
            if (itemStyle != null) miRounded.Style = itemStyle;
            miRounded.Click += (_, _) =>
            {
                if (ResolveWin() is Window w)
                {
                    var next = GetCaptionButtonMode(w) == CaptionStyleMode.Rounded
                        ? CaptionStyleMode.Classic
                        : CaptionStyleMode.Rounded;
                    SetCaptionButtonMode(w, next);
                }
            };

            var sep = new Separator();
            if (sepStyle != null) sep.Style = sepStyle;

            // 3. Center Window on active monitor work area
            var miCenter = new MenuItem
            {
                MinHeight = 24,
                Icon = MakeFillIcon("M12,8A4,4 0 0,0 8,12A4,4 0 0,0 12,16A4,4 0 0,0 16,12A4,4 0 0,0 12,8M3.05,13H1V11H3.05C3.5,6.83 6.83,3.5 11,3.05V1H13V3.05C17.17,3.5 20.5,6.83 20.95,11H23V13H20.95C20.5,17.17 17.17,20.5 13,20.95V23H11V20.95C6.83,20.5 3.5,17.17 3.05,13M12,5A7,7 0 0,0 5,12A7,7 0 0,0 12,19A7,7 0 0,0 19,12A7,7 0 0,0 12,5Z")
            };
            if (itemStyle != null) miCenter.Style = itemStyle;
            miCenter.Click += (_, _) =>
            {
                if (ResolveWin() is Window w && w.WindowState == WindowState.Normal)
                {
                    Rect workDip = SystemParameters.WorkArea;
                    var src = PresentationSource.FromVisual(w);
                    if (src?.CompositionTarget != null)
                    {
                        var ptPx = w.PointToScreen(new Point(w.ActualWidth / 2.0, w.ActualHeight / 2.0));
                        var hMon = MonitorFromPoint(new POINT { X = (int)ptPx.X, Y = (int)ptPx.Y }, 2);
                        var mi = new MONITORINFO();
                        if (hMon != IntPtr.Zero && GetMonitorInfo(hMon, mi))
                        {
                            var fromDevice = src.CompositionTarget.TransformFromDevice;
                            var tl = fromDevice.Transform(new Point(mi.rcWork.Left, mi.rcWork.Top));
                            var br = fromDevice.Transform(new Point(mi.rcWork.Right, mi.rcWork.Bottom));
                            workDip = new Rect(tl, br);
                        }
                    }

                    w.Left = workDip.Left + Math.Max(0, (workDip.Width - w.ActualWidth) / 2.0);
                    w.Top = workDip.Top + Math.Max(0, (workDip.Height - w.ActualHeight) / 2.0);
                }
            };

            menu.Items.Add(miTopmost);
            menu.Items.Add(miRounded);
            menu.Items.Add(sep);
            menu.Items.Add(miCenter);

            menu.Opened += (_, _) =>
            {
                bool isAr = CurrentLanguage.Equals("ar", StringComparison.OrdinalIgnoreCase);
                miTopmost.Header = isAr ? "تثبيت فوق النوافذ" : "Always on Top";
                miRounded.Header = isAr ? "أزرار تحكم منحنية" : "Rounded Caption Buttons";
                miCenter.Header = isAr ? "توسيط النافذة" : "Center Window";

                if (ResolveWin() is Window w)
                {
                    miTopmost.IsChecked = w.Topmost;
                    miRounded.IsChecked = GetCaptionButtonMode(w) == CaptionStyleMode.Rounded;
                    miCenter.IsEnabled = w.WindowState == WindowState.Normal;
                }

                if (PresentationSource.FromVisual(menu) is HwndSource src)
                {
                    try
                    {
                        if (Environment.OSVersion.Version.Build >= 22000)
                        {
                            var pref = DWM_WINDOW_CORNER_PREFERENCE.DWMWCP_ROUND;
                            DwmSetWindowAttribute(src.Handle, DWMWINDOWATTRIBUTE.DWMWA_WINDOW_CORNER_PREFERENCE, ref pref, sizeof(uint));
                        }
                    }
                    catch { }
                }
            };

            return menu;
        }

        #endregion
    }
}
