using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using Lumora.Wpf;

namespace LumoraApp.Views
{
    public partial class AboutView : UserControl
    {
        private int _copyAttrCounter;

        public const string AttributionNoticeText =
            "LumoraWpf — Copyright (c) 2026 Eslam Abdelaziz Elsayed Abdallah (Lumora) | MIT License | https://github.com/cseslam";

        public event Action<string>? StatusMessage;
        public event Action? ViewLicenseRequested;

        public AboutView()
        {
            InitializeComponent();
        }

        private bool IsArabic => LumoraCore.CurrentLanguage.Equals("ar", StringComparison.OrdinalIgnoreCase);

        private void OpenExternalLink_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is string url && !string.IsNullOrWhiteSpace(url))
            {
                try
                {
                    Process.Start(new ProcessStartInfo
                    {
                        FileName = url,
                        UseShellExecute = true
                    });
                    StatusMessage?.Invoke(IsArabic
                        ? $"الحالة: تم فتح الرابط [{url}]."
                        : $"Status: Opened [{url}].");
                }
                catch
                {
                    StatusMessage?.Invoke(IsArabic
                        ? $"الحالة: تعذّر فتح الرابط [{url}]."
                        : $"Status: Could not launch [{url}].");
                }
            }
        }

        private void BtnViewLicense_Click(object sender, RoutedEventArgs e)
        {
            ViewLicenseRequested?.Invoke();
        }

        private async void BtnCopyAttribution_Click(object sender, RoutedEventArgs e)
        {
            if (!App.TryCopyText(AttributionNoticeText))
            {
                StatusMessage?.Invoke(IsArabic
                    ? "الحالة: تعذر الوصول إلى الحافظة حاليًا."
                    : "Status: Could not access clipboard right now.");
                return;
            }

            StatusMessage?.Invoke(IsArabic
                ? "الحالة: تم نسخ إشعار الإسناد إلى الحافظة."
                : "Status: Copied attribution notice to clipboard.");

            _copyAttrCounter++;
            int ticket = _copyAttrCounter;

            BtnCopyAttribution.Tag = TryFindResource("Icon_Check");
            BtnCopyAttribution.Content = IsArabic ? "تم النسخ!" : "Copied!";

            await System.Threading.Tasks.Task.Delay(1800);

            if (_copyAttrCounter == ticket)
            {
                BtnCopyAttribution.Tag = TryFindResource("Icon_Copy");
                BtnCopyAttribution.Content = TryFindResource("app_InfoBtnCopyAttr")?.ToString()
                    ?? (IsArabic ? "نسخ إشعار الإسناد" : "Copy Attribution");
            }
        }
    }
}
