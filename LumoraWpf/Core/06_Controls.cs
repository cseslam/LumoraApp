using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Shapes;
using System.Windows.Threading;
using Point = System.Windows.Point;

namespace Lumora.Wpf
{
    // =========================================================================
    // SECTION 06: Enhanced Controls, Helpers & Animations [CORE/OPTIONAL MODULE]
    // Circle: LumoraStyles.xaml [SECTION 06] <-> Core/06_Controls.cs <-> LumoraCore.cs [SECTION 06]
    // Auto-enabled globally via LumoraWindowStyle (toggle via lumora:LumoraCore.AutoControlsStyle="False").
    // =========================================================================
    public static partial class LumoraCore
    {
        #region SECTION 06: ENHANCED CONTROLS & DROPDOWN MENUS

        /// <summary>
        /// Explicit permission: Enables modern styling application-wide for selected control types.
        /// Default values for all parameters are true. When not called or when parameters are false,
        /// controls remain 100% classic default WPF.
        /// </summary>
        /// <summary>True once EnableGlobalControlsStyle has been invoked explicitly.</summary>
        public static bool HasExplicitGlobalControlsStyle { get; private set; }

        public static void EnableGlobalControlsStyle(
            bool textBox = true,
            bool textBoxMenu = true,
            bool button = true,
            bool buttonMenu = true,
            bool scrollBar = true,
            bool scrollBarMenu = true,
            bool dataGrid = true,
            bool listView = true,
            bool toolTip = true)
        {
            if (Application.Current == null) return;
            HasExplicitGlobalControlsStyle = true;

            // 1. TextBox & TextBoxMenu
            if (textBox && textBoxMenu)
            {
                var style = Application.Current.TryFindResource("ModernTextBoxStyle") as Style;
                if (style != null) Application.Current.Resources[typeof(TextBox)] = style;
            }
            else if (textBox && !textBoxMenu)
            {
                var style = Application.Current.TryFindResource("ModernTextBoxBaseStyle") as Style;
                if (style != null) Application.Current.Resources[typeof(TextBox)] = style;
            }
            else if (!textBox && textBoxMenu)
            {
                var menu = Application.Current.TryFindResource("GlobalTextBoxContextMenu") as ContextMenu;
                var style = new Style(typeof(TextBox));
                if (menu != null) style.Setters.Add(new Setter(FrameworkElement.ContextMenuProperty, menu));
                Application.Current.Resources[typeof(TextBox)] = style;
            }
            else
            {
                Application.Current.Resources.Remove(typeof(TextBox));
            }

            // 2. Button & ButtonMenu (Dropdown Menus & ContextMenus)
            if (button)
            {
                var btnStyle = Application.Current.TryFindResource("ModernButtonStyle") as Style;
                if (btnStyle != null) Application.Current.Resources[typeof(Button)] = btnStyle;
            }
            else
            {
                Application.Current.Resources.Remove(typeof(Button));
            }

            if (buttonMenu)
            {
                var menuStyle = Application.Current.TryFindResource("TitleMenuStyle") as Style;
                if (menuStyle != null) Application.Current.Resources[typeof(ContextMenu)] = menuStyle;
                var itemStyle = Application.Current.TryFindResource("TitleItemStyle") as Style;
                if (itemStyle != null) Application.Current.Resources[typeof(MenuItem)] = itemStyle;
            }
            else
            {
                Application.Current.Resources.Remove(typeof(ContextMenu));
                Application.Current.Resources.Remove(typeof(MenuItem));
            }

            // 3. ScrollBar & ScrollBarMenu
            if (scrollBar && scrollBarMenu)
            {
                var style = Application.Current.TryFindResource("ModernScrollBarStyle") as Style;
                if (style != null) Application.Current.Resources[typeof(ScrollBar)] = style;
                var svStyle = Application.Current.TryFindResource("ModernScrollViewerStyle") as Style;
                if (svStyle != null) Application.Current.Resources[typeof(ScrollViewer)] = svStyle;
            }
            else if (scrollBar && !scrollBarMenu)
            {
                var style = Application.Current.TryFindResource("ModernScrollBarBaseStyle") as Style;
                if (style != null) Application.Current.Resources[typeof(ScrollBar)] = style;
                var svStyle = Application.Current.TryFindResource("ModernScrollViewerStyle") as Style;
                if (svStyle != null) Application.Current.Resources[typeof(ScrollViewer)] = svStyle;
            }
            else if (!scrollBar && scrollBarMenu)
            {
                var menu = Application.Current.TryFindResource("GlobalScrollBarContextMenu") as ContextMenu;
                var style = new Style(typeof(ScrollBar));
                if (menu != null) style.Setters.Add(new Setter(FrameworkElement.ContextMenuProperty, menu));
                Application.Current.Resources[typeof(ScrollBar)] = style;
                Application.Current.Resources.Remove(typeof(ScrollViewer));
            }
            else
            {
                Application.Current.Resources.Remove(typeof(ScrollBar));
                Application.Current.Resources.Remove(typeof(ScrollViewer));
            }

            // 4. DataGrid
            if (dataGrid)
            {
                var dgStyle = Application.Current.TryFindResource("ModernDataGridStyle") as Style;
                if (dgStyle != null) Application.Current.Resources[typeof(DataGrid)] = dgStyle;
                var colStyle = Application.Current.TryFindResource("ModernDataGridColumnHeaderStyle") as Style;
                if (colStyle != null) Application.Current.Resources[typeof(DataGridColumnHeader)] = colStyle;
                var rowStyle = Application.Current.TryFindResource("ModernDataGridRowStyle") as Style;
                if (rowStyle != null) Application.Current.Resources[typeof(DataGridRow)] = rowStyle;
                var cellStyle = Application.Current.TryFindResource("ModernDataGridCellStyle") as Style;
                if (cellStyle != null) Application.Current.Resources[typeof(DataGridCell)] = cellStyle;
            }
            else
            {
                Application.Current.Resources.Remove(typeof(DataGrid));
                Application.Current.Resources.Remove(typeof(DataGridColumnHeader));
                Application.Current.Resources.Remove(typeof(DataGridRow));
                Application.Current.Resources.Remove(typeof(DataGridCell));
            }

            // 5. ListView
            if (listView)
            {
                var lvStyle = Application.Current.TryFindResource("ModernListViewStyle") as Style;
                if (lvStyle != null) Application.Current.Resources[typeof(ListView)] = lvStyle;
                var itemStyle = Application.Current.TryFindResource("ModernListViewItemStyle") as Style;
                if (itemStyle != null) Application.Current.Resources[typeof(ListViewItem)] = itemStyle;
            }
            else
            {
                Application.Current.Resources.Remove(typeof(ListView));
                Application.Current.Resources.Remove(typeof(ListViewItem));
            }

            // 6. ToolTip
            if (toolTip)
            {
                var ttStyle = Application.Current.TryFindResource("ModernToolTipStyle") as Style;
                if (ttStyle != null) Application.Current.Resources[typeof(ToolTip)] = ttStyle;
            }
            else
            {
                Application.Current.Resources.Remove(typeof(ToolTip));
            }
        }

        /// <summary>
        /// Explicit permission: Enables the modern Lumora TextBox style application-wide across all TextBoxes.
        /// </summary>
        public static void EnableGlobalTextBoxStyle(bool enable = true, bool enableMenu = true)
        {
            EnableGlobalControlsStyle(textBox: enable, textBoxMenu: enableMenu, button: false, buttonMenu: false, scrollBar: false, scrollBarMenu: false, dataGrid: false, listView: false, toolTip: false);
        }

        #endregion

        static partial void TryEnableControlsStyleHook(bool enableToolTips)
        {
            if (!HasExplicitGlobalControlsStyle)
                EnableGlobalControlsStyle(toolTip: enableToolTips);
        }
    }

    #region HELPER & ANIMATION CLASSES (XAML-ACCESSIBLE)

