using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using Lumora.Wpf;
using LumoraApp.Models;

namespace LumoraApp.Views
{
    public partial class IconsView : UserControl
    {
        private IconCategory _selectedIconCategory = IconCategory.All;
        private readonly Dictionary<Button, int> _iconCopyCounters = new();
        private readonly Dictionary<IconCategory, bool> _expandedStates = new();
        private List<IconCategoryGroup> _currentGroups = new();

        public event Action<string>? StatusMessage;

        public IconsView()
        {
            InitializeComponent();
        }

        private bool IsArabic => LumoraCore.CurrentLanguage.Equals("ar", StringComparison.OrdinalIgnoreCase);

        private bool IsAutoExpandActive =>
            !string.IsNullOrWhiteSpace(txtIconSearch?.Text) || _selectedIconCategory != IconCategory.All;

        public void RefreshIconsGallery()
        {
            if (icIconGroups == null) return;

            string? query = txtIconSearch?.Text;
            if (txtIconSearchPlaceholder != null)
                txtIconSearchPlaceholder.Visibility = string.IsNullOrEmpty(query) ? Visibility.Visible : Visibility.Collapsed;
            if (BtnClearIconSearch != null)
                BtnClearIconSearch.Visibility = string.IsNullOrEmpty(query) ? Visibility.Collapsed : Visibility.Visible;

            bool isAr = IsArabic;
            bool forceExpand = IsAutoExpandActive;
            var groups = IconCatalog.BuildGroups(_selectedIconCategory, query, isAr);

            foreach (var group in groups)
            {
                group.IsExpanded = forceExpand
                    || (_expandedStates.TryGetValue(group.Category, out bool saved) ? saved : true);
            }

            _currentGroups = groups;
            icIconGroups.ItemsSource = groups;

            int visibleCount = groups.Sum(g => g.Items.Count);
            if (txtIconsVisibleCount != null)
            {
                txtIconsVisibleCount.Text = isAr
                    ? $"{visibleCount} / {IconCatalog.All.Count} أيقونة"
                    : $"{visibleCount} / {IconCatalog.All.Count} icons";
            }

            if (EmptyIconsState != null)
                EmptyIconsState.Visibility = visibleCount == 0 ? Visibility.Visible : Visibility.Collapsed;

            UpdateToggleAllButtonState();
        }

        private void UpdateToggleAllButtonState()
        {
            if (BtnToggleAllGroups == null) return;

            BtnToggleAllGroups.Visibility = _currentGroups.Count > 0 ? Visibility.Visible : Visibility.Collapsed;
            bool anyExpanded = _currentGroups.Any(g => g.IsExpanded);
            BtnToggleAllGroups.Tag = anyExpanded ? "Collapse" : "Expand";
            BtnToggleAllGroups.SetResourceReference(ContentProperty, anyExpanded ? "app_IconsCollapseAll" : "app_IconsExpandAll");
        }

        private void IconGroupHeader_Click(object sender, RoutedEventArgs e)
        {
            if (sender is ToggleButton tb && tb.DataContext is IconCategoryGroup group)
            {
                if (!IsAutoExpandActive)
                    _expandedStates[group.Category] = group.IsExpanded;

                UpdateToggleAllButtonState();
            }
        }

        private void BtnToggleAllGroups_Click(object sender, RoutedEventArgs e)
        {
            if (_currentGroups.Count == 0) return;

            bool targetExpanded = !_currentGroups.Any(g => g.IsExpanded);
            bool savePreference = !IsAutoExpandActive;

            foreach (var group in _currentGroups)
            {
                group.IsExpanded = targetExpanded;
                if (savePreference)
                    _expandedStates[group.Category] = targetExpanded;
            }

            UpdateToggleAllButtonState();

            StatusMessage?.Invoke(IsArabic
                ? (targetExpanded ? "الحالة: تم فتح جميع فئات الأيقونات." : "الحالة: تم طي جميع فئات الأيقونات.")
                : (targetExpanded ? "Status: Expanded all icon categories." : "Status: Collapsed all icon categories."));
        }

        private void TxtIconSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            RefreshIconsGallery();
        }

        private void BtnClearIconSearch_Click(object sender, RoutedEventArgs e)
        {
            if (txtIconSearch == null) return;
            txtIconSearch.Clear();
            txtIconSearch.Focus();
        }

        private void IconCatChip_Checked(object sender, RoutedEventArgs e)
        {
            if (sender is RadioButton rb && rb.Tag is string tag
                && Enum.TryParse<IconCategory>(tag, out var cat))
            {
                _selectedIconCategory = cat;
                RefreshIconsGallery();
            }
        }

        private void BtnCopyIconData_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.DataContext is IconDisplayItem item)
                CopyIconToClipboardAsync(btn, item.PathData, item.CopyDataLabel, item.Title);
        }

        private void BtnCopyIconXaml_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.DataContext is IconDisplayItem item)
                CopyIconToClipboardAsync(btn, item.BuildReadyXaml(), item.CopyXamlLabel, item.Title);
        }

        private async void CopyIconToClipboardAsync(Button btn, string clipboardText, string restoreLabel, string iconTitle)
        {
            if (!App.TryCopyText(clipboardText))
            {
                StatusMessage?.Invoke(IsArabic
                    ? "الحالة: تعذر الوصول إلى الحافظة حاليًا."
                    : "Status: Could not access clipboard right now.");
                return;
            }

            StatusMessage?.Invoke(IsArabic
                ? $"الحالة: تم نسخ [{iconTitle}] إلى الحافظة."
                : $"Status: Copied [{iconTitle}] to clipboard.");

            int nextTicket = _iconCopyCounters.TryGetValue(btn, out int prev) ? prev + 1 : 1;
            _iconCopyCounters[btn] = nextTicket;

            btn.Tag = TryFindResource("Icon_Check");
            btn.Content = IsArabic ? "تم!" : "Copied!";

            await System.Threading.Tasks.Task.Delay(1400);

            if (_iconCopyCounters.TryGetValue(btn, out int current) && current == nextTicket)
            {
                btn.Tag = TryFindResource("Icon_Copy");
                btn.Content = restoreLabel;
            }
        }
    }
}
