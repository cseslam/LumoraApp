using System;
using System.Windows;
using System.Windows.Controls;
using Lumora.Wpf;

namespace LumoraApp.Views
{
    public partial class SidebarView : UserControl
    {
        private FrameworkElement? _sidebarBorder;
        private bool _isSyncing;

        public event Action<string>? StatusMessage;

        public SidebarView()
        {
            InitializeComponent();
        }

        private bool IsArabic => LumoraCore.CurrentLanguage.Equals("ar", StringComparison.OrdinalIgnoreCase);

        public void AttachTargetSidebar(FrameworkElement sidebarBorder)
        {
            _sidebarBorder = sidebarBorder;
        }

        public void SyncExpandToggle()
        {
            if (_sidebarBorder == null || tglSidebarExpand == null) return;
            bool wasSyncing = _isSyncing;
            _isSyncing = true;
            tglSidebarExpand.IsChecked = SidebarHelper.GetIsExpanded(_sidebarBorder);
            _isSyncing = wasSyncing;
        }

        public void SyncControls(bool isAr)
        {
            _isSyncing = true;
            try
            {
                if (_sidebarBorder != null)
                {
                    if (tglSidebarExpand != null)
                        tglSidebarExpand.IsChecked = SidebarHelper.GetIsExpanded(_sidebarBorder);

                    if (segSidebarTip != null)
                        segSidebarTip.SelectedIndex = SidebarHelper.GetToolTipMode(_sidebarBorder) == SidebarTipMode.WithoutArrow ? 1 : 0;

                    if (segSidebarSel != null)
                        segSidebarSel.SelectedIndex = SidebarHelper.GetSelectionMode(_sidebarBorder) == SidebarSelectMode.HighlightOnly ? 1 : 0;
                }

                if (segDemoThree != null)
                {
                    int idx = Math.Clamp(App.Settings.DemoDensityMode, 0, 2);
                    segDemoThree.SelectedIndex = idx;
                    ApplyDemoDensity(idx, isAr);
                }
            }
            finally
            {
                _isSyncing = false;
            }
        }

        public void RefreshDensityMetrics(bool isAr)
        {
            ApplyDemoDensity(segDemoThree?.SelectedIndex ?? 0, isAr);
        }

        private void tglSidebarExpand_Changed(object sender, RoutedEventArgs e)
        {
            if (_isSyncing || _sidebarBorder == null || tglSidebarExpand == null) return;
            bool expand = tglSidebarExpand.IsChecked == true;
            LumoraCore.SetSidebarExpanded(_sidebarBorder, expand);
            App.Settings.IsSidebarExpanded = expand;
            App.SaveSettings();
            StatusMessage?.Invoke(IsArabic
                ? $"الحالة: الشريط الجانبي الآن [{(expand ? "مفتوح (تسميات)" : "مغلق (أيقونات)")}]."
                : $"Status: Sidebar is now [{(expand ? "Expanded" : "Collapsed")}].");
        }

        private void segSidebarTip_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (_isSyncing || _sidebarBorder == null || segSidebarTip == null || segSidebarTip.SelectedIndex < 0) return;
            var mode = segSidebarTip.SelectedIndex == 0 ? SidebarTipMode.WithArrow : SidebarTipMode.WithoutArrow;
            SidebarHelper.SetToolTipMode(_sidebarBorder, mode);
            App.Settings.SidebarToolTipMode = mode;
            App.SaveSettings();
            StatusMessage?.Invoke(IsArabic
                ? $"الحالة: نمط تلميحات الشريط الآن [{(mode == SidebarTipMode.WithArrow ? "بسهم توجيهي" : "بطاقة ناعمة بدون سهم")}]."
                : $"Status: Sidebar ToolTip style set to [{mode}].");
        }

        private void segSidebarSel_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (_isSyncing || _sidebarBorder == null || segSidebarSel == null || segSidebarSel.SelectedIndex < 0) return;
            var mode = segSidebarSel.SelectedIndex == 0 ? SidebarSelectMode.HighlightWithBar : SidebarSelectMode.HighlightOnly;
            SidebarHelper.SetSelectionMode(_sidebarBorder, mode);
            App.Settings.SidebarSelectionMode = mode;
            App.SaveSettings();
            StatusMessage?.Invoke(IsArabic
                ? $"الحالة: نمط تمييز الشريط الآن [{(mode == SidebarSelectMode.HighlightWithBar ? "شريط جانبي + تظليل" : "تظليل فقط")}]."
                : $"Status: Sidebar selection indicator set to [{mode}].");
        }

        private void segDemoThree_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (_isSyncing || segDemoThree == null || segDemoThree.SelectedIndex < 0) return;

            ApplyDemoDensity(segDemoThree.SelectedIndex, IsArabic);
            App.Settings.DemoDensityMode = segDemoThree.SelectedIndex;
            App.SaveSettings();

            if (segDemoThree.SelectedItem is ListBoxItem item)
            {
                StatusMessage?.Invoke(IsArabic
                    ? $"الحالة: تم تطبيق وضع الكثافة [{item.Content}] في بطاقات المعاينة."
                    : $"Status: Applied [{item.Content}] density mode in the preview card.");
            }
        }

        private void ApplyDemoDensity(int modeIndex, bool isAr)
        {
            if (DensityPreviewBox == null || colDensityGap1 == null || colDensityGap2 == null) return;

            Thickness boxPad;
            Thickness tilePad;
            double gap;
            double radius;
            double titleSize;
            string modeAr;
            string modeEn;
            string padLabel;

            switch (modeIndex)
            {
                case 1:
                    boxPad = new Thickness(6, 5, 6, 5);
                    tilePad = new Thickness(8, 5, 8, 5);
                    gap = 4;
                    radius = 5;
                    titleSize = 11;
                    modeAr = "مضغوط";
                    modeEn = "Compact";
                    padLabel = "8×5";
                    break;
                case 2:
                    boxPad = new Thickness(18, 16, 18, 16);
                    tilePad = new Thickness(18, 16, 18, 16);
                    gap = 18;
                    radius = 12;
                    titleSize = 13.5;
                    modeAr = "واسع";
                    modeEn = "Wide";
                    padLabel = "18×16";
                    break;
                default:
                    boxPad = new Thickness(12, 10, 12, 10);
                    tilePad = new Thickness(12, 10, 12, 10);
                    gap = 10;
                    radius = 8;
                    titleSize = 12;
                    modeAr = "تلقائي";
                    modeEn = "Auto";
                    padLabel = "12×10";
                    break;
            }

            DensityPreviewBox.Padding = boxPad;
            colDensityGap1.Width = new GridLength(gap);
            colDensityGap2.Width = new GridLength(gap);

            foreach (var tile in new[] { DensityTile1, DensityTile2, DensityTile3 })
            {
                if (tile == null) continue;
                tile.Padding = tilePad;
                tile.CornerRadius = new CornerRadius(radius);
            }

            foreach (var tb in new[] { txtDensityTitle1, txtDensityTitle2, txtDensityTitle3 })
            {
                if (tb != null) tb.FontSize = titleSize;
            }

            if (txtDensityMetrics != null)
            {
                txtDensityMetrics.Text = isAr
                    ? $"{modeAr} • الحشوة {padLabel} • التباعد {gap:0} بكسل"
                    : $"{modeEn} • Pad {padLabel}px • Gap {gap:0}px";
            }
        }
    }
}
