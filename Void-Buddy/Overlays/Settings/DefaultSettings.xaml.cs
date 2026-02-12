using System.Diagnostics;
using System.Windows;
using System.Windows.Controls.Primitives;
using System.Windows.Navigation;
using Void_Buddy.Internals;
using MessageBox = System.Windows.Forms.MessageBox;

namespace Void_Buddy.Overlays.Settings {

    public partial class DefaultSettings : SettingsBase {

        public DefaultSettings() {
            InitializeComponent();
            FetchValuesFromSettings();
        }

        // ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        // ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        public override void FetchValuesFromSettings() {
            tex_logfilelocation.Text = Main.Settings.ED_LOGFILE_LOCATION;
            btn_showdebug.IsChecked = Main.Settings.DEBUG_OUTPUT_ENABLED;
        }

        // ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        // ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        private void HandleToggleButtonClick_ShowDebug(object sender, RoutedEventArgs e) {
            if (((ToggleButton)sender).IsChecked == true || ((ToggleButton)sender).IsChecked == false) { // stupid ass shit
                Main.SetSettingsProperty(() => Main.Settings.DEBUG_OUTPUT_ENABLED, ((ToggleButton)sender).IsChecked);
            }
        }

        private void LogfileLocationSearchButton_Click(object sender, RoutedEventArgs e) {
            using (FolderBrowserDialog fbd = new FolderBrowserDialog()) {
                fbd.SelectedPath = tex_logfilelocation.Text;
                var result = fbd.ShowDialog();

                if (result == DialogResult.OK && !string.IsNullOrEmpty(fbd.SelectedPath)) {
                    var normal = FileUtility.ValidateLogfileLocation(fbd.SelectedPath, false);
                    var strict = FileUtility.ValidateLogfileLocation(fbd.SelectedPath, true);

                    if (!normal && !strict) {
                        var r = MessageBox.Show($"Void Buddy is unable to validate the provided folder. Please try again.", "Void Buddy", MessageBoxButtons.OK);
                        return;
                    }

                    if (normal && !strict) {
                        var r = MessageBox.Show($"Void Buddy is unable to fully validate the provided folder, as there don't seem to be any Elite Dangerous specific files present. Start the game to generate these files and try again.", "Void Buddy", MessageBoxButtons.OK);
                        return;
                    }

                    Main.SetSettingsProperty(() => Main.Settings.ED_LOGFILE_LOCATION, fbd.SelectedPath);
                }
            }
        }

        private void Hyperlink_RequestNavigate_Discord(object sender, RequestNavigateEventArgs e) {
            Process.Start(new ProcessStartInfo(e.Uri.AbsoluteUri) { UseShellExecute = true });
            e.Handled = true;
        }
    }
}
