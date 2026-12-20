using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace Lumora.Wpf.Windows
{
    public partial class MsgBox : Window
    {
        public MessageBoxResult Result { get; private set; } = MessageBoxResult.None;

        public MsgBox(string message, string title, MessageBoxButton buttons = MessageBoxButton.OK, MessageBoxImage image = MessageBoxImage.None, MessageBoxResult defaultResult = MessageBoxResult.None)
        {
            InitializeComponent();

            TxtTitle.Text = string.IsNullOrWhiteSpace(title) ? GetLocalizedString("str_Message", "Message") : title;
            TxtMessage.Text = message;

            SetupIconAndSound(image);
            SetupButtons(buttons, defaultResult);
        }

        private void SetupIconAndSound(MessageBoxImage image)
        {
            switch (image)
            {
                case MessageBoxImage.Error:
                    IconPath.Data = Geometry.Parse("M12,2C6.48,2 2,6.48 2,12C2,17.52 6.48,22 12,22C17.52,22 22,17.52 22,12C22,6.48 17.52,2 12,2M13,17H11V15H13V17M13,13H11V7H13V13Z");
                    IconPath.Fill = new SolidColorBrush(Color.FromRgb(229, 57, 53)); // Red
                    System.Media.SystemSounds.Hand.Play();
                    break;

                case MessageBoxImage.Warning:
                    IconPath.Data = Geometry.Parse("M12,2L1,21H23M12,6L19.53,19H4.47M11,10V14H13V10M11,16V18H13V16");
                    IconPath.Fill = new SolidColorBrush(Color.FromRgb(255, 179, 0)); // Amber
                    System.Media.SystemSounds.Exclamation.Play();
                    break;

                case MessageBoxImage.Information:
                    IconPath.Data = Geometry.Parse("M11,9H13V7H11M12,20C7.59,20 4,16.41 4,12C4,7.59 7.59,4 12,4C16.41,4 20,7.59 20,12C20,16.41 16.41,20 12,20M12,2A10,10 0 0,0 2,12A10,10 0 0,0 12,22A10,10 0 0,0 22,12A10,10 0 0,0 12,2M11,17H13V11H11V17Z");
                    IconPath.Fill = new SolidColorBrush(Color.FromRgb(30, 136, 229)); // Blue
                    System.Media.SystemSounds.Asterisk.Play();
                    break;

                case MessageBoxImage.Question:
                    IconPath.Data = Geometry.Parse("M11,18H13V16H11V18M12,2A10,10 0 0,0 2,12A10,10 0 0,0 12,22A10,10 0 0,0 22,12A10,10 0 0,0 12,2M12,20C7.59,20 4,16.41 4,12C4,7.59 7.59,4 12,4C16.41,4 20,7.59 20,12C20,16.41 16.41,20 12,20M12,6A4,4 0 0,0 8,10H10A2,2 0 0,1 12,8A2,2 0 0,1 14,10C14,12 11,11.75 11,15H13C13,12.75 16,12.5 16,10A4,4 0 0,0 12,6Z");
                    IconPath.Fill = new SolidColorBrush(Color.FromRgb(30, 136, 229)); // Blue
                    System.Media.SystemSounds.Question.Play();
                    break;

                default:
                    IconPath.Visibility = Visibility.Collapsed;
                    break;
            }
        }

        private void SetupButtons(MessageBoxButton buttons, MessageBoxResult defaultResult)
        {
            switch (buttons)
            {
                case MessageBoxButton.OK:
                    AddButton(GetLocalizedString("str_MsgOK", "OK"), MessageBoxResult.OK, true, true);
                    break;

                case MessageBoxButton.OKCancel:
                    AddButton(GetLocalizedString("str_MsgOK", "OK"), MessageBoxResult.OK, defaultResult == MessageBoxResult.OK, false);
                    AddButton(GetLocalizedString("str_MsgCancel", "Cancel"), MessageBoxResult.Cancel, defaultResult == MessageBoxResult.Cancel, true);
                    break;

                case MessageBoxButton.YesNo:
                    AddButton(GetLocalizedString("str_MsgYes", "Yes"), MessageBoxResult.Yes, defaultResult == MessageBoxResult.Yes, false);
                    AddButton(GetLocalizedString("str_MsgNo", "No"), MessageBoxResult.No, defaultResult == MessageBoxResult.No, true);
                    break;

                case MessageBoxButton.YesNoCancel:
                    AddButton(GetLocalizedString("str_MsgYes", "Yes"), MessageBoxResult.Yes, defaultResult == MessageBoxResult.Yes, false);
                    AddButton(GetLocalizedString("str_MsgNo", "No"), MessageBoxResult.No, defaultResult == MessageBoxResult.No, false);
                    AddButton(GetLocalizedString("str_MsgCancel", "Cancel"), MessageBoxResult.Cancel, defaultResult == MessageBoxResult.Cancel, true);
                    break;
            }
        }

        private string GetLocalizedString(string key, string fallback)
        {
            return Application.Current.TryFindResource(key)?.ToString() ?? fallback;
        }

        private void AddButton(string text, MessageBoxResult result, bool isDefault, bool isCancel)
        {
            var btn = new Button
            {
                Content = text,
                MinWidth = 76,
                Margin = new Thickness(8, 0, 0, 0),
                Padding = new Thickness(14, 5, 14, 5),
                IsDefault = isDefault,
                IsCancel = isCancel,
                Cursor = Cursors.Hand,
                FontWeight = FontWeights.SemiBold
            };

            if (isDefault)
            {
                btn.Background = (Brush)Application.Current.TryFindResource("AccentBrush") ?? Brushes.DodgerBlue;
                btn.Foreground = Brushes.White;
                btn.BorderThickness = new Thickness(0);
            }
            else
            {
                btn.Background = (Brush)Application.Current.TryFindResource("CardBackground") ?? Brushes.Transparent;
                btn.Foreground = (Brush)Application.Current.TryFindResource("TextPrimary") ?? Brushes.White;
                btn.BorderThickness = new Thickness(1);
                btn.BorderBrush = (Brush)Application.Current.TryFindResource("BorderColor") ?? Brushes.Gray;
            }

            // Create template for rounded borders
            var template = new ControlTemplate(typeof(Button));
            var border = new FrameworkElementFactory(typeof(Border));
            border.SetValue(Border.CornerRadiusProperty, new CornerRadius(6));
            border.SetValue(Border.BackgroundProperty, new TemplateBindingExtension(Button.BackgroundProperty));
            border.SetValue(Border.BorderBrushProperty, new TemplateBindingExtension(Button.BorderBrushProperty));
            border.SetValue(Border.BorderThicknessProperty, new TemplateBindingExtension(Button.BorderThicknessProperty));

            var presenter = new FrameworkElementFactory(typeof(ContentPresenter));
            presenter.SetValue(ContentPresenter.HorizontalAlignmentProperty, HorizontalAlignment.Center);
            presenter.SetValue(ContentPresenter.VerticalAlignmentProperty, VerticalAlignment.Center);
            presenter.SetValue(ContentPresenter.MarginProperty, new TemplateBindingExtension(Button.PaddingProperty));

            border.AppendChild(presenter);
            template.VisualTree = border;
            btn.Template = template;

            btn.Click += (s, e) =>
            {
                Result = result;
                DialogResult = (result == MessageBoxResult.OK || result == MessageBoxResult.Yes);
                Close();
            };

            BtnPanel.Children.Add(btn);
        }

        public static MessageBoxResult Show(string message, string caption = "", MessageBoxButton buttons = MessageBoxButton.OK, MessageBoxImage icon = MessageBoxImage.None, MessageBoxResult defaultResult = MessageBoxResult.None, Window? owner = null)
        {
            var msgBox = new MsgBox(message, caption, buttons, icon, defaultResult);
            if (owner != null)
            {
                msgBox.Owner = owner;
                msgBox.WindowStartupLocation = WindowStartupLocation.CenterOwner;
            }
            else if (Application.Current.MainWindow != null && Application.Current.MainWindow.IsVisible)
            {
                msgBox.Owner = Application.Current.MainWindow;
                msgBox.WindowStartupLocation = WindowStartupLocation.CenterOwner;
            }
            else
            {
                msgBox.WindowStartupLocation = WindowStartupLocation.CenterScreen;
            }

            msgBox.ShowDialog();
            return msgBox.Result;
        }

        private void TitleBar_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed)
                DragMove();
        }
    }
}
