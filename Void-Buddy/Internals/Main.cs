using System.Linq.Expressions;
using System.Reflection;
using Void_Buddy.Windows;

namespace Void_Buddy.Internals {

    public class Main {

        private static Main _Instance;
        private static readonly object _Lock = new object();

        public static Main Instance {
            get {
                lock (_Lock) {
                    if (_Instance == null) { _Instance = new Main(); }
                    return _Instance;
                }
            }
        }

        // ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        // ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        public static Random Random = new Random();

        public static Journal Journal { get; set; }
        public static Settings Settings { get; private set; }
        public static Data Data { get; private set; }

        public Watcher Watcher { get; private set; }
        public Buddy Buddy { get; private set; }

        // ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        // ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        public Main() {
            Data = new Data();

            // Prepare Content Data
            Journal = FileUtility.ReadJournalFile();
            Settings = FileUtility.ReadSettingsFile();

            // Initialize Logger
            Logger.Initialize();

            Logger.DebugMessage($"Starting!", Logger.MessageTypes.Warning);

            // Validate the Logfile Location
            bool logfileValid = FileUtility.ValidateLogfileLocation(Settings.ED_LOGFILE_LOCATION, true);

            // First-Run / Invalid Logfile Location Handling
            if (!logfileValid) {
                Logger.DebugMessage($"Logfile is invalid, running First-Run Routine!", Logger.MessageTypes.Warning);

                var llsw = new LogfileLocationSearchWindow();
                var result = llsw.ShowDialog();

                if (llsw.DialogResult == false) { // Invalid Result, Shutdown
                    System.Windows.Application.Current.Shutdown();
                    return; 
                } else { SetSettingsProperty(() => Settings.ED_LOGFILE_LOCATION, llsw.LogfileLocation); }
            }

            // Initialize Buddy
            Buddy = new Buddy();

            // Initialize Watcher
            Watcher = new Watcher();

            // Open Overlays by Settings
            if (Settings.SCANINFO_OPEN) OverlayManager.Instance.OpenOverlay(OverlayManager.OverlayTypes.ScanInformation);
            if (Settings.SCANLOG_OPEN) OverlayManager.Instance.OpenOverlay(OverlayManager.OverlayTypes.SystemScanLog);

            Logger.DebugMessage($"Startup complete!", Logger.MessageTypes.Warning);
        }

        // ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        // ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        /// <summary>
        /// Sets the specified Settings property.
        /// ex. SetSettingsProperty(() => Settings.DEBUG_OUTPUT_ENABLED, true);
        /// https://stackoverflow.com/questions/11178864/pass-property-itself-to-function-as-parameter-in-c-sharp
        /// </summary>
        public static void SetSettingsProperty<T>(Expression<Func<T>> property, object _val) {
            var propertyInfo = ((MemberExpression)property.Body).Member as PropertyInfo;

            if (propertyInfo == null || _val.GetType() != propertyInfo.PropertyType) {
                Logger.DebugMessage($"SetSettingsProperty error: Sent {_val.GetType()} but expected {propertyInfo.PropertyType}!");
                return;
            }

            propertyInfo.SetValue(Settings, _val);
            FileUtility.WriteSettingsFile(Settings);
        }


    }
}
