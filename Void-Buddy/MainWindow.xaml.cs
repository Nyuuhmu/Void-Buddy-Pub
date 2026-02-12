using System.Globalization;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using Void_Buddy.Internals;

namespace Void_Buddy {

    public partial class MainWindow : Window {

        private NotifyIcon _NotifyIcon { get; set; }

        private Main Main { get; set; }

        public bool SessionInitialized { get; set; } = false;

        // ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        // ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        public MainWindow() {
            CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

            // Initialize Main
            Main = Main.Instance;

            // Initialize Window Components
            InitializeComponent();
            Style = (Style)FindResource(typeof(Window)); // sets global font, defined in App.xaml (potentially unused)

            string? version = Assembly.GetExecutingAssembly().GetName().Version.ToString();

            if (string.IsNullOrEmpty(version)) {
                lbl_version.Content = "Alpha";
            } else { lbl_version.Content = $"Version {version}"; }

            // Setup other general Fluff
            InitializeNotifyIcon();

            SettingsTabControl.SelectedItem = tab_defaultsettings;
        }

        // ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        // ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        private void InitializeNotifyIcon() {
            _NotifyIcon = new NotifyIcon();
            _NotifyIcon.Icon = new Icon(@"AppIcon.ico");
            _NotifyIcon.Text = $"Void Buddy";
            _NotifyIcon.Visible = true;

            _NotifyIcon.DoubleClick += delegate (object? sender, EventArgs args) {
                Show();
                WindowState = WindowState.Normal;
            };

            _NotifyIcon.ContextMenuStrip = new System.Windows.Forms.ContextMenuStrip();
            _NotifyIcon.ContextMenuStrip.Items.Add($"Exit", null, TaskBar_Exit);
        }

        private void TaskBar_Exit(object sender, EventArgs e) {
            System.Windows.Application.Current.Shutdown();
        }

        // ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        // ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        /// <summary>
        /// Fully shutdown the Application if the Main Window gets closed.
        /// </summary>
        protected override void OnClosed(EventArgs e) {
            Logger.DebugMessage($"Shutting down!", Logger.MessageTypes.Warning);

            // Close all open Windows
            foreach (Window w in App.Current.Windows) {
                w.Close();
            }

            base.OnClosed(e);
            Environment.Exit(0); //System.Windows.Application.Current.Shutdown();
        }

        // ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        // ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        // Toggle Buttons

        /// <summary>
        /// Handles a click onto the Window Lock Toggle Button, sets the value and initiates a call to the Overlay Manager.
        /// </summary>
        private void HandleToggleButtonClick_WindowLock(object sender, RoutedEventArgs e) {
            WindowLockToggleButton.IsChecked = OverlayManager.Instance.WindowLock;
            OverlayManager.Instance.ToggleWindowLock();
        }

        /// <summary>
        /// Handles a click onto any Toggle Button attached to the Overlays, calls to open the Overlay and saves its state.
        /// </summary>
        private void HandleToggleButtonClick(object sender, RoutedEventArgs e) {
            if (sender is not ToggleButton toggleButton) return;

            bool isChecked = toggleButton.IsChecked ?? false;

            switch (toggleButton.Name) {
                case nameof(tgl_scaninformation): {
                        OpenOrCloseOverlayOfType(OverlayManager.OverlayTypes.ScanInformation, isChecked);
                        Main.SetSettingsProperty(() => Main.Settings.SCANINFO_OPEN, isChecked);
                    }
                    break;

                case nameof(tgl_systemscanlog): {
                        OpenOrCloseOverlayOfType(OverlayManager.OverlayTypes.SystemScanLog, isChecked);
                        Main.SetSettingsProperty(() => Main.Settings.SCANLOG_OPEN, isChecked);
                    }
                    break;

                default: break;

            }
        }

        // ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        // ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        // Settings Buttons

        /// <summary>
        /// Handles a click onto the Name of an Overlay, displays its Settings Tab.
        /// </summary>
        private void HandleSettingsButtonClick(object sender, RoutedEventArgs e) {
            if (sender is not System.Windows.Controls.Button button) return;

            switch (button.Name) {
                case nameof(btn_scaninformationsettings): { SettingsTabControl.SelectedItem = tab_scaninformationsettings; } break;
                case nameof(btn_systemscanlogsettings): { SettingsTabControl.SelectedItem = tab_systemscanlogsettings; } break;
            }
        }

        /// <summary>
        /// Handles a click onto the main Namecard, displays the base Settings Tab.
        /// </summary>
        private void HandleSettingsButtonClick_Logo(object sender, RoutedEventArgs e) {
            SettingsTabControl.SelectedItem = tab_defaultsettings;
        }

        // ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        // ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        private void OpenOrCloseOverlayOfType(OverlayManager.OverlayTypes _type, bool _open) {
            if (_open) {
                if (OverlayManager.Instance.FindOverlay(_type) != null) OverlayManager.Instance.CloseOverlay(_type); // Close all open Overlays of this type first (for safety)
                OverlayManager.Instance.OpenOverlay(_type);
            } else { OverlayManager.Instance.CloseOverlay(_type); }
        }

        // ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        // ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

    }
}