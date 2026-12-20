using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;

namespace Lumora.Wpf
{
    // =========================================================================
    // SECTION 07: Modern Focus & Keyboard Navigation Engine [OPTIONAL MODULE]
    // Circle: LumoraStyles.xaml [SECTION 07] <-> Core/07_FocusEngine.cs <-> LumoraCore.cs [SECTION 07]
    // Disable per-window via lumora:LumoraCore.EnableModernFocus="False" or ConfigureDefaults().
    // =========================================================================
    public static partial class LumoraCore
    {
        #region SECTION 07: MODERN FOCUS & NAVIGATION ENGINE

        private static readonly HashSet<Window> _modernFocusWindows = new();
        private static bool _globalModernFocusEnabled = false;

        /// <summary>
        /// Enables Modern Focus management application-wide across all current and future windows.
        /// Once invoked (typically in App.xaml.cs OnStartup), any Window opened in the application
        /// automatically gets modern focus styling and modal focus cleanup without individual calls.
        /// </summary>
        public static void EnableGlobalModernFocus(
            bool enableModernStyle = true,
            bool suppressOnModalExit = true,
            bool clearOnClickAnywhere = true)
        {
            if (_globalModernFocusEnabled) return;
            _globalModernFocusEnabled = true;

            // Hook all existing open windows
            if (Application.Current != null)
            {
                foreach (Window w in Application.Current.Windows)
                {
                    AttachModernFocus(w, enableModernStyle, suppressOnModalExit, clearOnClickAnywhere);
                }

                // Automatically hook all future windows created or opened in the application
                EventManager.RegisterClassHandler(
                    typeof(Window),
                    FrameworkElement.LoadedEvent,
                    new RoutedEventHandler((s, e) =>
                    {
                        if (s is Window win)
                        {
                            AttachModernFocus(win, enableModernStyle, suppressOnModalExit, clearOnClickAnywhere);
                        }
                    }));
            }
        }

        /// <summary>
        /// Replaces WPF's legacy Win32 dotted Tab rectangle with ModernFocusVisualStyle across all controls,
        /// suppresses focus rings on mouse clicks or when exiting modals/popups via keyboard (while keeping actual focus for Enter/Space),
        /// and automatically clears keyboard/input focus when clicking anywhere in the window (without needing to name any empty container).
        /// (Automatically invoked by AttachTitleBar, or can be called standalone).
        /// </summary>
        public static void AttachModernFocus(
            Window window,
            bool enableModernStyle = true,
            bool suppressOnModalExit = true,
            bool clearOnClickAnywhere = true)
        {
            if (window == null || !_modernFocusWindows.Add(window))
                return;

            window.Closed += (s, e) => _modernFocusWindows.Remove(window);

            bool isKeyboardNavigating = false;

            static Style? GetModernFocusStyle(FrameworkElement fe)
            {
                return (fe.TryFindResource("ModernFocusVisualStyle") as Style)
                    ?? (Application.Current?.TryFindResource("ModernFocusVisualStyle") as Style);
            }

            static bool IsInsideTextInput(DependencyObject? source)
            {
                while (source != null)
                {
                    if (source is TextBoxBase || source is PasswordBox || source is ComboBox)
                        return true;

                    source = (source is Visual || source is System.Windows.Media.Media3D.Visual3D)
                        ? VisualTreeHelper.GetParent(source) ?? LogicalTreeHelper.GetParent(source)
                        : LogicalTreeHelper.GetParent(source);
                }
                return false;
            }

            // When returning from a popup/dialog window (even if closed via Enter/Escape/Space on keyboard),
            // hide the visual focus outline while keeping actual focus on the last active control so Enter/Space still works.
            if (suppressOnModalExit)
            {
                window.Deactivated += (s, e) =>
                {
                    isKeyboardNavigating = false;
                };

                window.Activated += (s, e) =>
                {
                    isKeyboardNavigating = false;
                    if (!IsInsideTextInput(Keyboard.FocusedElement as DependencyObject))
                    {
                        if (Keyboard.FocusedElement is FrameworkElement fe && !IsExplicitlyNullFocusStyleStatic(fe))
                        {
                            fe.FocusVisualStyle = null;
                            Keyboard.ClearFocus();
                            Keyboard.Focus(fe);
                        }
                    }
                };
            }

            window.PreviewKeyDown += (s, e) =>
            {
                if (e.Key == Key.Tab || e.Key == Key.Up || e.Key == Key.Down || e.Key == Key.Left || e.Key == Key.Right)
                {
                    isKeyboardNavigating = true;

                    if (enableModernStyle && Keyboard.FocusedElement is FrameworkElement currentFe && !IsExplicitlyNullFocusStyleStatic(currentFe))
                    {
                        var style = GetModernFocusStyle(currentFe);
                        if (style != null && currentFe.FocusVisualStyle != style)
                            currentFe.FocusVisualStyle = style;
                    }
                }
                else if (e.Key == Key.Enter || e.Key == Key.Return || e.Key == Key.Escape)
                {
                    // Pressing Enter/Escape (e.g. confirming/canceling a modal or action) should not leave a Tab focus ring behind
                    isKeyboardNavigating = false;
                }
            };

            if (clearOnClickAnywhere)
            {
                window.PreviewMouseDown += (s, e) =>
                {
                    isKeyboardNavigating = false;

                    // Clicking anywhere outside an active text input clears any Tab focus visual or TextBox caret immediately
                    // without needing to name any Grid/Border/Container.
                    if (!IsInsideTextInput(e.OriginalSource as DependencyObject))
                    {
                        Keyboard.ClearFocus();
                        FocusManager.SetFocusedElement(window, null);
                    }
                };
            }

            window.PreviewGotKeyboardFocus += (s, e) =>
            {
                if (e.NewFocus is FrameworkElement fe)
                {
                    if (IsExplicitlyNullFocusStyleStatic(fe))
                        return;

                    if (isKeyboardNavigating && enableModernStyle)
                    {
                        var style = GetModernFocusStyle(fe);
                        if (style != null && fe.FocusVisualStyle != style)
                            fe.FocusVisualStyle = style;
                    }
                    else
                    {
                        // Suppress focus ring when focused via Mouse Click or Modal/Popup exit
                        fe.FocusVisualStyle = null;
                    }
                }
            };
        }

