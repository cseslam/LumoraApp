using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Media3D;

namespace Lumora.Wpf
{
    /// <summary>
    /// Specifies the visual style of ToolTips displayed by collapsed Sidebar items.
    /// </summary>
    public enum SidebarTipMode
    {
        /// <summary>
        /// Floating card with a pointer triangle aimed at the hovered sidebar item (Default).
        /// </summary>
        WithArrow,

        /// <summary>
        /// Clean floating card aligned beside the hovered sidebar item without a pointer arrow.
        /// </summary>
        WithoutArrow
    }

    // =========================================================================
    // SECTION 08: ToolTips Engine (Global Style & Sidebar Pointer Sync) [OPTIONAL MODULE]
    // Circle: LumoraStyles.xaml [SECTION 08] <-> Core/08_ToolTips.cs <-> LumoraCore.cs [SECTION 08 / 09]
    // Note: SidebarTipMode enum is shared with Section 09 (09_Sidebar.cs).
    //
    // Hierarchy (Lowest -> Highest Priority):
    //   1. Library Default   : ModernToolTipStyle ON + SidebarTipMode.WithArrow
    //   2. App-Wide C#       : LumoraCore.ConfigureDefaults(enableToolTips: ..., sidebarToolTipMode: ...)
    //   3. App / Window XAML : lumora:LumoraCore.EnableToolTips="False" | SidebarToolTipMode="WithoutArrow"
    //   4. Per-Sidebar C#/XAML: SidebarHelper.SetToolTipMode(...) / AttachSidebar(..., toolTipStyle: ...)
    // =========================================================================
    public static partial class LumoraCore
    {
        #region SECTION 08: TOOLTIPS ENGINE

        private static bool _toolTipEngineInitialized;

        /// <summary>
        /// Initializes global ToolTip popup synchronization (Section 08) so ToolTip popups
        /// inherit <c>SidebarToolTipMode</c> across Sidebar, Window, App.xaml Style, and ConfigureDefaults.
        /// Automatically invoked by <c>LumoraWindowStyle</c> and <c>AttachSidebar</c>.
        /// </summary>
        public static void InitializeToolTipEngine()
        {
            if (_toolTipEngineInitialized)
                return;

            _toolTipEngineInitialized = true;

            EventManager.RegisterClassHandler(
                typeof(ToolTip),
                FrameworkElement.LoadedEvent,
                new RoutedEventHandler((s, _) => SyncToolTipPopup(s as ToolTip)));

            EventManager.RegisterClassHandler(
                typeof(ToolTip),
                ToolTip.OpenedEvent,
                new RoutedEventHandler((s, _) => SyncToolTipPopup(s as ToolTip)));
        }

        /// <summary>
        /// Enables or disables the global <c>ModernToolTipStyle</c> across the application at runtime.
        /// Individual windows can still override this via <c>lumora:LumoraCore.EnableToolTips</c>.
        /// </summary>
        public static void EnableGlobalToolTips(bool enable = true)
        {
            if (Application.Current == null)
                return;

            if (enable)
            {
                var ttStyle = Application.Current.TryFindResource("ModernToolTipStyle") as Style;
                if (ttStyle != null)
                    Application.Current.Resources[typeof(ToolTip)] = ttStyle;
            }
            else
            {
                Application.Current.Resources.Remove(typeof(ToolTip));
            }
        }

        internal static SidebarTipMode ResolveEffectiveSidebarToolTipMode(DependencyObject? target)
        {
            DependencyObject? cursor = target;
            while (cursor != null)
            {
                if (DependencyPropertyHelper.GetValueSource(cursor, SidebarToolTipModeProperty).BaseValueSource != BaseValueSource.Default)
                    return GetSidebarToolTipMode(cursor);

                DependencyObject? visualParent = (cursor is Visual || cursor is Visual3D)
                    ? VisualTreeHelper.GetParent(cursor)
                    : null;
                cursor = visualParent ?? LogicalTreeHelper.GetParent(cursor);
            }

            if (target != null && Window.GetWindow(target) is Window win)
                return GetSidebarToolTipMode(win);

            return DefaultSidebarToolTipMode;
        }

        private static void SyncToolTipPopup(ToolTip? toolTip)
        {
            if (toolTip == null)
                return;

            var target = toolTip.PlacementTarget as DependencyObject;
            SidebarTipMode? resolved = ResolveEffectiveSidebarToolTipMode(target);
            InvokeSyncSidebarToolTipMode(toolTip, ref resolved);
        }

        static partial void TryInitToolTipsHook() => InitializeToolTipEngine();

        #endregion
    }
}
