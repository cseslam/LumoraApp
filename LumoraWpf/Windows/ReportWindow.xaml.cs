using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace Lumora.Wpf.Windows
{
    public class LumoraReportItem
    {
        public string? FileName { get; set; }
        public string? Message { get; set; }
        public bool IsSuccess { get; set; }
        public bool IsSkipped { get; set; }

        public string? DisplayMessage => Message;

        public string IconData => IsSkipped
            ? "M 10 2 A 8 8 0 1 0 10 18 A 8 8 0 1 0 10 2 M 10 6 L 10 10 M 10 13 L 10.01 13" // Warning / Skipped
            : "M 10 2 A 8 8 0 1 0 10 18 A 8 8 0 1 0 10 2"; // Clean solid bullet dot (matching XLUnlocker)

        public Brush IconColor => IsSkipped
            ? new SolidColorBrush(Color.FromRgb(255, 185, 0)) // Amber
            : IsSuccess
                ? new SolidColorBrush(Color.FromRgb(16, 124, 65)) // Green
                : new SolidColorBrush(Color.FromRgb(216, 59, 1)); // Red

        public Brush MessageColor => IsSkipped
            ? new SolidColorBrush(Color.FromRgb(230, 150, 0)) // Amber
            : IsSuccess
                ? new SolidColorBrush(Color.FromRgb(16, 124, 65)) // Green
                : new SolidColorBrush(Color.FromRgb(216, 59, 1)); // Red
    }

    public class LumoraOperationTag
    {
        public string Title { get; set; } = "";
        public bool IsSubOption { get; set; }
    }

    public class LumoraReportData
    {
        public string Title { get; set; } = "";
        public int SuccessCount { get; set; }
        public int FailCount { get; set; }
        public int SkipCount { get; set; }
        public string? OutputFolder { get; set; }
        public string? OutputFolderLabel { get; set; }
        public string? OutputFolderToolTip { get; set; }
        public List<LumoraOperationTag>? Operations { get; set; }
        public List<LumoraReportItem>? Items { get; set; }
    }

    public partial class ReportWindow : Window
    {
        private string? _outputFolder;

        public ReportWindow()
        {
            InitializeComponent();
        }

        public void LoadReport(LumoraReportData data)
        {
            if (data == null) return;

            if (!string.IsNullOrWhiteSpace(data.Title))
                TxtTitle.Text = data.Title;
            UpdateSummaryText(data);

            _outputFolder = data.OutputFolder;
            LvReport.ItemsSource = data.Items;

            if (data.Operations != null && data.Operations.Count > 0)
            {
                IcOperations.Items.Clear();
                foreach (var tag in data.Operations)
                {
                    var border = new Border
                    {
                        Background = Brushes.Transparent,
                        BorderThickness = new Thickness(1),
                        CornerRadius = new CornerRadius(10),
                        Padding = new Thickness(8, 3, 8, 3),
                        Margin = new Thickness(0, 0, 6, 4)
                    };

                    var tb = new TextBlock
                    {
                        FontSize = 11.5,
                        FontWeight = FontWeights.SemiBold,
                        Text = tag.Title
                    };

                    if (tag.IsSubOption)
                    {
                        var purple = new SolidColorBrush(Color.FromRgb(155, 89, 182));
                        border.BorderBrush = purple;
                        tb.Foreground = purple;
                    }
                    else
                    {
                        border.SetResourceReference(Border.BorderBrushProperty, "AccentBrush");
                        tb.SetResourceReference(TextBlock.ForegroundProperty, "AccentBrush");
                    }

                    border.Child = tb;
                    IcOperations.Items.Add(border);
                }
            }
            else
            {
                IcOperations.Visibility = Visibility.Collapsed;
            }

            if (!string.IsNullOrWhiteSpace(data.OutputFolderLabel))
                TxtOpenFolder.Text = data.OutputFolderLabel;

            if (string.IsNullOrWhiteSpace(_outputFolder) || !Directory.Exists(_outputFolder))
            {
                BtnOpenFolder.Visibility = Visibility.Collapsed;
            }
            else
            {
                string folderName = Path.GetFileName(_outputFolder.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar));
                BtnOpenFolder.ToolTip = !string.IsNullOrWhiteSpace(data.OutputFolderToolTip)
                    ? data.OutputFolderToolTip
                    : $"Open: {folderName}";
            }
        }

        private void UpdateSummaryText(LumoraReportData data)
        {
            string lblSuccess = LumoraCore.GetString("str_ReportSuccess", "Success");
            string lblFailed = LumoraCore.GetString("str_ReportFailed", "Failed");
            string lblSkipped = LumoraCore.GetString("str_ReportSkipped", "Skipped");

            TxtSuccessSummary.Text = $"{lblSuccess}: {data.SuccessCount}";
            TxtFailSummary.Text = $"{lblFailed}: {data.FailCount}";

            if (data.SkipCount > 0)
            {
                TxtSkipSummary.Text = $"{lblSkipped}: {data.SkipCount}";
                SkipSummaryGroup.Visibility = Visibility.Visible;
            }
            else
            {
                SkipSummaryGroup.Visibility = Visibility.Collapsed;
            }
        }

        private void TitleBar_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed)
                DragMove();
        }

        private void Window_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Escape)
            {
                Close();
                e.Handled = true;
            }
        }

        private void BtnClose_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void BtnOpenFolder_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_outputFolder)) return;

            if (Directory.Exists(_outputFolder))
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = _outputFolder,
                    UseShellExecute = true
                });
            }
            else
            {
                MsgBox.Show(
                    LumoraCore.GetString("str_ReportFolderMissing", "The specified folder does not exist."),
                    LumoraCore.GetString("str_Error", "Error"),
                    MessageBoxButton.OK,
                    MessageBoxImage.Error,
                    owner: this);
            }
        }

        public static void ShowReport(Window? owner, LumoraReportData reportData)
        {
            var win = new ReportWindow();
            if (owner != null)
            {
                win.Owner = owner;
                win.WindowStartupLocation = WindowStartupLocation.CenterOwner;
            }
            else if (Application.Current.MainWindow != null && Application.Current.MainWindow.IsVisible)
            {
                win.Owner = Application.Current.MainWindow;
                win.WindowStartupLocation = WindowStartupLocation.CenterOwner;
            }
            else
            {
                win.WindowStartupLocation = WindowStartupLocation.CenterScreen;
            }

            win.LoadReport(reportData);
            win.ShowDialog();
        }
    }
}
