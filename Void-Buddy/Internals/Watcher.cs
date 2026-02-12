using System.IO;
using System.Text;
using System.Timers;
using Timer = System.Timers.Timer;

namespace Void_Buddy.Internals {

    public class Watcher {

        public string WorkingLogfileLocation { get; set; } = string.Empty;

        public FileSystemWatcher Fsw { get; private set; } = new FileSystemWatcher();

        private long Cursor { get; set; } = 0;
        private bool ParseLock { get; set; } = false;

        private Timer ManualCheckTimer { get; set; } = new System.Timers.Timer();

        // ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        // ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        public Watcher() {
            // Setup FileSystemWatcher
            Fsw.Path = Main.Settings.ED_LOGFILE_LOCATION;
            Fsw.Filter = "*.log";
            Fsw.NotifyFilter = NotifyFilters.Attributes
                | NotifyFilters.CreationTime
                | NotifyFilters.DirectoryName
                | NotifyFilters.FileName
                | NotifyFilters.LastAccess
                | NotifyFilters.LastWrite
                | NotifyFilters.Security
                | NotifyFilters.Size;
            Fsw.IncludeSubdirectories = false;
            Fsw.Created += OnCreated;
            Fsw.Changed += OnChanged;
            Fsw.InternalBufferSize = 64 * 1024;
            Fsw.EnableRaisingEvents = true;

            // File Setup
            FindRecentLogfile();

            if (!string.IsNullOrEmpty(WorkingLogfileLocation)) {
                ManualCheckTimer.Elapsed += new ElapsedEventHandler(OnManualCheckTimerElapsed);
                ManualCheckTimer.Interval = Main.Settings.WATCHER_MANUALCHECKTIMER_INTERVALMS;
                ManualCheckTimer.Enabled = ManualCheckTimer.Interval > 0 ? true : false;
            } else { Logger.DebugMessage($"The set working Logfile Location is invalid, likely because no Logfile (*.log) is present in the Logfile Folder!", Logger.MessageTypes.Error); }
        }

        // ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        // ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        private void OnCreated(object sender, FileSystemEventArgs e) {
            Logger.DebugMessage($"Logfile changed! Attempting to use the new Logfile!", Logger.MessageTypes.Normal);

            FindRecentLogfile();
        }

        private void OnChanged(object sender, FileSystemEventArgs e) {
            Logger.DebugMessage($"Logfile modified!", Logger.MessageTypes.Normal);

            System.Windows.Application.Current.Dispatcher.Invoke(() => {
                ParseLogfileEntries();
            });
        }

        /// <summary>
        /// Manually calls to re-check the contents of the Logfile.
        /// The FileSystemWatcher for some reason doesnt catch every change to the file (especially when scanning Bodies with the FSS), so this manual check aids in detecting all of those unnoticed changes.
        /// </summary>
        private void OnManualCheckTimerElapsed(object? source, ElapsedEventArgs e) {
            System.Windows.Application.Current.Dispatcher.Invoke(() => {
                ParseLogfileEntries();
            });
        }

        // ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        // ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        /// <summary>
        /// Finds the most recent Logfile within the Logfile Folder and sets it as the WorkingLogfileLocation.
        /// </summary>
        private void FindRecentLogfile() {
            DirectoryInfo directory = new DirectoryInfo(Main.Settings.ED_LOGFILE_LOCATION);
            FileInfo file = directory.GetFiles("*.log").OrderByDescending(x => x.LastWriteTime).First();

            if (file != null) {
                WorkingLogfileLocation = file.FullName;
                Cursor = new FileInfo(WorkingLogfileLocation).Length;

                Logger.DebugMessage($"Set '{file.FullName}' as the working File!", Logger.MessageTypes.Normal);
            } else { Logger.DebugMessage($"Unable to find any Logfile within the set Logfile Location, likely due to no *.log Files being present!", Logger.MessageTypes.Error); }
        }

        // ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        // ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        /// <summary>
        /// Iterates through Logfile Entries and distributes new ones to handle.
        /// </summary>
        public void ParseLogfileEntries() {
            if (ParseLock) { return; }
            if (!File.Exists(WorkingLogfileLocation)) { return; }

            ParseLock = true;

            using (FileStream fs = new FileStream(WorkingLogfileLocation, FileMode.Open, FileAccess.Read, FileShare.ReadWrite)) {
                long pos = Cursor;                                                                      // Set Position Target (previous last valid Position)

                while (pos < fs.Length) {                                                               // Loop through File
                    if (!fs.CanRead || !fs.CanSeek) { ParseLock = false; return; }                           // Make sure we can actually Read and Seek

                    fs.Seek(pos, SeekOrigin.Begin);                                                     // Move to Position Target

                    int b = fs.ReadByte();                                                              // Read current Byte
                    if (b == '{') {                                                                     // Check if Byte is an Open Bracket

                        StringBuilder sb = new StringBuilder();                                         // New Stringbuilder
                        sb.Append("{");                                                                 // Append initial "{" (ReadByte() consumed ours)

                        int c;
                        while ((c = fs.ReadByte()) != -1 && c != '\n') {                                // As long as the next Byte is neither EOF or a Line Break
                            sb.Append((char)c);                                                             // Add next Char to the StringBuilder
                        }

                        string line = sb.ToString();                                                    // Finalize Stringbuilder

                        if (line.StartsWith("{ \"timestamp\":")) {                                      // Check if String starts with the Timestamp (ignores nested Objects)
                            Logger.DebugMessage($"New valid Entry at '{pos}':\n'{line}'");

                            Main.Instance.Buddy.Receive(line);                                          // Send over to Buddy to handle the actual Entry
                            Cursor = fs.Position - 1;                                                   // Set Cursor to the end of the just handled Line for further use.
                        }

                        pos = fs.Position - 1;                                                          // Set Position to the end of the just handled Line.
                        continue;
                    } else if (b == -1) { break; }                                                      // Break if EOF

                    pos++;                                                                              // Keep searching
                }
            }

            ParseLock = false;
        }

        /// <summary>
        /// Parses only the most recent Logfile Entry.
        /// </summary>
        /// <returns>String of the Logfile Entry.</returns>
        private string ParseLastLogfileEntry() {
            if (!File.Exists(WorkingLogfileLocation)) { return string.Empty; }

            using (FileStream fs = new FileStream(WorkingLogfileLocation, FileMode.Open, FileAccess.Read, FileShare.ReadWrite)) {
                long pos = fs.Length - 1;                               // Set Position Target (end of File)

                while (pos >= 0) {                                      // Loop through File
                    fs.Seek(pos, SeekOrigin.Begin);                     // Move to Position Target

                    int b = fs.ReadByte();                              // Read current Byte
                    if ((b == '\n') && (pos != fs.Length - 1)) {        // Check if Byte is a NewLine
                        pos++;                                              // Set Position Target to start of the actual Line
                        break;                                              // Exit Loop
                    }

                    pos--;                                              // Keep searching
                }

                // Return Result
                if (pos >= 0) {
                    fs.Seek(pos, SeekOrigin.Begin);

                    using (StreamReader sr = new StreamReader(fs)) {
                        string line = sr.ReadToEnd();
                        Logger.DebugMessage($"Logfile Entry: '{line}'");

                        return line;
                    }
                } else { return string.Empty; }

            }
        }

        // ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        // ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

    }
}
