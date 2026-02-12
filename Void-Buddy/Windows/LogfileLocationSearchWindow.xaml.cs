using System.Windows;
using Void_Buddy.Internals;
using MessageBox = System.Windows.Forms.MessageBox;

namespace Void_Buddy.Windows {

    public partial class LogfileLocationSearchWindow : Window {

        public string LogfileLocation { get; private set; }
        public bool LogfileLocationValidated { get; private set; } = false;

        // ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        // ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        public LogfileLocationSearchWindow() {
            InitializeComponent();

            string user = Environment.UserName;
            string assumedLogfileLocation = $"C:\\Users\\{user}\\Saved Games\\Frontier Developments\\Elite Dangerous";

            Logger.DebugMessage($"Logged into Windows as '{user}', assuming Logfile Location is '{assumedLogfileLocation}'!");

            if (FileUtility.ValidateLogfileLocation(assumedLogfileLocation, true)) {
                LogfileLocation = assumedLogfileLocation;
                tex_logfilelocation.Text = assumedLogfileLocation;
            }
        }

        // ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        // ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        private void LogfileLocationSearchButton_Click(object sender, RoutedEventArgs e) {
            using (FolderBrowserDialog fbd = new FolderBrowserDialog()) {
                fbd.SelectedPath = tex_logfilelocation.Text;

                var result = fbd.ShowDialog();
                LogfileLocation = fbd.SelectedPath;
                LogfileLocationValidated = false;
                tex_logfilelocation.Text = LogfileLocation;
            }
        }

        private void ValidateAndConfirmButton_Click(object sender, RoutedEventArgs e) {
            LogfileLocationValidated = FileUtility.ValidateLogfileLocation(LogfileLocation, true);

            if (LogfileLocationValidated) {
                DialogResult = true;
            } else {
                MessageBox.Show($"Validation failed!\n\n'{LogfileLocation}' failed validation. Please make sure the entered folder is correct, launch the game and retry if the issue persists.", "Void Buddy", MessageBoxButtons.OK);
            }
        }
    }
}
