using System.Windows;
using Void_Buddy.Overlays;
using Void_Buddy.Overlays.Visual;

namespace Void_Buddy.Internals {

    public class OverlayManager {

        private static OverlayManager _Instance;
        private static readonly object _Lock = new object();

        public static OverlayManager Instance {
            get {
                lock (_Lock) {
                    if (_Instance == null) { _Instance = new OverlayManager(); }
                    return _Instance;
                }
            }
        }

        // ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        // ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        public bool WindowLock { get; private set; } = true;

        public event Action? WindowsLocked;
        public event Action? WindowsUnlocked;

        public enum OverlayTypes { Default, ScanInformation, SystemScanLog }

        public ScanInformation? Overlay_ScanInformation { get; private set; }
        public SystemScanLog? Overlay_SystemScanLog { get; private set; }

        // ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        // ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        /// <summary>
        /// Opens a new Window of the given OverlayType and sets an identifiable Title.
        /// </summary>
        public void OpenOverlay(OverlayTypes _type) {
            Window window;
            string overlayTitle = overlayTitle = $"VB_{Enum.GetName(typeof(OverlayTypes), _type)}";

            int x = -1;
            int y = -1;

            switch (_type) {
                case OverlayTypes.ScanInformation: {
                        window = new ScanInformation();

                        x = Main.Settings.SCANINFO_WINDOW_XPOSITION;
                        y = Main.Settings.SCANINFO_WINDOW_YPOSITION;

                        Overlay_ScanInformation = (ScanInformation)window;
                    } break;

                case OverlayTypes.SystemScanLog: {
                        window = new SystemScanLog();

                        x = Main.Settings.SCANLOG_WINDOW_XPOSITION;
                        y = Main.Settings.SCANLOG_WINDOW_YPOSITION;

                        Overlay_SystemScanLog = (SystemScanLog)window;
                    } break;

                default:
                case OverlayTypes.Default: return;
            }

            window.Title = overlayTitle;
            window.Left = x == -1 ? (Screen.PrimaryScreen.WorkingArea.Width / 2) - (window.Width / 2) : x;
            window.Top = y == -1 ? (Screen.PrimaryScreen.WorkingArea.Height / 2) - (window.Height / 2) : y;
            window.ShowInTaskbar = false;
            window.Show();

            Logger.DebugMessage($"Overlay Window '{window.Title}' opened!", Logger.MessageTypes.Normal);
            InvokeWindowLock();
        }

        /// <summary>
        /// Finds the Overlay to the provided OverlayType if it exists / is opened.
        /// </summary>
        /// <returns>Window of the Overlay, or null.</returns>
        public Window? FindOverlay(OverlayTypes _type) {
            foreach (Window w in App.Current.Windows) {
                if (w.Title.Contains(Enum.GetName(typeof(OverlayTypes), _type)!, StringComparison.OrdinalIgnoreCase)) return w;
            }

            return null;
        }

        /// <summary>
        /// Closes every open Window that matches the provided Title.
        /// </summary>
        public void CloseOverlay(OverlayTypes _type) {
            foreach (Window w in App.Current.Windows) {
                if (w.Title.Contains(Enum.GetName(typeof(OverlayTypes), _type)!, StringComparison.OrdinalIgnoreCase)) {
                    w.Close();
                    Logger.DebugMessage($"Overlay Window '{w.Title}' closed!", Logger.MessageTypes.Normal);
                }
            }
        }

        // ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        // ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        /// <summary>
        /// Toggles WindowLock and invokes an update by calling InvokeWindowLock.
        /// </summary>
        public void ToggleWindowLock() {
            WindowLock = !WindowLock;
            InvokeWindowLock();
        }

        /// <summary>
        /// Invokes either WindowsLocked or WindowsUnlocked on the subscribed Overlays.
        /// </summary>
        private void InvokeWindowLock() {
            if (WindowLock) { WindowsLocked?.Invoke(); } else { WindowsUnlocked?.Invoke(); }
        }

        // ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        // ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

    }
}