        #endregion

        static partial void TryAttachModernFocusHook(Window window, bool enableModernStyle, bool suppressOnModalExit, bool clearOnClickAnywhere)
            => AttachModernFocus(window, enableModernStyle, suppressOnModalExit, clearOnClickAnywhere);
    }

    #region SECTION 07B: MODERN FOCUS FACADE

    /// <summary>
    /// Modern Focus Facade: provides dedicated, clean invocation methods for application-wide or per-window focus management.
    /// </summary>
    public static class ModernFocus
    {
        /// <summary>
        /// Enables Modern Focus management application-wide across all current and future windows.
        /// </summary>
        /// <param name="enableModernStyle">True to replace legacy win32 dotted rectangles with rounded modern focus glow; False to keep default WPF style.</param>
        /// <param name="suppressOnModalExit">True to suppress focus outline after closing modal popups/dialogs while keeping keyboard focus active for Enter/Space.</param>
        /// <param name="clearOnClickAnywhere">True to clear focus visual and caret when clicking on empty background areas.</param>
        public static void EnableGlobal(
            bool enableModernStyle = true,
            bool suppressOnModalExit = true,
            bool clearOnClickAnywhere = true)
        {
            LumoraCore.EnableGlobalModernFocus(enableModernStyle, suppressOnModalExit, clearOnClickAnywhere);
        }

        /// <summary>
        /// Attaches Modern Focus management to a specific window.
        /// </summary>
        /// <param name="window">Target window to attach.</param>
        /// <param name="enableModernStyle">True to replace win32 dotted rectangles with rounded modern focus glow.</param>
        /// <param name="suppressOnModalExit">True to suppress focus rectangle after closing modal popups/dialogs.</param>
        /// <param name="clearOnClickAnywhere">True to clear focus visual when clicking on background areas.</param>
        public static void Attach(
            Window window,
            bool enableModernStyle = true,
            bool suppressOnModalExit = true,
            bool clearOnClickAnywhere = true)
        {
            LumoraCore.AttachModernFocus(window, enableModernStyle, suppressOnModalExit, clearOnClickAnywhere);
        }

        /// <summary>
        /// Restores keyboard focus back to a caller button upon closing a dialog or popup,
        /// while keeping the visual focus rectangle hidden until keyboard navigation is explicitly resumed.
        /// </summary>
        public static void RestoreFocus(UIElement? element)
        {
            LumoraCore.RestoreFocus(element);
        }
    }

    #endregion
}
