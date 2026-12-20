using System;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace Lumora.Wpf
{
    /// <summary>
    /// Specifies the active selection indicator style for Sidebar navigation items.
    /// </summary>
    public enum SidebarSelectMode
    {
        /// <summary>
        /// Combines the rounded active pill highlight with a crisp vertical AccentBrush indicator stripe (Default).
        /// </summary>
        HighlightWithBar,

        /// <summary>
        /// Uses only the rounded active pill highlight without a vertical side stripe.
        /// </summary>
        HighlightOnly
    }

    // =========================================================================
    // SECTION 09: Unified Animated Responsive Sidebar [OPTIONAL MODULE]
    // Circle: LumoraStyles.xaml [SECTION 09] <-> Core/09_Sidebar.cs <-> LumoraCore.cs [SECTION 08 / 09 Hook]
    // Uses SidebarTipMode & TrySyncSidebarToolTipModeHook from Section 08 (08_ToolTips.cs).
    // Safe to delete if your app does not use AttachSidebar / SidebarHelper.
    // =========================================================================
    public static partial class LumoraCore
    {
        #region SECTION 09: SIDEBARS (UNIFIED COLLAPSIBLE / FIXED ENGINE)

        private sealed class SidebarBindingState
        {
            public FrameworkElement Container = null!;
            public ColumnDefinition Column = null!;
            public double CollapsedWidth;
            public double ExpandedWidth;
            public double DurationMs;
            public ButtonBase? HamburgerButton;
            public RoutedEventHandler? HamburgerClickHandler;
        }

        private static readonly ConditionalWeakTable<FrameworkElement, SidebarBindingState> _sidebarStates = new();

        /// <summary>
        /// Attaches a unified collapsible/fixed Sidebar engine to a sidebar container and its host ColumnDefinition.
        /// Configures tooltip style (WithArrow / WithoutArrow), active selection style (HighlightWithBar / HighlightOnly),
        /// and smooth GridAnimation toggle when clicking the optional hamburger button.
        /// </summary>
        public static void AttachSidebar(
            FrameworkElement sidebarContainer,
            ColumnDefinition sidebarColumn,
            ButtonBase? hamburgerButton = null,
            double collapsedWidth = 52,
            double expandedWidth = 170,
            double durationMs = 200,
            bool startExpanded = false,
            SidebarTipMode? toolTipStyle = null,
            SidebarSelectMode selectionStyle = SidebarSelectMode.HighlightWithBar)
        {
            if (sidebarContainer == null || sidebarColumn == null) return;

            TryInitToolTipsHook();

            var state = _sidebarStates.GetOrCreateValue(sidebarContainer);
            if (state.HamburgerButton != null && state.HamburgerClickHandler != null)
            {
                state.HamburgerButton.Click -= state.HamburgerClickHandler;
            }

            state.Container = sidebarContainer;
            state.Column = sidebarColumn;
            state.CollapsedWidth = collapsedWidth;
            state.ExpandedWidth = expandedWidth;
            state.DurationMs = durationMs;

            if (toolTipStyle.HasValue)
                SidebarHelper.SetToolTipMode(sidebarContainer, toolTipStyle.Value);
            SidebarHelper.SetSelectionMode(sidebarContainer, selectionStyle);
            SidebarHelper.SetIsExpanded(sidebarContainer, startExpanded);

            sidebarColumn.BeginAnimation(ColumnDefinition.WidthProperty, null);
            sidebarColumn.Width = new GridLength(startExpanded ? expandedWidth : collapsedWidth);

            if (hamburgerButton != null)
            {
                state.HamburgerButton = hamburgerButton;
                state.HamburgerClickHandler = (_, _) => ToggleSidebar(sidebarContainer);
                hamburgerButton.Click += state.HamburgerClickHandler;
            }
        }

        /// <summary>
        /// Toggles an attached Sidebar between collapsed and expanded states and returns the new IsExpanded state.
        /// </summary>
        public static bool ToggleSidebar(FrameworkElement sidebarContainer)
        {
            if (sidebarContainer == null || !_sidebarStates.TryGetValue(sidebarContainer, out _))
                return false;

            bool expand = !SidebarHelper.GetIsExpanded(sidebarContainer);
            SetSidebarExpanded(sidebarContainer, expand);
            return expand;
        }

        /// <summary>
        /// Programmatically sets the expanded/collapsed state of an attached Sidebar with smooth GridLength animation.
        /// </summary>
        public static void SetSidebarExpanded(FrameworkElement sidebarContainer, bool expand)
        {
            if (sidebarContainer == null || !_sidebarStates.TryGetValue(sidebarContainer, out var state))
                return;

            SidebarHelper.SetIsExpanded(sidebarContainer, expand);
            AnimateSidebar(state.Column, expand, state.CollapsedWidth, state.ExpandedWidth, state.DurationMs);
        }

        /// <summary>
        /// Toggles a collapsible sidebar between collapsedWidth (e.g. 52px) and expandedWidth (e.g. 170px) with smooth quadratic easing.
        /// </summary>
        public static void AnimateSidebar(ColumnDefinition sidebarColumn, bool expand, double collapsedWidth = 52, double expandedWidth = 170, double durationMs = 200)
        {
            double from = sidebarColumn.ActualWidth > 0 ? sidebarColumn.ActualWidth : sidebarColumn.Width.Value;
            double to = expand ? expandedWidth : collapsedWidth;

            var anim = new GridAnimation
            {
                From = new GridLength(from),
                To = new GridLength(to),
                Duration = TimeSpan.FromMilliseconds(durationMs),
                EasingFunction = new QuadraticEase { EasingMode = EasingMode.EaseOut }
            };

            sidebarColumn.BeginAnimation(ColumnDefinition.WidthProperty, anim);
        }

        #endregion

        static partial void TrySyncSidebarToolTipModeHook(ToolTip toolTip, ref SidebarTipMode? resolvedMode)
        {
            SidebarTipMode finalMode = resolvedMode ?? DefaultSidebarToolTipMode;

            if (toolTip.PlacementTarget is DependencyObject target
                && DependencyPropertyHelper.GetValueSource(target, SidebarHelper.ToolTipModeProperty).BaseValueSource != BaseValueSource.Default)
            {
                finalMode = SidebarHelper.GetToolTipMode(target);
            }

            if (SidebarHelper.GetToolTipMode(toolTip) != finalMode)
            {
                SidebarHelper.SetToolTipMode(toolTip, finalMode);
            }
        }
    }

    /// <summary>
    /// Attached helper for Lumora Sidebars. Provides inherited IsExpanded, ToolTipMode (WithArrow / WithoutArrow),
    /// and SelectionMode (HighlightWithBar / HighlightOnly) properties across all child sidebar buttons.
    /// </summary>
    public static class SidebarHelper
    {

        public static readonly DependencyProperty IsExpandedProperty =
            DependencyProperty.RegisterAttached(
                "IsExpanded",
                typeof(bool),
                typeof(SidebarHelper),
                new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.Inherits));

        public static bool GetIsExpanded(DependencyObject obj) => (bool)obj.GetValue(IsExpandedProperty);
        public static void SetIsExpanded(DependencyObject obj, bool value) => obj.SetValue(IsExpandedProperty, value);

        public static readonly DependencyProperty ToolTipModeProperty =
            DependencyProperty.RegisterAttached(
                "ToolTipMode",
                typeof(SidebarTipMode),
                typeof(SidebarHelper),
                new FrameworkPropertyMetadata(SidebarTipMode.WithArrow, FrameworkPropertyMetadataOptions.Inherits));

        public static SidebarTipMode GetToolTipMode(DependencyObject obj) => (SidebarTipMode)obj.GetValue(ToolTipModeProperty);
        public static void SetToolTipMode(DependencyObject obj, SidebarTipMode value) => obj.SetValue(ToolTipModeProperty, value);

        public static readonly DependencyProperty SelectionModeProperty =
            DependencyProperty.RegisterAttached(
                "SelectionMode",
                typeof(SidebarSelectMode),
                typeof(SidebarHelper),
                new FrameworkPropertyMetadata(SidebarSelectMode.HighlightWithBar, FrameworkPropertyMetadataOptions.Inherits));

        public static SidebarSelectMode GetSelectionMode(DependencyObject obj) => (SidebarSelectMode)obj.GetValue(SelectionModeProperty);
        public static void SetSelectionMode(DependencyObject obj, SidebarSelectMode value) => obj.SetValue(SelectionModeProperty, value);
    }
}
