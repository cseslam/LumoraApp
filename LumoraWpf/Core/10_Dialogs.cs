using System;
using System.Collections.Generic;
using System.Windows;

namespace Lumora.Wpf
{
    // =========================================================================
    // SECTION 10: Standalone Windows & Dialog Helpers [OPTIONAL MODULE]
    // Circle: LumoraWpf/Windows/MsgBox.xaml + ReportWindow.xaml <-> Core/10_Dialogs.cs
    // Note: No dedicated section in LumoraStyles.xaml (dialogs have their own Window XAML
    //       and reuse Section 02 localization strings & Section 06 button styles).
    // Safe to delete if you don't use LumoraCore.ShowMsgBox / ShowReport or Windows/.
    // =========================================================================
    public static partial class LumoraCore
    {
        #region SECTION 10: STANDALONE WINDOWS

        /// <summary>
        /// Shows the modern custom Lumora MsgBox dialog.
        /// </summary>
        public static MessageBoxResult ShowMsgBox(string message, string caption = "Message", MessageBoxButton button = MessageBoxButton.OK, MessageBoxImage icon = MessageBoxImage.None, Window? owner = null)
        {
            return Windows.MsgBox.Show(message, caption, button, icon, owner: owner);
        }

        /// <summary>
        /// Shows the modern ReportWindow dialog using a pre-built <see cref="Windows.LumoraReportData"/> object.
        /// </summary>
        public static void ShowReport(Windows.LumoraReportData reportData, Window? owner = null)
        {
            if (reportData == null) return;
            Windows.ReportWindow.ShowReport(owner, reportData);
        }

        /// <summary>
        /// Shows the modern ReportWindow dialog directly from parameters (auto-calculates omitted summary counts from <paramref name="items"/>).
        /// </summary>
        public static void ShowReport(
            IEnumerable<Windows.LumoraReportItem> items,
            string title = "",
            IEnumerable<Windows.LumoraOperationTag>? operations = null,
            int? successCount = null,
            int? failCount = null,
            int? skipCount = null,
            string? outputFolder = null,
            string? outputFolderLabel = null,
            string? outputFolderToolTip = null,
            Window? owner = null)
        {
            var itemList = items != null
                ? new List<Windows.LumoraReportItem>(items)
                : new List<Windows.LumoraReportItem>();

            int autoSuccess = 0, autoFail = 0, autoSkip = 0;
            if (!successCount.HasValue || !failCount.HasValue || !skipCount.HasValue)
            {
                foreach (var item in itemList)
                {
                    if (item.IsSkipped) autoSkip++;
                    else if (item.IsSuccess) autoSuccess++;
                    else autoFail++;
                }
            }

            var data = new Windows.LumoraReportData
            {
                Title = title,
                Items = itemList,
                Operations = operations != null ? new List<Windows.LumoraOperationTag>(operations) : null,
                SuccessCount = successCount ?? autoSuccess,
                FailCount = failCount ?? autoFail,
                SkipCount = skipCount ?? autoSkip,
                OutputFolder = outputFolder,
                OutputFolderLabel = outputFolderLabel,
                OutputFolderToolTip = outputFolderToolTip
            };

            Windows.ReportWindow.ShowReport(owner, data);
        }

        #endregion
    }
}
