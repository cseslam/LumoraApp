using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using Point = System.Windows.Point;

namespace Lumora.Wpf
{
    // =========================================================================
    // SECTION 05: Modal Dialogs, Backdrop, Clamping & Resizing [OPTIONAL MODULE]
    // Circle: LumoraStyles.xaml [SECTION 05] <-> Core/05_Modals.cs (No hard coupling in LumoraCore.cs)
    // Safe to delete if you don't use <lumora:ModalDialog> or AttachModalDragger/Resizer.
    // =========================================================================
    public static partial class LumoraCore
    {
        #region SECTION 05: MODAL DIALOGS & CLAMPING

        /// <summary>
        /// Clamps a dragged dialog within the visible bounds of its parent container.
        /// Prevents the modal from ever disappearing outside the window viewport.
        /// </summary>
        public static void ClampModalPosition(FrameworkElement dialog, FrameworkElement container, TranslateTransform transform)
        {
            if (container.ActualWidth <= 0 || container.ActualHeight <= 0) return;

            // Prioritize explicit Width/Height if set, falling back to ActualWidth/ActualHeight during unmeasured passes
            double dialogWidth = !double.IsNaN(dialog.Width) && dialog.Width > 0 ? dialog.Width : dialog.ActualWidth;
            double dialogHeight = !double.IsNaN(dialog.Height) && dialog.Height > 0 ? dialog.Height : dialog.ActualHeight;
            if (double.IsNaN(dialogWidth) || dialogWidth <= 0) dialogWidth = 320;
            if (double.IsNaN(dialogHeight) || dialogHeight <= 0) dialogHeight = 200;

            double maxDeltaX = Math.Max(0, (container.ActualWidth - dialogWidth) / 2.0);
            transform.X = Math.Clamp(transform.X, -maxDeltaX, maxDeltaX);

            double maxDeltaY = (container.ActualHeight - dialogHeight) / 2.0;
            if (maxDeltaY >= 0)
                transform.Y = Math.Clamp(transform.Y, -maxDeltaY, maxDeltaY);
            else
                transform.Y = -maxDeltaY;
        }

        /// <summary>
        /// Attaches drag and viewport clamping listeners to an in-window modal dialog header.
        /// </summary>
        public static void AttachModalDragger(FrameworkElement titleBar, FrameworkElement dialog, FrameworkElement container, TranslateTransform? transform = null)
        {
            if (transform == null)
            {
                if (dialog.RenderTransform is TranslateTransform tt)
                {
                    transform = tt;
                }
                else
                {
                    transform = new TranslateTransform();
                    dialog.RenderTransform = transform;
                }
            }

            bool isDragging = false;
            Point dragStart = default;
            Point transformStart = default;

            titleBar.MouseLeftButtonDown += (s, e) =>
            {
                isDragging = true;
                dragStart = e.GetPosition(container);
                transformStart = new Point(transform.X, transform.Y);
                titleBar.CaptureMouse();
            };

            titleBar.MouseMove += (s, e) =>
            {
                if (isDragging)
                {
                    var current = e.GetPosition(container);
                    var diff = current - dragStart;
                    transform.X = transformStart.X + diff.X;
                    transform.Y = transformStart.Y + diff.Y;
                    ClampModalPosition(dialog, container, transform);
                }
            };

            void EndDrag()
            {
                if (isDragging)
                {
                    isDragging = false;
                    titleBar.ReleaseMouseCapture();
                    ClampModalPosition(dialog, container, transform);
                }
            }

            titleBar.MouseLeftButtonUp += (s, e) => EndDrag();
            titleBar.LostMouseCapture += (s, e) => EndDrag();
        }

