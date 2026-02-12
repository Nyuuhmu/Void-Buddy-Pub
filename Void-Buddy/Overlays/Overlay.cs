using System.ComponentModel;
using System.Linq.Expressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using Void_Buddy.Internals;
using Label = System.Windows.Controls.Label;

namespace Void_Buddy.Overlays {

    public class Overlay : Window {

        protected Label DragLabel { get; set; } = new Label();

        protected virtual Expression<Func<int>>? WindowXPositionProperty => null;
        protected virtual Expression<Func<int>>? WindowYPositionProperty => null;

        protected SolidColorBrush WhiteBrush { get; } = new SolidColorBrush(Colors.WhiteSmoke);
        protected SolidColorBrush GreyBrush { get; } = new BrushConverter().ConvertFrom(Main.Settings.GENERAL_COLOR_INACTIVE) as SolidColorBrush;
        protected SolidColorBrush AccentBrush { get; } = new BrushConverter().ConvertFrom(Main.Settings.GENERAL_COLOR_ACCENT) as SolidColorBrush;

        // ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        // ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        /// <summary>
        /// Initializes everything general that the Overlay Window additionally needs.
        /// </summary>
        protected void Initialize(string _labelContent = "") {
            Closing += OnClosing;
            OverlayManager.Instance.WindowsLocked += OnWindowsLocked;
            OverlayManager.Instance.WindowsUnlocked += OnWindowsUnlocked;

            DragLabel = new Label {
                Name = "DragLabel",
                Background = new BrushConverter().ConvertFrom(Main.Settings.GENERAL_COLOR_DRAG) as SolidColorBrush,
                Opacity = 0.75,
                Visibility = Visibility.Hidden,
                Content = _labelContent,
                Foreground = new BrushConverter().ConvertFrom("#FFFFFF") as SolidColorBrush,
                FontSize = 20,
                HorizontalContentAlignment = System.Windows.HorizontalAlignment.Center,
                VerticalContentAlignment = VerticalAlignment.Center,
            };

            DragLabel.MouseLeftButtonDown += Drag;

            var grid = this.Content as Grid;

            if (grid != null) {
                grid.Children.Add(DragLabel);
                Grid.SetColumn(DragLabel, 999);
                Grid.SetColumnSpan(DragLabel, 999);
                Grid.SetZIndex(DragLabel, 9999999);
            }
        }

        public virtual void OnClosing(object sender, CancelEventArgs e) {
            Closing -= OnClosing;
            OverlayManager.Instance.WindowsLocked -= OnWindowsLocked;
            OverlayManager.Instance.WindowsUnlocked -= OnWindowsUnlocked;
        }

        // ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        // ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        /// <summary>
        /// Locks the Window, makes it immovable.
        /// </summary>
        protected void OnWindowsLocked() {
            DragLabel.Visibility = Visibility.Hidden;

            this.IsHitTestVisible = false;
            DragLabel.IsHitTestVisible = false;

            Helpers.DisableHitTesting(this);

            if (WindowXPositionProperty != null) Main.SetSettingsProperty(WindowXPositionProperty, (int)this.Left);
            if (WindowYPositionProperty != null) Main.SetSettingsProperty(WindowYPositionProperty, (int)this.Top);
        }

        /// <summary>
        /// Unlocks the Window, makes it movable.
        /// </summary>
        protected void OnWindowsUnlocked() {
            DragLabel.Visibility = Visibility.Visible;

            this.IsHitTestVisible = true;
            DragLabel.IsHitTestVisible = true;

            Helpers.EnableHitTesting(this);
        }

        /// <summary>
        /// Window Drag Functionality.
        /// </summary>
        protected void Drag(object sender, MouseButtonEventArgs e) {
            DragMove();
        }

        // ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        // ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        // Canvas

        /// <summary>
        /// Fades in the Content Control by increasing the Opacity over Time.
        /// </summary>
        protected void Canvas_FadeInAnimation(Canvas _canvas) {
            Dispatcher.Invoke(() => {
                var fade = new DoubleAnimation {
                    From = _canvas.Opacity,
                    To = 1.0,
                    Duration = TimeSpan.FromSeconds(0.15)
                };

                _canvas.BeginAnimation(UIElement.OpacityProperty, fade);
            });
        }

        /// <summary>
        /// Fades out the Content Control by lowering the Opacity over Time.
        /// </summary>
        protected void Canvas_FadeOutAnimation(Canvas _canvas) {
            Dispatcher.Invoke(() => {
                var fade = new DoubleAnimation {
                    From = 1.0,
                    To = 0.0,
                    Duration = TimeSpan.FromSeconds(0.5)
                };

                _canvas.BeginAnimation(UIElement.OpacityProperty, fade);
            });
        }

        // ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        // ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        // Labels

        protected async void Label_SetTextWithAnimation(Label _label, string _content, int _delay = -1) {
            _label.Content = string.Empty;

            if (_delay == -1) {
                _delay = Main.Random.Next(10, 30);
            }

            foreach (char c in _content) {
                _label.Content += c.ToString();
                await Task.Delay(_delay);
            }
        }


    }
}