    /// <summary>
    /// Converts DataGridHeadersVisibility to Visibility based on the parameter ("Column", "Row", or "All").
    /// </summary>
    public class DataGridHeadersVisibilityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is DataGridHeadersVisibility visibility)
            {
                string param = parameter?.ToString() ?? "";
                if (param == "Column")
                {
                    return (visibility == DataGridHeadersVisibility.Column || visibility == DataGridHeadersVisibility.All)
                        ? Visibility.Visible : Visibility.Collapsed;
                }
                if (param == "Row")
                {
                    return (visibility == DataGridHeadersVisibility.Row || visibility == DataGridHeadersVisibility.All)
                        ? Visibility.Visible : Visibility.Collapsed;
                }
                if (param == "All")
                {
                    return (visibility == DataGridHeadersVisibility.All)
                        ? Visibility.Visible : Visibility.Collapsed;
                }
            }
            return Visibility.Collapsed;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => throw new NotImplementedException();
    }

    /// <summary>
    /// Shared cascading column resize engine matching XLUnlocker's push/pull behavior for DataGrid &amp; GridView.
    /// </summary>
    internal static class TableColumnResizeEngine
    {
        public static double MeasureHeaderMinWidth(object? headerContent, Control owner, double explicitMin)
        {
            if (explicitMin > 0)
                return explicitMin;

            string text = headerContent switch
            {
                TextBlock tb => tb.Text ?? "",
                ContentControl cc => cc.Content?.ToString() ?? "",
                _ => headerContent?.ToString() ?? ""
            };

            if (string.IsNullOrWhiteSpace(text))
                return 45.0;

            try
            {
                double dpi = VisualTreeHelper.GetDpi(owner).PixelsPerDip;
                var typeface = new Typeface(owner.FontFamily, owner.FontStyle, FontWeights.SemiBold, owner.FontStretch);
                double fontSize = owner.FontSize > 0 ? owner.FontSize : 12.5;
                var ft = new FormattedText(
                    text,
                    CultureInfo.CurrentUICulture,
                    owner.FlowDirection,
                    typeface,
                    fontSize,
                    Brushes.Black,
                    dpi);

                // Header text width + comfortable horizontal padding (20px) + breathing room / sort arrow (18px)
                return Math.Max(60.0, Math.Ceiling(ft.Width + 38.0));
            }
            catch
            {
                return 68.0;
            }
        }

        public static bool ComputeAdjacentPushPull(double[] widths, double[] mins, int dragIndex, double delta)
        {
            if (widths.Length < 2 || dragIndex < 0 || dragIndex >= widths.Length - 1 || Math.Abs(delta) < 0.05)
                return false;

            if (delta > 0)
            {
                // Expanding: cascade squish forward (right in LTR / left in RTL) down to each column's MinWidth
                double stealAmount = delta;
                for (int i = dragIndex + 1; i < widths.Length; i++)
                {
                    double availableToSteal = Math.Max(0, widths[i] - mins[i]);
                    if (availableToSteal > 0)
                    {
                        if (availableToSteal >= stealAmount)
                        {
                            widths[i] -= stealAmount;
                            stealAmount = 0;
                            break;
                        }
                        else
                        {
                            widths[i] = mins[i];
                            stealAmount -= availableToSteal;
                        }
                    }
                }

                double actualGain = delta - stealAmount;
                widths[dragIndex] += actualGain;
            }
            else
            {
                // Shrinking: shrink dragged column to MinWidth, then cascade backward if dragged further
                double shrinkAmount = -delta;
                double availableToGive = Math.Max(0, widths[dragIndex] - mins[dragIndex]);

                if (shrinkAmount <= availableToGive)
                {
                    widths[dragIndex] -= shrinkAmount;
                    widths[dragIndex + 1] += shrinkAmount;
                }
                else
                {
                    widths[dragIndex] = mins[dragIndex];
                    double actualSpaceFreed = availableToGive;
                    double remainingShrinkNeeded = shrinkAmount - availableToGive;

                    for (int i = dragIndex - 1; i >= 0 && remainingShrinkNeeded > 0; i--)
                    {
                        double prevAvailable = Math.Max(0, widths[i] - mins[i]);
                        if (prevAvailable > 0)
                        {
                            if (prevAvailable >= remainingShrinkNeeded)
                            {
                                widths[i] -= remainingShrinkNeeded;
                                actualSpaceFreed += remainingShrinkNeeded;
                                remainingShrinkNeeded = 0;
                                break;
                            }
                            else
                            {
                                widths[i] = mins[i];
                                actualSpaceFreed += prevAvailable;
                                remainingShrinkNeeded -= prevAvailable;
                            }
                        }
                    }

                    widths[dragIndex + 1] += actualSpaceFreed;
                }
            }

            return true;
        }

        public static void ComputeContainerResize(double[] widths, double[] mins, double availableSpace)
        {
            if (widths.Length == 0 || availableSpace < 80) return;

            double currentSum = 0;
            for (int i = 0; i < widths.Length; i++)
            {
                if (widths[i] < mins[i]) widths[i] = mins[i];
                currentSum += widths[i];
            }

            double delta = availableSpace - currentSum;
            if (Math.Abs(delta) < 0.25) return;

            if (delta > 0)
            {
                // Container grew: give extra space to the last column
                widths[widths.Length - 1] += delta;
            }
            else
            {
                // Container shrank: steal sequentially from last column backward down to each column's MinWidth
                double stealAmount = -delta;
                for (int i = widths.Length - 1; i >= 0 && stealAmount > 0; i--)
                {
                    double availableToSteal = Math.Max(0, widths[i] - mins[i]);
                    if (availableToSteal > 0)
                    {
                        if (availableToSteal >= stealAmount)
                        {
                            widths[i] -= stealAmount;
                            stealAmount = 0;
                            break;
                        }
                        else
                        {
                            widths[i] = mins[i];
                            stealAmount -= availableToSteal;
                        }
                    }
                }
            }
        }

        public static T? FindVisualChild<T>(DependencyObject parent, string? name = null) where T : FrameworkElement
        {
            int count = VisualTreeHelper.GetChildrenCount(parent);
            for (int i = 0; i < count; i++)
            {
                var child = VisualTreeHelper.GetChild(parent, i);
                if (child is T typed && (name == null || typed.Name == name))
                    return typed;

                var nested = FindVisualChild<T>(child, name);
                if (nested != null)
                    return nested;
            }
            return null;
        }
    }

    /// <summary>
    /// Attached helper for WPF DataGrid. Provides CornerRadius customization, edge gripper flags,
    /// and automatic cascading column resizing matching XLUnlocker.
    /// </summary>
    public static class DataGridHelper
    {
        public static readonly DependencyProperty CornerRadiusProperty =
            DependencyProperty.RegisterAttached(
                "CornerRadius",
                typeof(CornerRadius),
                typeof(DataGridHelper),
                new FrameworkPropertyMetadata(new CornerRadius(8), FrameworkPropertyMetadataOptions.AffectsRender, OnCornerRadiusChanged));

        public static CornerRadius GetCornerRadius(DependencyObject obj) => (CornerRadius)obj.GetValue(CornerRadiusProperty);
        public static void SetCornerRadius(DependencyObject obj, CornerRadius value) => obj.SetValue(CornerRadiusProperty, value);

        public static readonly DependencyProperty InnerCornerRadiusProperty =
            DependencyProperty.RegisterAttached(
                "InnerCornerRadius",
                typeof(CornerRadius),
                typeof(DataGridHelper),
                new FrameworkPropertyMetadata(new CornerRadius(7), FrameworkPropertyMetadataOptions.AffectsRender));

        public static CornerRadius GetInnerCornerRadius(DependencyObject obj) => (CornerRadius)obj.GetValue(InnerCornerRadiusProperty);
        public static void SetInnerCornerRadius(DependencyObject obj, CornerRadius value) => obj.SetValue(InnerCornerRadiusProperty, value);

        public static readonly DependencyProperty MinWidthProperty =
            DependencyProperty.RegisterAttached("MinWidth", typeof(double), typeof(DataGridHelper), new PropertyMetadata(0.0));

        public static double GetMinWidth(DependencyObject obj) => (double)obj.GetValue(MinWidthProperty);
        public static void SetMinWidth(DependencyObject obj, double value) => obj.SetValue(MinWidthProperty, value);

        public static readonly DependencyProperty IsFirstColumnProperty =
            DependencyProperty.RegisterAttached("IsFirstColumn", typeof(bool), typeof(DataGridHelper), new PropertyMetadata(false));

        public static bool GetIsFirstColumn(DependencyObject obj) => (bool)obj.GetValue(IsFirstColumnProperty);
        public static void SetIsFirstColumn(DependencyObject obj, bool value) => obj.SetValue(IsFirstColumnProperty, value);

        public static readonly DependencyProperty IsLastColumnProperty =
            DependencyProperty.RegisterAttached("IsLastColumn", typeof(bool), typeof(DataGridHelper), new PropertyMetadata(false));

        public static bool GetIsLastColumn(DependencyObject obj) => (bool)obj.GetValue(IsLastColumnProperty);
        public static void SetIsLastColumn(DependencyObject obj, bool value) => obj.SetValue(IsLastColumnProperty, value);

        public static readonly DependencyProperty AutoProportionalResizeProperty =
            DependencyProperty.RegisterAttached(
                "AutoProportionalResize",
                typeof(bool),
                typeof(DataGridHelper),
                new PropertyMetadata(false, OnAutoProportionalResizeChanged));

        public static bool GetAutoProportionalResize(DependencyObject obj) => (bool)obj.GetValue(AutoProportionalResizeProperty);
        public static void SetAutoProportionalResize(DependencyObject obj, bool value) => obj.SetValue(AutoProportionalResizeProperty, value);

        private sealed class ResizeState
        {
            public bool IsAdjusting;
            public readonly Dictionary<DataGridColumn, double> PreviousWidths = new();
            public readonly Dictionary<DataGridColumn, EventHandler> ColumnHandlers = new();
            public ScrollViewer? ScrollViewer;
            public System.ComponentModel.DependencyPropertyDescriptor? ScrollDescriptor;
            public EventHandler? ScrollChangedHandler;
            public System.ComponentModel.DependencyPropertyDescriptor? ItemsSourceDescriptor;
            public EventHandler? ItemsSourceChangedHandler;
            public Action<string>? LanguageHandler;
        }

        private static readonly ConditionalWeakTable<DataGrid, ResizeState> _states = new();

        private static void OnCornerRadiusChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var cr = (CornerRadius)e.NewValue;
            double innerTopLeft = Math.Max(0, cr.TopLeft - 1);
            double innerTopRight = Math.Max(0, cr.TopRight - 1);
            double innerBottomRight = Math.Max(0, cr.BottomRight - 1);
            double innerBottomLeft = Math.Max(0, cr.BottomLeft - 1);
            d.SetValue(InnerCornerRadiusProperty, new CornerRadius(innerTopLeft, innerTopRight, innerBottomRight, innerBottomLeft));
        }

        private static void OnAutoProportionalResizeChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is DataGrid dg && (bool)e.NewValue)
            {
                var state = _states.GetOrCreateValue(dg);
                dg.Loaded -= OnDataGridLoaded;
                dg.Unloaded -= OnDataGridUnloaded;
                dg.SizeChanged -= OnDataGridSizeChanged;
                dg.ColumnReordered -= OnDataGridColumnReordered;

                dg.Loaded += OnDataGridLoaded;
                dg.Unloaded += OnDataGridUnloaded;
                dg.SizeChanged += OnDataGridSizeChanged;
                dg.ColumnReordered += OnDataGridColumnReordered;

                dg.Columns.CollectionChanged -= OnColumnsChanged;
                dg.Columns.CollectionChanged += OnColumnsChanged;

                if (dg.IsLoaded)
                {
                    InitializeDataGrid(dg, state);
                }
            }
        }

        private static void OnColumnsChanged(object? sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            foreach (var kv in _states)
            {
                if (ReferenceEquals(kv.Key.Columns, sender))
                {
                    UpdateColumnEdgeFlags(kv.Key);
                    kv.Key.Dispatcher.BeginInvoke(new Action(() =>
                    {
                        InitializeDataGrid(kv.Key, kv.Value);
                    }), DispatcherPriority.Loaded);
                    break;
                }
            }
        }

        private static void OnDataGridLoaded(object sender, RoutedEventArgs e)
        {
            if (sender is DataGrid dg && _states.TryGetValue(dg, out var state))
            {
                InitializeDataGrid(dg, state);
            }
        }

        private static void OnDataGridUnloaded(object sender, RoutedEventArgs e)
        {
            if (sender is DataGrid dg && _states.TryGetValue(dg, out var state))
            {
                var widthDesc = System.ComponentModel.DependencyPropertyDescriptor.FromProperty(
                    DataGridColumn.WidthProperty, typeof(DataGridColumn));
                if (widthDesc != null)
                {
                    foreach (var kv in state.ColumnHandlers)
                        widthDesc.RemoveValueChanged(kv.Key, kv.Value);
                    state.ColumnHandlers.Clear();
                }

                if (state.ScrollDescriptor != null && state.ScrollViewer != null && state.ScrollChangedHandler != null)
                {
                    state.ScrollDescriptor.RemoveValueChanged(state.ScrollViewer, state.ScrollChangedHandler);
                    state.ScrollDescriptor = null;
                    state.ScrollViewer = null;
                    state.ScrollChangedHandler = null;
                }
                if (state.ItemsSourceDescriptor != null && state.ItemsSourceChangedHandler != null)
                {
                    state.ItemsSourceDescriptor.RemoveValueChanged(dg, state.ItemsSourceChangedHandler);
                    state.ItemsSourceDescriptor = null;
                    state.ItemsSourceChangedHandler = null;
                }
                if (state.LanguageHandler != null)
                {
                    LumoraCore.LanguageChanged -= state.LanguageHandler;
                    state.LanguageHandler = null;
                }
            }
        }

        private static void OnDataGridColumnReordered(object? sender, DataGridColumnEventArgs e)
        {
            if (sender is DataGrid dg && _states.TryGetValue(dg, out var state))
            {
                UpdateColumnEdgeFlags(dg);
                dg.Dispatcher.BeginInvoke(new Action(() =>
                {
                    EnforceWidths(dg, state);
                }), DispatcherPriority.Loaded);
            }
        }

        private static void OnDataGridSizeChanged(object sender, SizeChangedEventArgs e)
        {
            if (!e.WidthChanged) return;
            if (sender is DataGrid dg && _states.TryGetValue(dg, out var state))
            {
                EnforceWidths(dg, state);
            }
        }

        private static void InitializeDataGrid(DataGrid dg, ResizeState state)
        {
            UpdateColumnEdgeFlags(dg);

            if (state.ItemsSourceDescriptor == null)
            {
                var itemsDesc = System.ComponentModel.DependencyPropertyDescriptor.FromProperty(
                    ItemsControl.ItemsSourceProperty, typeof(DataGrid));
                if (itemsDesc != null)
                {
                    EventHandler itemsHandler = (_, _) => dg.Dispatcher.BeginInvoke(new Action(() =>
                    {
                        HookScrollViewer(dg, state);
                        EnforceWidths(dg, state);
                    }), DispatcherPriority.Loaded);
                    itemsDesc.AddValueChanged(dg, itemsHandler);
                    state.ItemsSourceDescriptor = itemsDesc;
                    state.ItemsSourceChangedHandler = itemsHandler;
                }
            }

            dg.Dispatcher.BeginInvoke(new Action(() =>
            {
                if (!dg.IsLoaded) return;
                HookScrollViewer(dg, state);

                var widthDesc = System.ComponentModel.DependencyPropertyDescriptor.FromProperty(
                    DataGridColumn.WidthProperty, typeof(DataGridColumn));

                if (widthDesc != null)
                {
                    state.IsAdjusting = true;
                    foreach (var col in dg.Columns)
                    {
                        double explicitHelperMin = GetMinWidth(col);
                        if (explicitHelperMin <= 0 && col.MinWidth > 20.0)
                        {
                            SetMinWidth(col, col.MinWidth);
                        }
                        // Clear native MinWidth so WPF lets DragDelta pass below MinWidth for backward cascade
                        col.MinWidth = 0;

                        double min = TableColumnResizeEngine.MeasureHeaderMinWidth(col.Header, dg, GetMinWidth(col));
                        double w = col.ActualWidth > 0 ? col.ActualWidth : (col.Width.IsAbsolute ? col.Width.Value : min);
                        w = Math.Max(min, w);

                        // Freeze resolved star/auto columns to Pixel after layout so subsequent drag-resizes cascade predictably
                        if (!col.Width.IsAbsolute)
                        {
                            col.Width = new DataGridLength(w, DataGridLengthUnitType.Pixel);
                        }
                        state.PreviousWidths[col] = w;

                        if (!state.ColumnHandlers.ContainsKey(col))
                        {
                            EventHandler handler = (s, _) => OnColumnWidthChanged(dg, state, s as DataGridColumn);
                            widthDesc.AddValueChanged(col, handler);
                            state.ColumnHandlers[col] = handler;
                        }
                    }
                    state.IsAdjusting = false;
                }

                if (state.LanguageHandler == null)
                {
                    state.LanguageHandler = _ => dg.Dispatcher.BeginInvoke(new Action(() => EnforceWidths(dg, state)), DispatcherPriority.Loaded);
                    LumoraCore.LanguageChanged += state.LanguageHandler;
                }

                EnforceWidths(dg, state);
            }), DispatcherPriority.Loaded);
        }

        private static void HookScrollViewer(DataGrid dg, ResizeState state)
        {
            if (state.ScrollViewer != null) return;
            var sv = TableColumnResizeEngine.FindVisualChild<ScrollViewer>(dg, "DG_ScrollViewer");
            if (sv == null) return;

            var desc = System.ComponentModel.DependencyPropertyDescriptor.FromProperty(
                ScrollViewer.ComputedVerticalScrollBarVisibilityProperty, typeof(ScrollViewer));
            if (desc != null)
            {
                EventHandler handler = (_, _) => dg.Dispatcher.BeginInvoke(new Action(() =>
                {
                    EnforceWidths(dg, state);
                }), DispatcherPriority.Render);

                desc.AddValueChanged(sv, handler);
                state.ScrollViewer = sv;
                state.ScrollDescriptor = desc;
                state.ScrollChangedHandler = handler;
            }
        }

        private static void UpdateColumnEdgeFlags(DataGrid dg)
        {
            var ordered = GetOrderedColumns(dg);
            for (int i = 0; i < ordered.Count; i++)
            {
                SetIsFirstColumn(ordered[i], i == 0);
                SetIsLastColumn(ordered[i], i == ordered.Count - 1);
            }

            dg.Dispatcher.BeginInvoke(new Action(() =>
            {
                var presenter = TableColumnResizeEngine.FindVisualChild<DataGridColumnHeadersPresenter>(dg);
                if (presenter == null) return;
                SyncHeaderEdgeFlags(presenter, ordered);
            }), DispatcherPriority.Loaded);
        }

        private static void SyncHeaderEdgeFlags(DependencyObject root, List<DataGridColumn> ordered)
        {
            int count = VisualTreeHelper.GetChildrenCount(root);
            for (int i = 0; i < count; i++)
            {
                var child = VisualTreeHelper.GetChild(root, i);
                if (child is DataGridColumnHeader hdr)
                {
                    bool isFirst = hdr.Column != null && ordered.Count > 0 && ReferenceEquals(hdr.Column, ordered[0]);
                    bool isLast = hdr.Column != null && ordered.Count > 0 && ReferenceEquals(hdr.Column, ordered[ordered.Count - 1]);
                    bool isFiller = hdr.Name == "PART_FillerColumnHeader";

                    SetIsFirstColumn(hdr, isFirst);
                    SetIsLastColumn(hdr, isLast);

                    if (hdr.Template?.FindName("PART_RightHeaderGripper", hdr) is Thumb rightGripper)
                    {
                        bool hideRight = isLast || isFiller;
                        rightGripper.IsEnabled = !hideRight;
                        rightGripper.IsHitTestVisible = !hideRight;
                        rightGripper.Width = hideRight ? 0 : 6;
                        rightGripper.Visibility = hideRight ? Visibility.Collapsed : Visibility.Visible;
                    }
                    if (hdr.Template?.FindName("PART_LeftHeaderGripper", hdr) is Thumb leftGripper)
                    {
                        bool hideLeft = isFirst || isFiller;
                        leftGripper.IsEnabled = !hideLeft;
                        leftGripper.IsHitTestVisible = !hideLeft;
                        leftGripper.Width = hideLeft ? 0 : 6;
                        if (hideLeft) leftGripper.Visibility = Visibility.Collapsed;
                    }
                    continue;
                }
                SyncHeaderEdgeFlags(child, ordered);
            }
        }

        private static List<DataGridColumn> GetOrderedColumns(DataGrid dg)
        {
            var list = new List<DataGridColumn>();
            foreach (var col in dg.Columns)
            {
                if (col.Visibility == Visibility.Visible)
                    list.Add(col);
            }
            list.Sort((a, b) => a.DisplayIndex.CompareTo(b.DisplayIndex));
            return list;
        }

        private static void OnColumnWidthChanged(DataGrid dg, ResizeState state, DataGridColumn? col)
        {
            if (state.IsAdjusting || col == null) return;

            if (col.Width.IsAuto || double.IsNaN(col.Width.DisplayValue))
            {
                dg.Dispatcher.BeginInvoke(new Action(() =>
                {
                    double min = TableColumnResizeEngine.MeasureHeaderMinWidth(col.Header, dg, GetMinWidth(col));
                    double target = Math.Max(min, col.ActualWidth);
                    state.IsAdjusting = true;
                    col.Width = new DataGridLength(target, DataGridLengthUnitType.Pixel);
                    state.IsAdjusting = false;
                    ApplyAdjacentPushPull(dg, state, col);
                }), DispatcherPriority.Loaded);
                return;
            }

            ApplyAdjacentPushPull(dg, state, col);
        }

        private static void ApplyAdjacentPushPull(DataGrid dg, ResizeState state, DataGridColumn draggedCol)
        {
            if (!state.PreviousWidths.TryGetValue(draggedCol, out double oldWidth)) return;
            var ordered = GetOrderedColumns(dg);
            int index = ordered.IndexOf(draggedCol);
            if (index == -1) return;

            double newWidth = draggedCol.Width.IsAbsolute ? draggedCol.Width.Value : draggedCol.ActualWidth;
            double delta = newWidth - oldWidth;
            if (Math.Abs(delta) < 0.1) return;

            state.IsAdjusting = true;

            if (index == ordered.Count - 1)
            {
                draggedCol.Width = new DataGridLength(oldWidth, DataGridLengthUnitType.Pixel);
                state.IsAdjusting = false;
                return;
            }

            double[] widths = new double[ordered.Count];
            double[] mins = new double[ordered.Count];
            for (int i = 0; i < ordered.Count; i++)
            {
                var c = ordered[i];
                widths[i] = state.PreviousWidths.TryGetValue(c, out double pw) ? pw : (c.ActualWidth > 0 ? c.ActualWidth : 100);
                mins[i] = TableColumnResizeEngine.MeasureHeaderMinWidth(c.Header, dg, GetMinWidth(c));
            }

            if (TableColumnResizeEngine.ComputeAdjacentPushPull(widths, mins, index, delta))
            {
                for (int i = 0; i < ordered.Count; i++)
                {
                    ordered[i].Width = new DataGridLength(widths[i], DataGridLengthUnitType.Pixel);
                    state.PreviousWidths[ordered[i]] = widths[i];
                }
            }

            state.IsAdjusting = false;
        }

        private static double GetAvailableWidth(DataGrid dg, ResizeState state)
        {
            double borderW = dg.BorderThickness.Left + dg.BorderThickness.Right;
            double available = dg.ActualWidth - borderW;
            var sv = state.ScrollViewer ?? TableColumnResizeEngine.FindVisualChild<ScrollViewer>(dg, "DG_ScrollViewer");
            if (sv != null && sv.ComputedVerticalScrollBarVisibility == Visibility.Visible)
            {
                available -= 10.0; // ModernScrollBar Width is 10px
            }
            return available;
        }

        private static void EnforceWidths(DataGrid dg, ResizeState state)
        {
            if (state.IsAdjusting) return;
            var ordered = GetOrderedColumns(dg);
            if (ordered.Count == 0) return;

            double available = GetAvailableWidth(dg, state);
            if (available < 80) return;

            state.IsAdjusting = true;

            double[] widths = new double[ordered.Count];
            double[] mins = new double[ordered.Count];
            for (int i = 0; i < ordered.Count; i++)
            {
                var col = ordered[i];
                mins[i] = TableColumnResizeEngine.MeasureHeaderMinWidth(col.Header, dg, GetMinWidth(col));
                double w = state.PreviousWidths.TryGetValue(col, out double pw)
                    ? pw
                    : (col.ActualWidth > 0 ? col.ActualWidth : (col.Width.IsAbsolute ? col.Width.Value : mins[i]));
                widths[i] = Math.Max(mins[i], w);
            }

            TableColumnResizeEngine.ComputeContainerResize(widths, mins, available);

            for (int i = 0; i < ordered.Count; i++)
            {
                ordered[i].Width = new DataGridLength(widths[i], DataGridLengthUnitType.Pixel);
                state.PreviousWidths[ordered[i]] = widths[i];
            }

            state.IsAdjusting = false;
        }
    }

    /// <summary>
    /// Attached helper for clipping Border content to its CornerRadius.
    /// In standard WPF, Border.ClipToBounds only clips to a rectangle and ignores CornerRadius.
    /// Setting local:BorderHelper.ClipToBounds="True" on a Border automatically creates
    /// a rounded geometry matching the Border's CornerRadius and actual dimensions.
    /// </summary>
    public static class BorderHelper
    {
        public static readonly DependencyProperty CornerRadiusProperty =
            DependencyProperty.RegisterAttached(
                "CornerRadius",
                typeof(CornerRadius),
                typeof(BorderHelper),
                new FrameworkPropertyMetadata(new CornerRadius(0), OnCornerRadiusChanged));

        public static CornerRadius GetCornerRadius(DependencyObject obj) => (CornerRadius)obj.GetValue(CornerRadiusProperty);
        public static void SetCornerRadius(DependencyObject obj, CornerRadius value) => obj.SetValue(CornerRadiusProperty, value);

        public static readonly DependencyProperty ClipToBoundsProperty =
            DependencyProperty.RegisterAttached(
                "ClipToBounds",
                typeof(bool),
                typeof(BorderHelper),
                new PropertyMetadata(false, OnClipToBoundsChanged));

        public static bool GetClipToBounds(DependencyObject obj) => (bool)obj.GetValue(ClipToBoundsProperty);
        public static void SetClipToBounds(DependencyObject obj, bool value) => obj.SetValue(ClipToBoundsProperty, value);

        private static void OnCornerRadiusChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is Border border)
            {
                border.CornerRadius = (CornerRadius)e.NewValue;
                UpdateClip(border);
            }
        }

        private static void OnClipToBoundsChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is Border border)
            {
                border.SizeChanged -= OnBorderSizeChanged;
                border.Loaded -= OnBorderLoaded;

                if ((bool)e.NewValue)
                {
                    border.SizeChanged += OnBorderSizeChanged;
                    border.Loaded += OnBorderLoaded;
                    UpdateClip(border);
                }
                else
                {
                    border.Clip = null;
                }
            }
        }

        private static void OnBorderLoaded(object sender, RoutedEventArgs e)
        {
            if (sender is Border border) UpdateClip(border);
        }

        private static void OnBorderSizeChanged(object sender, SizeChangedEventArgs e)
        {
            if (sender is Border border) UpdateClip(border);
        }

        private static void UpdateClip(Border border)
        {
            if (!GetClipToBounds(border)) return;

            double width = border.ActualWidth;
            double height = border.ActualHeight;

            if (width > 0 && height > 0)
            {
                var radius = border.CornerRadius;
                if (radius.TopLeft > 0 || radius.TopRight > 0 || radius.BottomRight > 0 || radius.BottomLeft > 0)
                {
                    if (radius.TopLeft == radius.TopRight && radius.TopLeft == radius.BottomRight && radius.TopLeft == radius.BottomLeft)
                    {
                        border.Clip = new RectangleGeometry(new Rect(0, 0, width, height), radius.TopLeft, radius.TopLeft);
                    }
                    else
                    {
                        var geometry = new PathGeometry();
                        var figure = new PathFigure { StartPoint = new Point(radius.TopLeft, 0), IsClosed = true };

                        figure.Segments.Add(new LineSegment(new Point(Math.Max(radius.TopLeft, width - radius.TopRight), 0), true));
                        if (radius.TopRight > 0)
                            figure.Segments.Add(new ArcSegment(new Point(width, radius.TopRight), new Size(radius.TopRight, radius.TopRight), 0, false, SweepDirection.Clockwise, true));

                        figure.Segments.Add(new LineSegment(new Point(width, Math.Max(radius.TopRight, height - radius.BottomRight)), true));
                        if (radius.BottomRight > 0)
                            figure.Segments.Add(new ArcSegment(new Point(width - radius.BottomRight, height), new Size(radius.BottomRight, radius.BottomRight), 0, false, SweepDirection.Clockwise, true));

                        figure.Segments.Add(new LineSegment(new Point(Math.Max(radius.BottomLeft, width - radius.BottomRight), height), true));
                        if (radius.BottomLeft > 0)
                            figure.Segments.Add(new ArcSegment(new Point(0, height - radius.BottomLeft), new Size(radius.BottomLeft, radius.BottomLeft), 0, false, SweepDirection.Clockwise, true));

                        figure.Segments.Add(new LineSegment(new Point(0, Math.Max(radius.TopLeft, height - radius.BottomLeft)), true));
                        if (radius.TopLeft > 0)
                            figure.Segments.Add(new ArcSegment(new Point(radius.TopLeft, 0), new Size(radius.TopLeft, radius.TopLeft), 0, false, SweepDirection.Clockwise, true));

                        geometry.Figures.Add(figure);
                        border.Clip = geometry;
                    }
                }
                else
                {
                    border.Clip = null;
                }
            }
        }
    }

    /// <summary>
    /// Specifies whether a Button's Tag icon renders before (Leading) or after (Trailing) its text content.
    /// </summary>
    public enum ButtonIconPlacement
    {
        Leading,
        Trailing
    }

    /// <summary>
    /// Attached helper for WPF Buttons. Provides CornerRadius, OpenMenuOnClick, KeepIconLtr, and IconPlacement functionality.
    /// </summary>
    public static class ButtonHelper
    {
        public static readonly DependencyProperty CornerRadiusProperty =
            DependencyProperty.RegisterAttached(
                "CornerRadius",
                typeof(CornerRadius),
                typeof(ButtonHelper),
                new FrameworkPropertyMetadata(new CornerRadius(4), FrameworkPropertyMetadataOptions.AffectsRender));

        public static CornerRadius GetCornerRadius(DependencyObject obj) => (CornerRadius)obj.GetValue(CornerRadiusProperty);
        public static void SetCornerRadius(DependencyObject obj, CornerRadius value) => obj.SetValue(CornerRadiusProperty, value);

        public static readonly DependencyProperty KeepIconLtrProperty =
            DependencyProperty.RegisterAttached(
                "KeepIconLtr",
                typeof(bool),
                typeof(ButtonHelper),
                new PropertyMetadata(false));

        public static bool GetKeepIconLtr(DependencyObject obj) => (bool)obj.GetValue(KeepIconLtrProperty);
        public static void SetKeepIconLtr(DependencyObject obj, bool value) => obj.SetValue(KeepIconLtrProperty, value);

        public static readonly DependencyProperty IconPlacementProperty =
            DependencyProperty.RegisterAttached(
                "IconPlacement",
                typeof(ButtonIconPlacement),
                typeof(ButtonHelper),
                new PropertyMetadata(ButtonIconPlacement.Leading));

        public static ButtonIconPlacement GetIconPlacement(DependencyObject obj) => (ButtonIconPlacement)obj.GetValue(IconPlacementProperty);
        public static void SetIconPlacement(DependencyObject obj, ButtonIconPlacement value) => obj.SetValue(IconPlacementProperty, value);

        public static readonly DependencyProperty OpenMenuOnClickProperty =
            DependencyProperty.RegisterAttached(
                "OpenMenuOnClick",
                typeof(bool),
                typeof(ButtonHelper),
                new PropertyMetadata(false, OnOpenMenuOnClickChanged));

        public static bool GetOpenMenuOnClick(DependencyObject obj) => (bool)obj.GetValue(OpenMenuOnClickProperty);
        public static void SetOpenMenuOnClick(DependencyObject obj, bool value) => obj.SetValue(OpenMenuOnClickProperty, value);

        private static void OnOpenMenuOnClickChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is ButtonBase btn)
            {
                btn.Click -= OnButtonClicked;
                if ((bool)e.NewValue)
                {
                    btn.Click += OnButtonClicked;
                }
            }
        }

        private static void OnButtonClicked(object sender, RoutedEventArgs e)
        {
            if (sender is FrameworkElement fe)
            {
                if (fe.ContextMenu == null
                    && fe is Button btn
                    && btn.Style == (btn.TryFindResource("TitleMoreButtonStyle") as Style))
                {
                    btn.ContextMenu = LumoraCore.CreateMoreMenu(Window.GetWindow(btn));
                }

                if (fe.ContextMenu != null)
                {
                    var mainFlow = (fe.TryFindResource("AppFlowDirection") is FlowDirection fd)
                        ? fd
                        : (Application.Current?.MainWindow?.FlowDirection ?? FlowDirection.LeftToRight);
                    fe.ContextMenu.FlowDirection = mainFlow;
                    fe.ContextMenu.PlacementTarget = fe;
                    fe.ContextMenu.Placement = PlacementMode.Bottom;
                    fe.ContextMenu.IsOpen = true;
                }
            }
        }
    }

    /// <summary>
    /// Attached helper for WPF TextBox. Activates the custom Delete command binding so 
    /// the context menu 'Delete' item works natively with proper CanExecute status.
    /// </summary>
    public static class TextBoxHelper
    {
        static TextBoxHelper()
        {
            CommandManager.RegisterClassCommandBinding(
                typeof(TextBox),
                new CommandBinding(
                    ApplicationCommands.Delete,
                    (s, ev) =>
                    {
                        if (s is TextBox textBox && textBox.IsEnabled && !textBox.IsReadOnly && textBox.SelectionLength > 0)
                            textBox.SelectedText = "";
                    },
                    (s, ev) =>
                    {
                        if (s is TextBox textBox)
                            ev.CanExecute = textBox.IsEnabled && !textBox.IsReadOnly && textBox.SelectionLength > 0;
                    }
                ));
        }

        /// <summary>
        /// Explicit permission: Enables the modern Lumora TextBox style application-wide across all TextBoxes.
        /// </summary>
        public static void EnableGlobal(bool enable = true, bool enableMenu = true) => LumoraCore.EnableGlobalTextBoxStyle(enable, enableMenu);

        public static readonly DependencyProperty EnableCustomDeleteProperty =
            DependencyProperty.RegisterAttached(
                "EnableCustomDelete",
                typeof(bool),
                typeof(TextBoxHelper),
                new PropertyMetadata(false, OnEnableCustomDeleteChanged));

        public static bool GetEnableCustomDelete(DependencyObject obj) => (bool)obj.GetValue(EnableCustomDeleteProperty);
        public static void SetEnableCustomDelete(DependencyObject obj, bool value) => obj.SetValue(EnableCustomDeleteProperty, value);

        private static void OnEnableCustomDeleteChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is TextBox textBox && (bool)e.NewValue)
            {
                textBox.CommandBindings.Add(new CommandBinding(
                    ApplicationCommands.Delete,
                    (s, ev) =>
                    {
                        if (textBox.IsEnabled && !textBox.IsReadOnly && textBox.SelectionLength > 0)
                            textBox.SelectedText = "";
                    },
                    (s, ev) =>
                    {
                        ev.CanExecute = textBox.IsEnabled && !textBox.IsReadOnly && textBox.SelectionLength > 0;
                    }
                ));
            }
        }
    }

    /// <summary>
    /// Attached properties for ListView and GridViewColumn providing MinWidth, MaxWidth,
    /// automatic HeaderStyle_First/Last assignment, and cascading column resizing matching XLUnlocker.
    /// </summary>
    public static class GridViewHelper
    {
        public static readonly DependencyProperty MinWidthProperty =
            DependencyProperty.RegisterAttached("MinWidth", typeof(double), typeof(GridViewHelper), new PropertyMetadata(0.0));

        public static readonly DependencyProperty MaxWidthProperty =
            DependencyProperty.RegisterAttached("MaxWidth", typeof(double), typeof(GridViewHelper), new PropertyMetadata(double.PositiveInfinity));

        public static readonly DependencyProperty AutoProportionalResizeProperty =
            DependencyProperty.RegisterAttached(
                "AutoProportionalResize",
                typeof(bool),
                typeof(GridViewHelper),
                new PropertyMetadata(false, OnAutoProportionalResizeChanged));

        public static void SetMinWidth(GridViewColumn column, double value) => column.SetValue(MinWidthProperty, value);
        public static double GetMinWidth(GridViewColumn column) => (double)column.GetValue(MinWidthProperty);

        public static void SetMaxWidth(GridViewColumn column, double value) => column.SetValue(MaxWidthProperty, value);
        public static double GetMaxWidth(GridViewColumn column) => (double)column.GetValue(MaxWidthProperty);

        public static void SetAutoProportionalResize(DependencyObject obj, bool value) => obj.SetValue(AutoProportionalResizeProperty, value);
        public static bool GetAutoProportionalResize(DependencyObject obj) => (bool)obj.GetValue(AutoProportionalResizeProperty);

        private sealed class ResizeState
        {
            public bool IsAdjusting;
            public readonly Dictionary<GridViewColumn, double> PreviousWidths = new();
            public readonly Dictionary<GridViewColumn, EventHandler> ColumnHandlers = new();
            public ScrollViewer? ScrollViewer;
            public System.ComponentModel.DependencyPropertyDescriptor? ScrollDescriptor;
            public EventHandler? ScrollChangedHandler;
            public System.ComponentModel.DependencyPropertyDescriptor? ItemsSourceDescriptor;
            public EventHandler? ItemsSourceChangedHandler;
            public Action<string>? LanguageHandler;
        }

        private static readonly ConditionalWeakTable<ListView, ResizeState> _states = new();

        private static void OnAutoProportionalResizeChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is ListView lv && (bool)e.NewValue)
            {
                var state = _states.GetOrCreateValue(lv);
                lv.Loaded -= OnListViewLoaded;
                lv.Unloaded -= OnListViewUnloaded;
                lv.SizeChanged -= OnListViewSizeChanged;

                lv.Loaded += OnListViewLoaded;
                lv.Unloaded += OnListViewUnloaded;
                lv.SizeChanged += OnListViewSizeChanged;

                if (lv.IsLoaded)
                {
                    InitializeListView(lv, state);
                }
            }
        }

        private static void OnListViewLoaded(object sender, RoutedEventArgs e)
        {
            if (sender is ListView lv && _states.TryGetValue(lv, out var state))
            {
                InitializeListView(lv, state);
            }
        }

        private static void OnListViewUnloaded(object sender, RoutedEventArgs e)
        {
            if (sender is ListView lv && _states.TryGetValue(lv, out var state))
            {
                var widthDesc = System.ComponentModel.DependencyPropertyDescriptor.FromProperty(
                    GridViewColumn.WidthProperty, typeof(GridViewColumn));
                if (widthDesc != null)
                {
                    foreach (var kv in state.ColumnHandlers)
                        widthDesc.RemoveValueChanged(kv.Key, kv.Value);
                    state.ColumnHandlers.Clear();
                }

                if (state.ScrollDescriptor != null && state.ScrollViewer != null && state.ScrollChangedHandler != null)
                {
                    state.ScrollDescriptor.RemoveValueChanged(state.ScrollViewer, state.ScrollChangedHandler);
                    state.ScrollDescriptor = null;
                    state.ScrollViewer = null;
                    state.ScrollChangedHandler = null;
                }

                if (state.ItemsSourceDescriptor != null && state.ItemsSourceChangedHandler != null)
                {
                    state.ItemsSourceDescriptor.RemoveValueChanged(lv, state.ItemsSourceChangedHandler);
                    state.ItemsSourceDescriptor = null;
                    state.ItemsSourceChangedHandler = null;
                }

                if (state.LanguageHandler != null)
                {
                    LumoraCore.LanguageChanged -= state.LanguageHandler;
                    state.LanguageHandler = null;
                }
            }
        }

        private static void OnListViewSizeChanged(object sender, SizeChangedEventArgs e)
        {
            if (!e.WidthChanged) return;
            if (sender is ListView lv && _states.TryGetValue(lv, out var state))
            {
                EnforceWidths(lv, state);
            }
        }

        private static void InitializeListView(ListView lv, ResizeState state)
        {
            if (lv.View is not GridView gv) return;

            UpdateHeaderStyles(lv, gv);

            var widthDesc = System.ComponentModel.DependencyPropertyDescriptor.FromProperty(
                GridViewColumn.WidthProperty, typeof(GridViewColumn));

            if (widthDesc != null)
            {
                foreach (var col in gv.Columns)
                {
                    if (!state.ColumnHandlers.ContainsKey(col))
                    {
                        EventHandler handler = (s, _) => OnColumnWidthChanged(lv, state, s as GridViewColumn);
                        widthDesc.AddValueChanged(col, handler);
                        state.ColumnHandlers[col] = handler;
                    }

                    double min = TableColumnResizeEngine.MeasureHeaderMinWidth(col.Header, lv, GetMinWidth(col));
                    double w = col.ActualWidth > 0 ? col.ActualWidth : (!double.IsNaN(col.Width) ? col.Width : min);
                    state.PreviousWidths[col] = Math.Max(min, w);
                }
            }

            ((System.Collections.Specialized.INotifyCollectionChanged)gv.Columns).CollectionChanged -= OnColumnsCollectionChanged;
            ((System.Collections.Specialized.INotifyCollectionChanged)gv.Columns).CollectionChanged += OnColumnsCollectionChanged;

            if (state.ItemsSourceDescriptor == null)
            {
                var itemsDesc = System.ComponentModel.DependencyPropertyDescriptor.FromProperty(
                    ItemsControl.ItemsSourceProperty, typeof(ListView));
                if (itemsDesc != null)
                {
                    EventHandler itemsHandler = (_, _) => lv.Dispatcher.BeginInvoke(new Action(() =>
                    {
                        HookScrollViewer(lv, state);
                        EnforceWidths(lv, state);
                    }), DispatcherPriority.Loaded);
                    itemsDesc.AddValueChanged(lv, itemsHandler);
                    state.ItemsSourceDescriptor = itemsDesc;
                    state.ItemsSourceChangedHandler = itemsHandler;
                }
            }

            lv.Dispatcher.BeginInvoke(new Action(() =>
            {
                if (!lv.IsLoaded) return;
                HookScrollViewer(lv, state);
                if (state.LanguageHandler == null)
                {
                    state.LanguageHandler = _ => lv.Dispatcher.BeginInvoke(new Action(() => EnforceWidths(lv, state)), DispatcherPriority.Loaded);
                    LumoraCore.LanguageChanged += state.LanguageHandler;
                }
                EnforceWidths(lv, state);
            }), DispatcherPriority.Loaded);
        }

        private static void OnColumnsCollectionChanged(object? sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            foreach (var kv in _states)
            {
                if (kv.Key.View is GridView gv && ReferenceEquals(gv.Columns, sender))
                {
                    kv.Key.Dispatcher.BeginInvoke(new Action(() =>
                    {
                        UpdateHeaderStyles(kv.Key, gv);
                        EnforceWidths(kv.Key, kv.Value);
                    }), DispatcherPriority.Loaded);
                    break;
                }
            }
        }

        private static void UpdateHeaderStyles(ListView lv, GridView gv)
        {
            if (gv.Columns.Count == 0) return;

            var styleFirst = (lv.TryFindResource("HeaderStyle_First") ?? Application.Current?.TryFindResource("HeaderStyle_First")) as Style;
            var styleLast = (lv.TryFindResource("HeaderStyle_Last") ?? Application.Current?.TryFindResource("HeaderStyle_Last")) as Style;

            for (int i = 0; i < gv.Columns.Count; i++)
            {
                var col = gv.Columns[i];
                if (i == 0)
                    col.HeaderContainerStyle = styleFirst;
                else if (i == gv.Columns.Count - 1)
                    col.HeaderContainerStyle = styleLast;
                else
                    col.HeaderContainerStyle = null;
            }

            // Ensure descending Panel.ZIndex on realized column headers so each column's resize gripper
            // overhang sits cleanly above the adjacent header edge for uninterrupted SizeWE cursor hit-testing,
            // and override WPF's built-in SplitCursor (+ crosshair) with Cursors.SizeWE (↔) matching DataGrid.
            lv.Dispatcher.BeginInvoke(new Action(() =>
            {
                var hrp = TableColumnResizeEngine.FindVisualChild<GridViewHeaderRowPresenter>(lv);
                if (hrp == null) return;
                int count = VisualTreeHelper.GetChildrenCount(hrp);
                for (int i = 0; i < count; i++)
                {
                    if (VisualTreeHelper.GetChild(hrp, i) is GridViewColumnHeader hdr && hdr.Role == GridViewColumnHeaderRole.Normal && hdr.Column != null)
                    {
                        int colIdx = gv.Columns.IndexOf(hdr.Column);
                        if (colIdx >= 0)
                            Panel.SetZIndex(hdr, 100 - colIdx);

                        if (hdr.Template?.FindName("PART_HeaderGripper", hdr) is Thumb gripper)
                        {
                            gripper.Cursor = Cursors.SizeWE;
                            gripper.MouseEnter -= OnGripperMouseEnter;
                            gripper.MouseEnter += OnGripperMouseEnter;
                        }
                    }
                }
            }), DispatcherPriority.Loaded);
        }

        private static void OnGripperMouseEnter(object sender, MouseEventArgs e)
        {
            if (sender is Thumb gripper && gripper.Cursor != Cursors.SizeWE)
            {
                gripper.Cursor = Cursors.SizeWE;
            }
        }

        private static void HookScrollViewer(ListView lv, ResizeState state)
        {
            if (state.ScrollViewer != null) return;
            var sv = TableColumnResizeEngine.FindVisualChild<ScrollViewer>(lv);
            if (sv == null) return;

            var desc = System.ComponentModel.DependencyPropertyDescriptor.FromProperty(
                ScrollViewer.ComputedVerticalScrollBarVisibilityProperty, typeof(ScrollViewer));
            if (desc != null)
            {
                EventHandler handler = (_, _) => lv.Dispatcher.BeginInvoke(new Action(() => EnforceWidths(lv, state)), DispatcherPriority.Render);
                desc.AddValueChanged(sv, handler);
                state.ScrollViewer = sv;
                state.ScrollDescriptor = desc;
                state.ScrollChangedHandler = handler;
            }
        }

        private static void OnColumnWidthChanged(ListView lv, ResizeState state, GridViewColumn? col)
        {
            if (state.IsAdjusting || col == null || lv.View is not GridView gv) return;

            if (double.IsNaN(col.Width))
            {
                lv.Dispatcher.BeginInvoke(new Action(() =>
                {
                    double min = TableColumnResizeEngine.MeasureHeaderMinWidth(col.Header, lv, GetMinWidth(col));
                    state.IsAdjusting = true;
                    col.Width = Math.Max(min, col.ActualWidth);
                    state.IsAdjusting = false;
                    ApplyAdjacentPushPull(lv, state, gv, col);
                }), DispatcherPriority.Loaded);
                return;
            }

            ApplyAdjacentPushPull(lv, state, gv, col);
        }

        private static void ApplyAdjacentPushPull(ListView lv, ResizeState state, GridView gv, GridViewColumn draggedCol)
        {
            if (!state.PreviousWidths.TryGetValue(draggedCol, out double oldWidth)) return;
            int index = gv.Columns.IndexOf(draggedCol);
            if (index == -1) return;

            double newWidth = draggedCol.Width;
            double delta = newWidth - oldWidth;
            if (Math.Abs(delta) < 0.1) return;

            state.IsAdjusting = true;

            if (index == gv.Columns.Count - 1)
            {
                draggedCol.Width = oldWidth;
                state.IsAdjusting = false;
                return;
            }

            double[] widths = new double[gv.Columns.Count];
            double[] mins = new double[gv.Columns.Count];
            for (int i = 0; i < gv.Columns.Count; i++)
            {
                var c = gv.Columns[i];
                widths[i] = state.PreviousWidths.TryGetValue(c, out double pw) ? pw : (c.ActualWidth > 0 ? c.ActualWidth : 100);
                mins[i] = TableColumnResizeEngine.MeasureHeaderMinWidth(c.Header, lv, GetMinWidth(c));
            }

            if (TableColumnResizeEngine.ComputeAdjacentPushPull(widths, mins, index, delta))
            {
                for (int i = 0; i < gv.Columns.Count; i++)
                {
                    gv.Columns[i].Width = widths[i];
                    state.PreviousWidths[gv.Columns[i]] = widths[i];
                }
            }

            state.IsAdjusting = false;
        }

        private static double GetAvailableWidth(ListView lv, ResizeState state)
        {
            double borderW = lv.BorderThickness.Left + lv.BorderThickness.Right;
            double available = lv.ActualWidth - borderW;
            var sv = state.ScrollViewer ?? TableColumnResizeEngine.FindVisualChild<ScrollViewer>(lv);
            if (sv != null && sv.ComputedVerticalScrollBarVisibility == Visibility.Visible)
            {
                available -= 10.0;
            }
            return available;
        }

        private static void EnforceWidths(ListView lv, ResizeState state)
        {
            if (state.IsAdjusting || lv.View is not GridView gv || gv.Columns.Count == 0) return;

            double available = GetAvailableWidth(lv, state);
            if (available < 80) return;

            state.IsAdjusting = true;

            double[] widths = new double[gv.Columns.Count];
            double[] mins = new double[gv.Columns.Count];
            for (int i = 0; i < gv.Columns.Count; i++)
            {
                var col = gv.Columns[i];
                mins[i] = TableColumnResizeEngine.MeasureHeaderMinWidth(col.Header, lv, GetMinWidth(col));
                double w = state.PreviousWidths.TryGetValue(col, out double pw) ? pw : (col.ActualWidth > 0 ? col.ActualWidth : (!double.IsNaN(col.Width) ? col.Width : mins[i]));
                widths[i] = Math.Max(mins[i], w);
            }

            TableColumnResizeEngine.ComputeContainerResize(widths, mins, available);

            for (int i = 0; i < gv.Columns.Count; i++)
            {
                gv.Columns[i].Width = widths[i];
                state.PreviousWidths[gv.Columns[i]] = widths[i];
            }

            state.IsAdjusting = false;
        }
    }

    /// <summary>
    /// Custom animation timeline for WPF GridLength. Enables smooth width animations on ColumnDefinitions.
    /// </summary>
    public class GridAnimation : AnimationTimeline
    {
        public override Type TargetPropertyType => typeof(GridLength);

        public static readonly DependencyProperty FromProperty =
            DependencyProperty.Register(nameof(From), typeof(GridLength), typeof(GridAnimation));

        public static readonly DependencyProperty ToProperty =
            DependencyProperty.Register(nameof(To), typeof(GridLength), typeof(GridAnimation));

        public static readonly DependencyProperty EasingFunctionProperty =
            DependencyProperty.Register(nameof(EasingFunction), typeof(IEasingFunction), typeof(GridAnimation));

        public GridLength From
        {
            get => (GridLength)GetValue(FromProperty);
            set => SetValue(FromProperty, value);
        }

        public GridLength To
        {
            get => (GridLength)GetValue(ToProperty);
            set => SetValue(ToProperty, value);
        }

        public IEasingFunction EasingFunction
        {
            get => (IEasingFunction)GetValue(EasingFunctionProperty);
            set => SetValue(EasingFunctionProperty, value);
        }

        public override object GetCurrentValue(object defaultOriginValue, object defaultDestinationValue, AnimationClock animationClock)
        {
            double fromVal = From.Value;
            double toVal = To.Value;

            if (animationClock.CurrentProgress == null) return new GridLength(fromVal);

            double progress = animationClock.CurrentProgress.Value;
            if (EasingFunction != null) progress = EasingFunction.Ease(progress);

            double current = fromVal + (toVal - fromVal) * progress;
            return new GridLength(current);
        }

        protected override Freezable CreateInstanceCore() => new GridAnimation();
    }

    #endregion


    #region SECTION 09 & 06 CONTROLS: SIDEBAR HELPER, SCROLL PASSTHROUGH & SEGMENTED SWITCH

    /// <summary>
    /// Attached helper for nested scrollable controls (DataGrid, ListView).
    /// Allows inner scrolling while the inner ScrollViewer can still scroll in the wheel direction,
    /// and smoothly passes MouseWheel events to the enclosing outer ScrollViewer once boundaries
    /// are reached or when no inner vertical scrollbar is visible.
    /// </summary>
    public static class ScrollViewerHelper
    {
        public static readonly DependencyProperty PassThroughWheelProperty =
            DependencyProperty.RegisterAttached(
                "PassThroughWheel",
                typeof(bool),
                typeof(ScrollViewerHelper),
                new PropertyMetadata(false, OnPassThroughWheelChanged));

        public static bool GetPassThroughWheel(DependencyObject obj) => (bool)obj.GetValue(PassThroughWheelProperty);
        public static void SetPassThroughWheel(DependencyObject obj, bool value) => obj.SetValue(PassThroughWheelProperty, value);

        private static void OnPassThroughWheelChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is UIElement element)
            {
                element.PreviewMouseWheel -= OnPreviewMouseWheel;
                if ((bool)e.NewValue)
                {
                    element.PreviewMouseWheel += OnPreviewMouseWheel;
                }
            }
        }

        private static void OnPreviewMouseWheel(object sender, MouseWheelEventArgs e)
        {
            if (e.Handled || sender is not DependencyObject source) return;

            var innerSv = TableColumnResizeEngine.FindVisualChild<ScrollViewer>(source);
            if (innerSv != null && innerSv.ComputedVerticalScrollBarVisibility == Visibility.Visible)
            {
                bool scrollingUp = e.Delta > 0;
                bool canScroll = scrollingUp
                    ? innerSv.VerticalOffset > 0.001
                    : innerSv.VerticalOffset < innerSv.ScrollableHeight - 0.001;

                if (canScroll)
                    return; // Let the inner table handle scrolling while not at top/bottom boundary
            }

            // Inner table cannot scroll (no scrollbar or boundary reached): bubble wheel cleanly to parent ScrollViewer
            e.Handled = true;
            if (VisualTreeHelper.GetParent(source) is UIElement parent)
            {
                var bubbled = new MouseWheelEventArgs(e.MouseDevice, e.Timestamp, e.Delta)
                {
                    RoutedEvent = UIElement.MouseWheelEvent,
                    Source = source
                };
                parent.RaiseEvent(bubbled);
            }
        }
    }


    public class SegmentedSwitch : ListBox
    {
        public static readonly DependencyProperty CornerRadiusProperty =
            DependencyProperty.Register(nameof(CornerRadius), typeof(CornerRadius), typeof(SegmentedSwitch), new PropertyMetadata(new CornerRadius(8)));

        public static readonly DependencyProperty ThumbCornerRadiusProperty =
            DependencyProperty.Register(nameof(ThumbCornerRadius), typeof(CornerRadius), typeof(SegmentedSwitch), new PropertyMetadata(new CornerRadius(6)));

        public static readonly DependencyProperty AnimationDurationMsProperty =
            DependencyProperty.Register(nameof(AnimationDurationMs), typeof(double), typeof(SegmentedSwitch), new PropertyMetadata(200.0));

        public CornerRadius CornerRadius
        {
            get => (CornerRadius)GetValue(CornerRadiusProperty);
            set => SetValue(CornerRadiusProperty, value);
        }

        public CornerRadius ThumbCornerRadius
        {
            get => (CornerRadius)GetValue(ThumbCornerRadiusProperty);
            set => SetValue(ThumbCornerRadiusProperty, value);
        }

        public double AnimationDurationMs
        {
            get => (double)GetValue(AnimationDurationMsProperty);
            set => SetValue(AnimationDurationMsProperty, value);
        }

        private Grid? _host;
        private Border? _thumb;
        private TranslateTransform? _thumbTransform;
        private ListBoxItem? _pressedItem;

        static SegmentedSwitch()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(SegmentedSwitch), new FrameworkPropertyMetadata(typeof(SegmentedSwitch)));
        }

        public SegmentedSwitch()
        {
            SelectionMode = SelectionMode.Single;
            Loaded += (_, _) => UpdateThumbPosition(animate: false);
            SizeChanged += (_, _) => UpdateThumbPosition(animate: false);
            LostMouseCapture += (_, _) => _pressedItem = null;
        }

        protected override void OnPreviewMouseLeftButtonDown(MouseButtonEventArgs e)
        {
            var container = ItemsControl.ContainerFromElement(this, e.OriginalSource as DependencyObject) as ListBoxItem;
            if (container != null && container.IsEnabled)
            {
                // Defer selection to MouseLeftButtonUp (like RadioButton.Click) and suppress ListBox drag-selection.
                // Prevents instant FlowDirection flips from swapping items under a held cursor and rebounding selection.
                _pressedItem = container;
                CaptureMouse();
                e.Handled = true;
                return;
            }
            base.OnPreviewMouseLeftButtonDown(e);
        }

        protected override void OnPreviewMouseMove(MouseEventArgs e)
        {
            if (_pressedItem != null)
            {
                e.Handled = true;
                return;
            }
            base.OnPreviewMouseMove(e);
        }

        protected override void OnPreviewMouseLeftButtonUp(MouseButtonEventArgs e)
        {
            if (_pressedItem != null)
            {
                var target = _pressedItem;
                _pressedItem = null;
                if (IsMouseCaptured) ReleaseMouseCapture();

                var pos = e.GetPosition(target);
                bool inside = pos.X >= 0 && pos.X <= target.ActualWidth && pos.Y >= 0 && pos.Y <= target.ActualHeight;
                e.Handled = true;

                if (inside)
                {
                    int idx = ItemContainerGenerator.IndexFromContainer(target);
                    if (idx >= 0 && idx != SelectedIndex)
                    {
                        SelectedIndex = idx;
                    }
                }
                return;
            }
            base.OnPreviewMouseLeftButtonUp(e);
        }

        public override void OnApplyTemplate()
        {
            base.OnApplyTemplate();
            _host = GetTemplateChild("PART_Host") as Grid;
            _thumb = GetTemplateChild("PART_Thumb") as Border;
            _thumbTransform = GetTemplateChild("PART_ThumbTransform") as TranslateTransform;
            Dispatcher.BeginInvoke(new Action(() => UpdateThumbPosition(animate: false)), DispatcherPriority.Loaded);
        }

        protected override void OnSelectionChanged(SelectionChangedEventArgs e)
        {
            base.OnSelectionChanged(e);
            UpdateThumbPosition(animate: IsLoaded);
        }

        protected override void OnItemsChanged(System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            base.OnItemsChanged(e);
            if (IsLoaded)
                Dispatcher.BeginInvoke(new Action(() => UpdateThumbPosition(animate: false)), DispatcherPriority.Loaded);
        }

        private void UpdateThumbPosition(bool animate)
        {
            if (_host == null || _thumb == null || _thumbTransform == null) return;
            int count = Items.Count;
            if (count <= 0 || SelectedIndex < 0 || SelectedIndex >= count)
            {
                _thumb.Visibility = Visibility.Collapsed;
                return;
            }

            double hostWidth = _host.ActualWidth;
            if (hostWidth <= 0) return;

            _thumb.Visibility = Visibility.Visible;
            double itemWidth = hostWidth / count;
            _thumb.Width = itemWidth;
            double targetX = SelectedIndex * itemWidth;

            if (animate && AnimationDurationMs > 0)
            {
                var anim = new DoubleAnimation
                {
                    To = targetX,
                    Duration = TimeSpan.FromMilliseconds(AnimationDurationMs),
                    EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
                };
                _thumbTransform.BeginAnimation(TranslateTransform.XProperty, anim);
            }
            else
            {
                _thumbTransform.BeginAnimation(TranslateTransform.XProperty, null);
                _thumbTransform.X = targetX;
            }
        }
    }

    #endregion
}