        /// <summary>
        /// Attaches dynamic corner resizing and viewport boundary clamping to an in-window modal dialog card.
        /// </summary>
        public static void AttachModalResizer(
            Thumb resizeGrip,
            FrameworkElement dialog,
            FrameworkElement container,
            TranslateTransform transform,
            double minWidth = 300,
            double minHeight = 180)
        {
            bool isManualResized = !double.IsNaN(dialog.Width) || !double.IsNaN(dialog.Height);

            void SyncGripCursor()
            {
                bool isRtl = dialog.FlowDirection == FlowDirection.RightToLeft;
                resizeGrip.Cursor = isRtl ? Cursors.SizeNESW : Cursors.SizeNWSE;
            }

            SyncGripCursor();
            resizeGrip.MouseEnter += (s, e) => SyncGripCursor();

            resizeGrip.DragDelta += (s, e) =>
            {
                isManualResized = true;

                double newWidth = dialog.Width + e.HorizontalChange;
                if (double.IsNaN(newWidth)) newWidth = dialog.ActualWidth + e.HorizontalChange;
                if (newWidth < minWidth) newWidth = minWidth;
                if (container.ActualWidth > 0 && newWidth > container.ActualWidth) newWidth = container.ActualWidth;
                dialog.Width = newWidth;

                double newHeight = dialog.Height + e.VerticalChange;
                if (double.IsNaN(newHeight)) newHeight = dialog.ActualHeight + e.VerticalChange;
                if (newHeight < minHeight) newHeight = minHeight;
                if (container.ActualHeight > 0 && newHeight > container.ActualHeight) newHeight = container.ActualHeight;
                dialog.Height = newHeight;

                ClampModalPosition(dialog, container, transform);
            };

            container.SizeChanged += (s, e) =>
            {
                if (container.ActualWidth > 0)
                    dialog.MaxWidth = container.ActualWidth;
                if (container.ActualHeight > 0)
                    dialog.MaxHeight = container.ActualHeight;

                if (isManualResized)
                {
                    double curW = !double.IsNaN(dialog.Width) && dialog.Width > 0 ? dialog.Width : dialog.ActualWidth;
                    if (container.ActualWidth > 0 && curW > container.ActualWidth)
                        dialog.Width = Math.Max(minWidth, container.ActualWidth);

                    double curH = !double.IsNaN(dialog.Height) && dialog.Height > 0 ? dialog.Height : dialog.ActualHeight;
                    if (container.ActualHeight > 0 && curH > container.ActualHeight)
                        dialog.Height = Math.Max(minHeight, container.ActualHeight);
                }

                ClampModalPosition(dialog, container, transform);
            };

            dialog.SizeChanged += (s, e) =>
            {
                ClampModalPosition(dialog, container, transform);
            };
        }

        #endregion
    }

    #region SECTION 05 CONTROL: MODAL DIALOG

    /// <summary>
    /// Modern ready-to-use In-Window Modal Dialog control.
    /// Provides built-in backdrop overlay, styled card container, draggable header with automatic boundary clamping,
    /// close button (✕), Escape key dismiss, and seamless focus restoration.
    /// </summary>
    public class ModalDialog : ContentControl
    {
        public static readonly DependencyProperty TitleProperty =
            DependencyProperty.Register(nameof(Title), typeof(string), typeof(ModalDialog), new PropertyMetadata("Dialog"));

        public static readonly DependencyProperty IsOpenProperty =
            DependencyProperty.Register(nameof(IsOpen), typeof(bool), typeof(ModalDialog), new PropertyMetadata(false, OnIsOpenChanged));

        public static readonly DependencyProperty CardWidthProperty =
            DependencyProperty.Register(nameof(CardWidth), typeof(double), typeof(ModalDialog), new PropertyMetadata(420.0));

        public static readonly DependencyProperty CardHeightProperty =
            DependencyProperty.Register(nameof(CardHeight), typeof(double), typeof(ModalDialog), new PropertyMetadata(double.NaN));

        public static readonly DependencyProperty CloseOnEscapeProperty =
            DependencyProperty.Register(nameof(CloseOnEscape), typeof(bool), typeof(ModalDialog), new PropertyMetadata(true));

