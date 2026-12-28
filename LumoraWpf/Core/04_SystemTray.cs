using System;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Windows.Threading;
using Point = System.Windows.Point;

namespace Lumora.Wpf
{
    // =========================================================================
    // SECTION 04: System Tray Icon & Windows Startup Helper [OPTIONAL MODULE]
    // Circle: LumoraStyles.xaml [SECTION 04] <-> Core/04_SystemTray.cs (No hard coupling in LumoraCore.cs)
    // Safe to delete this file completely if your app does not need a tray icon or auto-start.
    // =========================================================================
    public static partial class LumoraCore
    {
        #region SECTION 04: SYSTEM TRAY ENGINE

        private static readonly ConditionalWeakTable<Window, LumoraTrayIcon> _trayRegistry = new();

        /// <summary>
        /// Converts any WPF vector Geometry into a crisp Win32 HICON handle for the Windows notification area or window icon.
        /// Automatically handles 32-bit alpha transparency with zero external dependencies.
        /// </summary>
        public static IntPtr CreateIconFromGeometry(
            Geometry geometry,
            Brush? fill = null,
            Brush? stroke = null,
            double strokeThickness = 1.0,
            int size = 32)
        {
            var visual = new DrawingVisual();
            using (var dc = visual.RenderOpen())
            {
                dc.DrawGeometry(fill ?? Brushes.DodgerBlue, stroke != null ? new Pen(stroke, strokeThickness) : null, geometry);
            }

            var rtb = new RenderTargetBitmap(size, size, 96, 96, PixelFormats.Pbgra32);
            rtb.Render(visual);

            int stride = size * 4;
            byte[] pixels = new byte[stride * size];
            rtb.CopyPixels(pixels, stride, 0);

            GCHandle handle = GCHandle.Alloc(pixels, GCHandleType.Pinned);
            IntPtr hbmColor = IntPtr.Zero;
            IntPtr hbmMask = IntPtr.Zero;
            try
            {
                hbmColor = CreateBitmap(size, size, 1, 32, handle.AddrOfPinnedObject());
                byte[] maskPixels = new byte[(size * size) / 8];
                GCHandle maskHandle = GCHandle.Alloc(maskPixels, GCHandleType.Pinned);
                try
                {
                    hbmMask = CreateBitmap(size, size, 1, 1, maskHandle.AddrOfPinnedObject());
                }
                finally
                {
                    maskHandle.Free();
                }

                ICONINFO info = new ICONINFO
                {
                    fIcon = true,
                    xHotspot = 0,
                    yHotspot = 0,
                    hbmMask = hbmMask,
                    hbmColor = hbmColor
                };

                return CreateIconIndirect(ref info);
            }
            finally
            {
                handle.Free();
                if (hbmColor != IntPtr.Zero) DeleteObject(hbmColor);
                if (hbmMask != IntPtr.Zero) DeleteObject(hbmMask);
            }
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct ICONINFO
        {
            public bool fIcon;
            public int xHotspot;
            public int yHotspot;
            public IntPtr hbmMask;
            public IntPtr hbmColor;
        }

        [DllImport("user32.dll")]
        private static extern IntPtr CreateIconIndirect(ref ICONINFO icon);

        [DllImport("gdi32.dll")]
        private static extern IntPtr CreateBitmap(int nWidth, int nHeight, uint cPlanes, uint cBitsPerPel, IntPtr lpvBits);

        [DllImport("gdi32.dll")]
        private static extern bool DeleteObject(IntPtr hObject);

        [DllImport("user32.dll")]
        private static extern bool DestroyIcon(IntPtr hIcon);

        private static Brush GetDefaultAppAccentBrush(Window? window = null)
        {
            if (window != null && window.TryFindResource("AccentBrush") is Brush wBrush)
                return wBrush;
            if (Application.Current != null && Application.Current.TryFindResource("AccentBrush") is Brush aBrush)
                return aBrush;
            return new SolidColorBrush(Color.FromRgb(88, 101, 242));
        }

        /// <summary>
        /// Attaches and manages a system tray icon for the specified window in one line.
        /// Supports vector geometry, tooltip, custom context menu, close/minimize to tray, and silent startup.
        /// Automatically disposes when the window closes.
        /// </summary>
        public const string DEFAULT_LUMORA_ICON = "M14.7,2.75 Q16,2 17.3,2.75 L26.7,8.25 Q28,9 28,10.5 V21.5 Q28,23 26.7,23.75 L17.3,29.25 Q16,30 14.7,29.25 L5.3,23.75 Q4,23 4,21.5 V10.5 Q4,9 5.3,8.25 Z M15.1,6.56 L8.9,10.44 Q8,11 8.9,11.56 L15.1,15.44 Q16,16 16.9,15.44 L23.1,11.56 Q24,11 23.1,10.44 L16.9,6.56 Q16,6 15.1,6.56 Z M7,14.5 Q7,13.5 7.86,14.01 L13.64,17.49 Q14.5,18 14.5,19 V25.5 Q14.5,26.5 13.67,25.95 L7.83,22.05 Q7,21.5 7,20.5 Z M17.5,19 Q17.5,18 18.36,17.49 L24.14,14.01 Q25,13.5 25,14.5 V20.5 Q25,21.5 24.17,22.05 L18.33,25.95 Q17.5,26.5 17.5,25.5 Z";

        /// <summary>
        /// Attaches and manages a system tray icon for the specified window in one line.
        /// Supports vector iconPath (SVG path string), tooltip, custom context menu, close/minimize to tray, and silent startup.
        /// Automatically uses built-in modern vector icon if no window icon exists.
        /// Automatically disposes when the window closes.
        /// </summary>
        public static LumoraTrayIcon AttachTrayIcon(
            Window window,
            string? tooltip = null,
            ContextMenu? menu = null,
            bool closeToTray = false,
            bool minimizeToTray = false,
            bool checkStartupLaunch = false,
            bool visible = true,
            string? iconPath = null,
            Brush? iconBrush = null)
        {
            IntPtr customHIcon = IntPtr.Zero;
            bool ownsIcon = false;
            Brush defaultBrush = iconBrush ?? GetDefaultAppAccentBrush(window);

            if (!string.IsNullOrWhiteSpace(iconPath))
            {
                try
                {
                    var geo = Geometry.Parse(iconPath);
                    customHIcon = CreateIconFromGeometry(geo, defaultBrush);
                    ownsIcon = true;
                }
                catch { }
            }
            else
            {
                IntPtr wIcon = LumoraTrayIcon.GetWindowNativeIcon(window);
                if (wIcon != IntPtr.Zero)
                {
                    customHIcon = wIcon;
                    ownsIcon = false;
                }
                else
                {
                    try
                    {
                        var defaultGeo = Geometry.Parse(DEFAULT_LUMORA_ICON);
                        customHIcon = CreateIconFromGeometry(defaultGeo, defaultBrush);
                        ownsIcon = true;
                    }
                    catch { }
                }
            }

            var tray = new LumoraTrayIcon(window, tooltip, menu, closeToTray, minimizeToTray, checkStartupLaunch, visible, customHIcon, ownsIcon);
            _trayRegistry.AddOrUpdate(window, tray);
            return tray;
        }

        /// <summary>
        /// Retrieves the active LumoraTrayIcon associated with the specified window.
        /// </summary>
        public static LumoraTrayIcon? GetTrayIcon(Window window)
        {
            _trayRegistry.TryGetValue(window, out var tray);
            return tray;
        }

        /// <summary>
        /// Dynamically toggles or sets the visibility of the tray icon associated with the specified window.
        /// </summary>
        public static void SetTrayIconVisible(Window window, bool visible)
        {
            if (_trayRegistry.TryGetValue(window, out var tray))
            {
                tray.Visible = visible;
            }
        }

        /// <summary>
        /// Gets whether the tray icon associated with the specified window is currently visible.
        /// </summary>
        public static bool IsTrayIconVisible(Window window)
        {
            return _trayRegistry.TryGetValue(window, out var tray) && tray.Visible;
        }

        #region WINDOWS STARTUP HELPER

        private const string RUN_REG_PATH = @"Software\Microsoft\Windows\CurrentVersion\Run";

        /// <summary>
        /// Checks whether the application is configured to run automatically with Windows startup in HKCU.
        /// </summary>
        public static bool IsStartupWithWindows(string? appName = null)
        {
            try
            {
                string name = appName 
                    ?? Assembly.GetEntryAssembly()?.GetName().Name 
                    ?? Process.GetCurrentProcess().ProcessName;

                using var key = Microsoft.Win32.Registry.CurrentUser.OpenSubKey(RUN_REG_PATH, false);
                return key?.GetValue(name) != null;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Enables or disables running the application at Windows startup.
        /// Automatically handles .exe path resolution, double quotation marks, and background arguments (default: "--startup").
        /// </summary>
        public static bool SetStartupWithWindows(bool enable, string? appName = null, string args = "--startup")
        {
            try
            {
                string name = appName 
                    ?? Assembly.GetEntryAssembly()?.GetName().Name 
                    ?? Process.GetCurrentProcess().ProcessName;

                using var key = Microsoft.Win32.Registry.CurrentUser.OpenSubKey(RUN_REG_PATH, true);
                if (key == null) return false;

                if (enable)
                {
                    string? path = Environment.ProcessPath;
                    if (string.IsNullOrEmpty(path))
                    {
                        try { path = Process.GetCurrentProcess().MainModule?.FileName; } catch { }
                    }

                    if (path != null && path.EndsWith(".dll", StringComparison.OrdinalIgnoreCase))
                    {
                        path = path.Substring(0, path.Length - 4) + ".exe";
                    }

                    if (!string.IsNullOrEmpty(path))
                    {
                        string value = string.IsNullOrWhiteSpace(args) ? $"\"{path}\"" : $"\"{path}\" {args.Trim()}";
                        key.SetValue(name, value);
                        return true;
                    }
                    return false;
                }
                else
                {
                    key.DeleteValue(name, false);
                    return true;
                }
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Checks whether the current process was launched with startup / background arguments (e.g. "--startup", "--minimized", or "--tray").
        /// </summary>
        public static bool IsLaunchedAtStartup(string[]? args = null)
        {
            var cmdArgs = args ?? Environment.GetCommandLineArgs();
            foreach (var arg in cmdArgs)
            {
                if (arg.Equals("--startup", StringComparison.OrdinalIgnoreCase) ||
                    arg.Equals("--minimized", StringComparison.OrdinalIgnoreCase) ||
                    arg.Equals("--tray", StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }
            return false;
        }

        #endregion

        /// <summary>
        /// Pure WPF / Win32 System Tray Manager (Zero WinForms dependency).
        /// Handles DPI scaling, sleep/wake coordinate preservation, single/double click, and custom context menus.
        /// </summary>
        public sealed class LumoraTrayIcon : IDisposable
        {
            [DllImport("shell32.dll", CharSet = CharSet.Auto)]
            private static extern bool Shell_NotifyIcon(uint dwMessage, ref NOTIFYICONDATA lpData);

            [DllImport("user32.dll")]
            private static extern bool GetCursorPos(out POINT lpPoint);

            [DllImport("user32.dll")]
            private static extern bool SetForegroundWindow(IntPtr hWnd);

            [DllImport("user32.dll")]
            private static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

            [DllImport("user32.dll", SetLastError = true)]
            private static extern IntPtr LoadIcon(IntPtr hInstance, IntPtr lpIconName);

            [DllImport("user32.dll", CharSet = CharSet.Auto)]
            private static extern IntPtr SendMessage(IntPtr hWnd, uint Msg, IntPtr wParam, IntPtr lParam);

            [DllImport("shell32.dll", CharSet = CharSet.Auto)]
            private static extern IntPtr ExtractIcon(IntPtr hInst, string lpszExeFileName, int nIconIndex);

            [DllImport("user32.dll")]
            private static extern bool PostMessage(IntPtr hWnd, uint Msg, IntPtr wParam, IntPtr lParam);
            private const uint WM_NULL = 0x0000;

            private const int IDI_APPLICATION = 32512;
            private const uint WM_GETICON = 0x007F;
            private const int ICON_SMALL = 0;
            private const int ICON_BIG = 1;
            private const int ICON_SMALL2 = 2;

            public static IntPtr GetWindowNativeIcon(Window? window)
            {
                if (window == null) return IntPtr.Zero;
                try
                {
                    var hwnd = new WindowInteropHelper(window).Handle;
                    if (hwnd != IntPtr.Zero)
                    {
                        IntPtr h = SendMessage(hwnd, WM_GETICON, (IntPtr)ICON_SMALL2, IntPtr.Zero);
                        if (h != IntPtr.Zero) return h;
                        h = SendMessage(hwnd, WM_GETICON, (IntPtr)ICON_SMALL, IntPtr.Zero);
                        if (h != IntPtr.Zero) return h;
                        h = SendMessage(hwnd, WM_GETICON, (IntPtr)ICON_BIG, IntPtr.Zero);
                        if (h != IntPtr.Zero) return h;
                    }
                }
                catch { }
                return IntPtr.Zero;
            }

            public static IntPtr GetWindowOrAppIcon(Window? window)
            {
                IntPtr wIcon = GetWindowNativeIcon(window);
                if (wIcon != IntPtr.Zero) return wIcon;

                try
                {
                    var defaultGeo = Geometry.Parse(DEFAULT_LUMORA_ICON);
                    return CreateIconFromGeometry(defaultGeo, GetDefaultAppAccentBrush(window));
                }
                catch { }

                try
                {
                    string? exePath = Environment.ProcessPath;
                    if (string.IsNullOrEmpty(exePath))
                    {
                        try { exePath = Process.GetCurrentProcess().MainModule?.FileName; } catch { }
                    }

                    if (!string.IsNullOrEmpty(exePath) && System.IO.File.Exists(exePath))
                    {
                        IntPtr hExt = ExtractIcon(IntPtr.Zero, exePath, 0);
                        if (hExt != IntPtr.Zero && hExt != (IntPtr)1) return hExt;
                    }
                }
                catch { }

                return LoadIcon(IntPtr.Zero, (IntPtr)IDI_APPLICATION);
            }

            public bool CloseToTray { get; set; }
            public bool MinimizeToTray { get; set; }
            public bool IsDisposed => _disposed;

            private readonly bool _ownsIcon;

            private static void RestoreAndActivate(Window window)
            {
                if (!window.IsVisible)
                    window.Show();
                if (window.WindowState == WindowState.Minimized)
                {
                    IntPtr hwnd = new WindowInteropHelper(window).Handle;
                    if (hwnd != IntPtr.Zero)
                        ShowWindow(hwnd, 9 /* SW_RESTORE */);
                    else
                        window.WindowState = WindowState.Normal;
                }
                window.Activate();
            }

            public LumoraTrayIcon(
                Window window,
                string? tooltip = null,
                ContextMenu? menu = null,
                bool closeToTray = false,
                bool minimizeToTray = false,
                bool checkStartupLaunch = false,
                bool visible = true,
                IntPtr customHIcon = default,
                bool ownsIcon = false)
                : this(customHIcon != IntPtr.Zero ? customHIcon : GetWindowOrAppIcon(window), tooltip ?? window.Title ?? "Application", visible)
            {
                _ownsIcon = ownsIcon;
                CloseToTray = closeToTray;
                MinimizeToTray = minimizeToTray;

                if (checkStartupLaunch && IsLaunchedAtStartup())
                {
                    // Silent background launch: suppress initial display cleanly in memory
                    window.ShowActivated = false;
                    window.Visibility = Visibility.Hidden;

                    window.SourceInitialized += (s, e) =>
                    {
                        window.Dispatcher.BeginInvoke(System.Windows.Threading.DispatcherPriority.Send, new Action(() =>
                        {
                            window.Hide();
                        }));
                    };
                }

                if (menu != null)
                {
                    ContextMenuProvider = _ => menu;
                }
                else
                {
                    // Dynamic provider: evaluates on each click to support dynamic themes, languages, and custom XAML resources
                    ContextMenuProvider = _ =>
                    {
                        if (window.TryFindResource("TrayMenu") as ContextMenu is ContextMenu resMenu)
                            return resMenu;

                        return CreateDefaultTrayMenu(window);
                    };
                }

                LeftClick += _ =>
                {
                    if (window.IsVisible && window.WindowState != WindowState.Minimized)
                    {
                        window.Hide();
                    }
                    else
                    {
                        RestoreAndActivate(window);
                    }
                };

                DoubleClick += _ => RestoreAndActivate(window);

                window.Closing += (s, e) =>
                {
                    if (!_disposed && CloseToTray && Visible)
                    {
                        // Tray icon is visible: minimize to tray instead of closing
                        e.Cancel = true;
                        window.Hide();
                    }
                    else
                    {
                        // Either CloseToTray is false, OR tray icon is currently hidden/not visible:
                        // Perform a clean, complete application shutdown!
                        ExitApplication();
                    }
                };

                window.StateChanged += (s, e) =>
                {
                    if (!_disposed && MinimizeToTray && Visible && window.WindowState == WindowState.Minimized)
                    {
                        window.Hide();
                    }
                };

                window.Closed += (_, _) => Dispose();
                if (Application.Current != null)
                {
                    Application.Current.Exit += (_, _) => Dispose();
                }
            }

            /// <summary>
            /// Unregisters tray icon, resets close intercepts, and terminates the application cleanly.
            /// </summary>
            public void ExitApplication()
            {
                CloseToTray = false;
                MinimizeToTray = false;
                Dispose();
                try
                {
                    Application.Current?.Shutdown();
                }
                catch { }
            }

            private ContextMenu CreateDefaultTrayMenu(Window window)
            {
                var menu = new ContextMenu();

                if ((window.TryFindResource("TrayMenuStyle") ?? Application.Current?.TryFindResource("TrayMenuStyle")) as Style is Style menuStyle)
                    menu.Style = menuStyle;

                var itemStyle = (window.TryFindResource("TrayItemStyle") ?? Application.Current?.TryFindResource("TrayItemStyle")) as Style;

                // 1. Open Window Item
                string openText = (window.TryFindResource("str_TrayOpen") ?? Application.Current?.TryFindResource("str_TrayOpen")) as string ?? "Open Application";
                var itemOpen = new MenuItem { Header = openText };
                if (itemStyle != null)
                    itemOpen.Style = itemStyle;

                itemOpen.SetResourceReference(HeaderedItemsControl.HeaderProperty, "str_TrayOpen");

                var openIcon = new System.Windows.Shapes.Path
                {
                    Data = Geometry.Parse("M20,2H4C2.89,2 2,2.89 2,4V20C2,21.11 2.89,22 4,22H20C21.11,22 22,21.11 22,20V4C22,2.89 21.11,2 20,2M20,20H4V8H20V20M20,6H4V4H20V6Z"),
                    Fill = GetDefaultAppAccentBrush(window),
                    Stretch = Stretch.Uniform,
                    Width = 13,
                    Height = 13
                };
                if (window.TryFindResource("AccentBrush") != null || Application.Current?.TryFindResource("AccentBrush") != null)
                {
                    openIcon.SetResourceReference(System.Windows.Shapes.Path.FillProperty, "AccentBrush");
                }
                itemOpen.Icon = openIcon;
                itemOpen.Click += (_, _) => RestoreAndActivate(window);

                // 2. Separator
                var sep = new Separator();
                if ((window.TryFindResource("TraySeparatorStyle") ?? Application.Current?.TryFindResource("TraySeparatorStyle")) as Style is Style sepStyle)
                    sep.Style = sepStyle;

                // 3. Exit Application Item
                string exitText = (window.TryFindResource("str_TrayExit") ?? Application.Current?.TryFindResource("str_TrayExit")) as string ?? "Exit";
                var itemExit = new MenuItem { Header = exitText };
                if (itemStyle != null)
                    itemExit.Style = itemStyle;

                itemExit.SetResourceReference(HeaderedItemsControl.HeaderProperty, "str_TrayExit");

                var exitGeometry = (window.TryFindResource("Geometry_Exit")
                    ?? Application.Current?.TryFindResource("Geometry_Exit")) as Geometry
                    ?? Geometry.Parse("M13,3H11V13H13V3M17.83,5.17L16.41,6.59C17.99,7.86 19,9.81 19,12A7,7 0 0,1 12,19C8.14,19 5,15.88 5,12C5,9.81 6.01,7.86 7.58,6.58L6.17,5.17C4.23,6.82 3,9.26 3,12A9,9 0 0,0 12,21A9,9 0 0,0 21,12C21,9.26 19.77,6.82 17.83,5.17Z");

                var exitIcon = new System.Windows.Shapes.Path
                {
                    Data = exitGeometry,
                    Fill = new SolidColorBrush(Color.FromRgb(0xE5, 0x39, 0x35)),
                    Stretch = Stretch.Uniform,
                    Width = 13,
                    Height = 13
                };
                itemExit.Icon = exitIcon;
                itemExit.Click += (_, _) => ExitApplication();

                menu.Items.Add(itemOpen);
                menu.Items.Add(sep);
                menu.Items.Add(itemExit);

                return menu;
            }

            [StructLayout(LayoutKind.Sequential)]
            private struct POINT { public int x; public int y; }

            [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
            private struct NOTIFYICONDATA
            {
                public uint cbSize;
                public IntPtr hWnd;
                public uint uID;
                public uint uFlags;
                public uint uCallbackMessage;
                public IntPtr hIcon;
                [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)]
                public string szTip;
                public uint dwState;
                public uint dwStateMask;
                [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 256)]
                public string szInfo;
                public uint uTimeoutOrVersion;
                [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 64)]
                public string szInfoTitle;
                public uint dwInfoFlags;
                public Guid guidItem;
                public IntPtr hBalloonIcon;
            }

            private const uint NIM_ADD = 0x00000000;
            private const uint NIM_MODIFY = 0x00000001;
            private const uint NIM_DELETE = 0x00000002;
            private const uint NIF_MESSAGE = 0x00000001;
            private const uint NIF_ICON = 0x00000002;
            private const uint NIF_TIP = 0x00000004;

            private const uint WM_TRAY = 0x8001;
            private const uint WM_LBUTTONDOWN = 0x0201;
            private const uint WM_LBUTTONUP = 0x0202;
            private const uint WM_LBUTTONDBLCLK = 0x0203;
            private const uint WM_RBUTTONDOWN = 0x0204;
            private const uint WM_RBUTTONUP = 0x0205;

            private readonly HwndSource _msgSource;
            private readonly uint _id;
            private bool _disposed;
            private bool _visible = true;
            private IntPtr _hIcon;
            private string _tooltip = string.Empty;
            private ContextMenu? _activeMenu;

            public event Action<Point>? LeftClick;
            public event Action<Point>? DoubleClick;
            public Func<Point, ContextMenu?>? ContextMenuProvider { get; set; }

            /// <summary>
            /// Gets or sets whether the icon is visible in the Windows taskbar notification area.
            /// Setting to false removes the icon without destroying message handlers.
            /// </summary>
            public bool Visible
            {
                get => _visible && !_disposed;
                set
                {
                    if (_disposed || _visible == value) return;
                    _visible = value;
                    if (_visible) AddIcon();
                    else RemoveIcon();
                }
            }

            public void Show() => Visible = true;
            public void Hide() => Visible = false;

            private void AddIcon()
            {
                if (_disposed) return;
                NOTIFYICONDATA nid = new NOTIFYICONDATA
                {
                    cbSize = (uint)Marshal.SizeOf<NOTIFYICONDATA>(),
                    hWnd = _msgSource.Handle,
                    uID = _id,
                    uFlags = NIF_MESSAGE | NIF_ICON | NIF_TIP,
                    uCallbackMessage = WM_TRAY,
                    hIcon = _hIcon,
                    szTip = _tooltip.Length > 127 ? _tooltip.Substring(0, 127) : _tooltip
                };
                Shell_NotifyIcon(NIM_ADD, ref nid);
            }

            private void RemoveIcon()
            {
                NOTIFYICONDATA nid = new NOTIFYICONDATA
                {
                    cbSize = (uint)Marshal.SizeOf<NOTIFYICONDATA>(),
                    hWnd = _msgSource.Handle,
                    uID = _id
                };
                Shell_NotifyIcon(NIM_DELETE, ref nid);
            }

            public LumoraTrayIcon(IntPtr hIcon, string tooltip, bool visible = true)
            {
                if (hIcon == IntPtr.Zero)
                {
                    hIcon = GetWindowOrAppIcon(null);
                }

                _hIcon = hIcon;
                _tooltip = tooltip ?? "";
                _visible = visible;
                _id = (uint)new Random().Next(1000, 99999);

                var p = new HwndSourceParameters("LumoraTrayWindow")
                {
                    Width = 0,
                    Height = 0,
                    WindowStyle = 0,
                    ExtendedWindowStyle = 0x00000080 // WS_EX_TOOLWINDOW: hidden from Alt-Tab
                };
                _msgSource = new HwndSource(p);
                _msgSource.AddHook(WndProc);

                if (_visible)
                {
                    AddIcon();
                }
            }

            public void UpdateTooltip(string tooltip)
            {
                if (_disposed) return;
                _tooltip = tooltip ?? "";
                if (!_visible) return;
                NOTIFYICONDATA nid = new NOTIFYICONDATA
                {
                    cbSize = (uint)Marshal.SizeOf<NOTIFYICONDATA>(),
                    hWnd = _msgSource.Handle,
                    uID = _id,
                    uFlags = NIF_TIP,
                    szTip = _tooltip.Length > 127 ? _tooltip.Substring(0, 127) : _tooltip
                };
                Shell_NotifyIcon(NIM_MODIFY, ref nid);
            }

            public void ShowContextMenu(ContextMenu menu)
            {
                _activeMenu = menu;
                menu.StaysOpen = false;

                // Sync FlowDirection dynamically with active application language
                var flow = (Application.Current?.TryFindResource("AppFlowDirection") is FlowDirection fd)
                    ? fd
                    : (Application.Current?.MainWindow?.FlowDirection ?? FlowDirection.LeftToRight);
                menu.FlowDirection = flow;

                // Bring hidden message window to foreground so the ContextMenu gains activation and outside clicks close it cleanly
                SetForegroundWindow(_msgSource.Handle);

                // Get exact physical mouse coordinates
                GetCursorPos(out var pt);

                // Use logical DPI scaling to fix multi-monitor displacement in WPF
                // Get PresentationSource from our dedicated hidden tray message window (zero physical window on screen)
                var source = _msgSource ?? (Application.Current?.MainWindow != null ? PresentationSource.FromVisual(Application.Current.MainWindow) : null);
                double scaleX = 1.0, scaleY = 1.0;
                var compTarget = source?.CompositionTarget;
                if (compTarget != null)
                {
                    scaleX = compTarget.TransformFromDevice.M11;
                    scaleY = compTarget.TransformFromDevice.M22;
                }

                menu.Placement = PlacementMode.AbsolutePoint;
                menu.HorizontalOffset = pt.x * scaleX;
                menu.VerticalOffset = pt.y * scaleY;

                if (!menu.IsOpen)
                {
                    menu.IsOpen = true;
                }

                // Post null message to ensure task-switch context as per Win32 Shell NotifyIcon specifications
                if (_msgSource != null) PostMessage(_msgSource.Handle, WM_NULL, IntPtr.Zero, IntPtr.Zero);
            }

            private IntPtr WndProc(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
            {
                if (msg == WM_TRAY && (uint)wParam.ToInt32() == _id)
                {
                    uint evt = (uint)lParam.ToInt32();
                    GetCursorPos(out var ptNative);
                    var pt = new Point(ptNative.x, ptNative.y);

                    switch (evt)
                    {
                        case WM_LBUTTONDOWN:
                            if (_activeMenu?.IsOpen == true) _activeMenu.IsOpen = false;
                            break;
                        case WM_LBUTTONUP:
                            LeftClick?.Invoke(pt);
                            break;
                        case WM_LBUTTONDBLCLK:
                            if (_activeMenu?.IsOpen == true) _activeMenu.IsOpen = false;
                            DoubleClick?.Invoke(pt);
                            break;
                        case WM_RBUTTONUP:
                        case 0x007B: // WM_CONTEXTMENU
                            if (ContextMenuProvider != null)
                            {
                                var menu = ContextMenuProvider(pt);
                                if (menu != null) ShowContextMenu(menu);
                            }
                            break;
                    }
                    handled = true;
                }
                return IntPtr.Zero;
            }

            public void Dispose()
            {
                if (_disposed) return;
                _disposed = true;
                CloseToTray = false;
                MinimizeToTray = false;
                if (_ownsIcon && _hIcon != IntPtr.Zero)
                {
                    DestroyIcon(_hIcon);
                    _hIcon = IntPtr.Zero;
                }
                RemoveIcon();
                _msgSource.Dispose();
            }
        }

        #endregion
    }
}
