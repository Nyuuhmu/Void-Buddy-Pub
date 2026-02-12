using System.Linq.Expressions;
using System.Windows.Media;
using Void_Buddy.Internals;
using Void_Buddy.Models;
using Void_Buddy.Overlays.Visual.Prefabs;

namespace Void_Buddy.Overlays.Visual {

    public partial class SystemScanLog : Overlay {

        // ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        // ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        protected override Expression<Func<int>> WindowXPositionProperty => () => Main.Settings.SCANLOG_WINDOW_XPOSITION;
        protected override Expression<Func<int>> WindowYPositionProperty => () => Main.Settings.SCANLOG_WINDOW_YPOSITION;

        // ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        // ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        private string SystemName { get; set; } = string.Empty;
        private List<Scan> ScanLog { get; set; } = new List<Scan>();

        private bool POIMode { get; set; }
        private int Capacity { get; set; }
        private int MinValue { get; set; }

        // ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        // ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        public SystemScanLog() {
            InitializeComponent();
            Initialize("System Scan Logs");

            POIMode = Main.Settings.SCANLOG_MODE_POI;
            Capacity = Main.Settings.SCANLOG_CAPACITY;
            MinValue = Main.Settings.SCANLOG_BODY_MINVALUE;

            Height = Height + (38 * Capacity);

            double windowScale = Main.Settings.SCANLOG_WINDOW_SCALE;
            Width = Math.Floor(Width * windowScale);
            Height = Math.Floor(Height * windowScale);

            if (this.Resources["WindowScaleTransform"] is ScaleTransform scale) {
                scale.ScaleX = windowScale;
                scale.ScaleY = windowScale;
            }
        }

        // ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        // ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        /// <summary>
        /// Adds the provided Scan to the ScanLog.
        /// </summary>
        public void Add(Scan _scan) {
            if (_scan.Value_FSS_DSS < MinValue) return;
            if (ScanLog.Contains(_scan)) return;

            if (POIMode) {
                ScanLog.Add(_scan);
                ScanLog = ScanLog.OrderByDescending(x => x.Value_FSS_DSS).ToList();
            } else { ScanLog.Insert(0, _scan); }

            DrawOverlay();
        }

        /// <summary>
        /// Removes the provided Scan from the ScanLog.
        /// </summary>
        public void Remove(Scan _scan) {
            if (POIMode) {
                ScanLog.Remove(ScanLog.First(x => x.Body.Name == _scan.Body.Name));
                ScanLog = ScanLog.OrderByDescending(x => x.Value_FSS_DSS).ToList();
            }

            DrawOverlay();
        }

        /// <summary>
        /// Clears all Overlay Data.
        /// </summary>
        public void Clear() {
            ScanLog.Clear();
            pnl_logpanel.Children.Clear();
        }

        // ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        // ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        /// <summary>
        /// Handles the Data received from the Buddy on a FSDJump Event.
        /// </summary>
        public void HandleFSDJumpEvent(string _systemName) {
            Clear();

            SystemName = _systemName;
            DrawOverlay();
        }

        // ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        // ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        /// <summary>
        /// Populates and draws the Overlay.
        /// </summary>
        public void DrawOverlay() {
            int cnt = 0;

            lbl_systemname.Content = SystemName;
            pnl_logpanel.Children.Clear();

            foreach (var scan in ScanLog) {
                if (cnt >= Capacity) break;

                var logEntry = new SystemScanLogEntry(scan);
                pnl_logpanel.Children.Add(logEntry);
                cnt++;

                Canvas_FadeInAnimation(logEntry.Content);
            }
        }

        // ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        // ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

    }
}