        public static readonly DependencyProperty CloseOnBackdropClickProperty =
            DependencyProperty.Register(nameof(CloseOnBackdropClick), typeof(bool), typeof(ModalDialog), new PropertyMetadata(false));

        public static readonly DependencyProperty CanResizeProperty =
            DependencyProperty.Register(nameof(CanResize), typeof(bool), typeof(ModalDialog), new PropertyMetadata(true));

        public static readonly DependencyProperty MinCardWidthProperty =
            DependencyProperty.Register(nameof(MinCardWidth), typeof(double), typeof(ModalDialog), new PropertyMetadata(300.0));

        public static readonly DependencyProperty MinCardHeightProperty =
            DependencyProperty.Register(nameof(MinCardHeight), typeof(double), typeof(ModalDialog), new PropertyMetadata(180.0));

        public string Title
        {
            get => (string)GetValue(TitleProperty);
            set => SetValue(TitleProperty, value);
        }

        public bool IsOpen
        {
            get => (bool)GetValue(IsOpenProperty);
            set => SetValue(IsOpenProperty, value);
        }

        public double CardWidth
        {
            get => (double)GetValue(CardWidthProperty);
            set => SetValue(CardWidthProperty, value);
        }

        public double CardHeight
        {
            get => (double)GetValue(CardHeightProperty);
            set => SetValue(CardHeightProperty, value);
        }

        public bool CloseOnEscape
        {
            get => (bool)GetValue(CloseOnEscapeProperty);
            set => SetValue(CloseOnEscapeProperty, value);
        }

        public bool CloseOnBackdropClick
        {
            get => (bool)GetValue(CloseOnBackdropClickProperty);
            set => SetValue(CloseOnBackdropClickProperty, value);
        }

        public bool CanResize
        {
            get => (bool)GetValue(CanResizeProperty);
            set => SetValue(CanResizeProperty, value);
        }

        public double MinCardWidth
        {
            get => (double)GetValue(MinCardWidthProperty);
            set => SetValue(MinCardWidthProperty, value);
        }

        public double MinCardHeight
        {
            get => (double)GetValue(MinCardHeightProperty);
            set => SetValue(MinCardHeightProperty, value);
        }

        public event RoutedEventHandler? Closed;
        public event RoutedEventHandler? Opened;

        private UIElement? _callerElement;
        private Border? _header;
        private Border? _card;
        private FrameworkElement? _backdrop;
        private Button? _closeBtn;
        private TranslateTransform? _transform;
        private Thumb? _resizeGrip;

        static ModalDialog()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(ModalDialog), new FrameworkPropertyMetadata(typeof(ModalDialog)));
        }

        public ModalDialog()
        {
            Visibility = Visibility.Collapsed;
        }

        public override void OnApplyTemplate()
        {
            base.OnApplyTemplate();

            _header = GetTemplateChild("PART_Header") as Border;
            _card = GetTemplateChild("PART_Card") as Border;
            _backdrop = GetTemplateChild("PART_Backdrop") as FrameworkElement;
            _closeBtn = GetTemplateChild("PART_CloseBtn") as Button;
            _transform = GetTemplateChild("PART_Transform") as TranslateTransform;
            _resizeGrip = GetTemplateChild("PART_ResizeGrip") as Thumb;

            if (_closeBtn != null)
            {
                _closeBtn.Click += (s, e) => Close();
            }

            if (_backdrop != null)
            {
                _backdrop.MouseDown += (s, e) =>
                {
                    if (CloseOnBackdropClick && e.OriginalSource == _backdrop)
                    {
                        Close();
                    }
                };
            }

            if (_header != null && _card != null && _backdrop != null && _transform != null)
            {
                LumoraCore.AttachModalDragger(_header, _card, _backdrop, _transform);
            }

            if (_resizeGrip != null && _card != null && _backdrop != null && _transform != null)
            {
                LumoraCore.AttachModalResizer(_resizeGrip, _card, _backdrop, _transform, MinCardWidth, MinCardHeight);
            }
            else if (_backdrop != null && _card != null && _transform != null)
            {
                _backdrop.SizeChanged += (s, e) =>
                {
                    if (_card == null || _backdrop == null || _transform == null) return;
                    if (_backdrop.ActualWidth <= 0 || _backdrop.ActualHeight <= 0) return;

                    double minW = MinCardWidth > 0 ? MinCardWidth : 300;
                    double minH = MinCardHeight > 0 ? MinCardHeight : 180;

                    double curW = !double.IsNaN(_card.Width) && _card.Width > 0 ? _card.Width : _card.ActualWidth;
                    if (curW > _backdrop.ActualWidth)
                    {
                        double newW = Math.Max(minW, _backdrop.ActualWidth);
                        _card.Width = newW;
                        CardWidth = newW;
                    }

                    double curH = !double.IsNaN(_card.Height) && _card.Height > 0 ? _card.Height : _card.ActualHeight;
                    if (curH > _backdrop.ActualHeight)
                    {
                        double newH = Math.Max(minH, _backdrop.ActualHeight);
                        _card.Height = newH;
                        CardHeight = newH;
                    }

                    LumoraCore.ClampModalPosition(_card, _backdrop, _transform);
                };
                _card.SizeChanged += (s, e) => LumoraCore.ClampModalPosition(_card, _backdrop, _transform);
            }
        }

        protected override void OnPropertyChanged(DependencyPropertyChangedEventArgs e)
        {
            base.OnPropertyChanged(e);
            if (e.Property == FlowDirectionProperty && _resizeGrip != null)
            {
                _resizeGrip.Cursor = FlowDirection == FlowDirection.RightToLeft ? Cursors.SizeNESW : Cursors.SizeNWSE;
            }
        }

        protected override void OnPreviewKeyDown(KeyEventArgs e)
        {
            base.OnPreviewKeyDown(e);
            if (e.Key == Key.Escape && CloseOnEscape && IsOpen)
            {
                Close();
                e.Handled = true;
            }
        }

        private static void OnIsOpenChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is ModalDialog modal)
            {
                if ((bool)e.NewValue)
                {
                    modal.Visibility = Visibility.Visible;
                    if (modal._transform != null)
                    {
                        modal._transform.X = 0;
                        modal._transform.Y = 0;
                    }

                    if (modal._card != null && modal._backdrop != null)
                    {
                        double minW = modal.MinCardWidth > 0 ? modal.MinCardWidth : 300;
                        double minH = modal.MinCardHeight > 0 ? modal.MinCardHeight : 180;

                        if (modal._backdrop.ActualWidth > 0 && !double.IsNaN(modal._card.Width) && modal._card.Width > modal._backdrop.ActualWidth)
                        {
                            modal._card.Width = Math.Max(minW, modal._backdrop.ActualWidth);
                            modal.CardWidth = modal._card.Width;
                        }
                        if (modal._backdrop.ActualHeight > 0 && !double.IsNaN(modal._card.Height) && modal._card.Height > modal._backdrop.ActualHeight)
                        {
                            modal._card.Height = Math.Max(minH, modal._backdrop.ActualHeight);
                            modal.CardHeight = modal._card.Height;
                        }

                        if (modal._transform != null)
                        {
                            LumoraCore.ClampModalPosition(modal._card, modal._backdrop, modal._transform);
                        }
                    }

                    modal.Focus();
                    modal.Opened?.Invoke(modal, new RoutedEventArgs());
                }
                else
                {
                    modal.Visibility = Visibility.Collapsed;
                    if (modal._callerElement != null)
                    {
                        LumoraCore.RestoreFocus(modal._callerElement);
                        modal._callerElement = null;
                    }
                    modal.Closed?.Invoke(modal, new RoutedEventArgs());
                }
            }
        }

        public void Show(UIElement? returnFocusTo = null)
        {
            _callerElement = returnFocusTo ?? Keyboard.FocusedElement as UIElement;
            IsOpen = true;
        }

        public void Close()
        {
            IsOpen = false;
        }
    }

    #endregion
}
