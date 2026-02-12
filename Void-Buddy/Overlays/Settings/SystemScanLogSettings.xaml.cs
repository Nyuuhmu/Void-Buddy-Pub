using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using Void_Buddy.Internals;
using TextBox = System.Windows.Controls.TextBox;

namespace Void_Buddy.Overlays.Settings {

    public partial class SystemScanLogSettings : SettingsBase {

        public SystemScanLogSettings() {
            InitializeComponent();
            FetchValuesFromSettings();
        }

        public override void FetchValuesFromSettings() {
            sld_windowscale.Value = Main.Settings.SCANLOG_WINDOW_SCALE;
            tgl_poimode.IsChecked = Main.Settings.SCANLOG_MODE_POI;
            sld_capacity.Value = Main.Settings.SCANLOG_CAPACITY;
            tex_bodyminvalue.Text = Main.Settings.SCANLOG_BODY_MINVALUE.ToString();
            // tex_exobiologyminvalue.Text = Main.Settings.SCANLOG_EXOBIOLOGY_MINVALUE.ToString();
        }

        // ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        // ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////


        private void HandleSliderDragCompleted_WindowScale(object sender, RoutedEventArgs e) {
            Main.SetSettingsProperty(() => Main.Settings.SCANLOG_WINDOW_SCALE, ((Slider)sender).Value);
        }

        private void HandleToggleButtonClick_POIMode(object sender, RoutedEventArgs e) {
            if (((ToggleButton)sender).IsChecked == true || ((ToggleButton)sender).IsChecked == false) {
                Main.SetSettingsProperty(() => Main.Settings.SCANLOG_MODE_POI, ((ToggleButton)sender).IsChecked);
            }
        }

        private void HandleSliderDragCompleted_Capacity(object sender, RoutedEventArgs e) {
            Main.SetSettingsProperty(() => Main.Settings.SCANLOG_CAPACITY, (int)((Slider)sender).Value);
        }

        private void HandleTextboxLostFocus_BodyMinValue(object sender, RoutedEventArgs e) {
            if (int.TryParse(((TextBox)sender).Text, out int val)) {
                Main.SetSettingsProperty(() => Main.Settings.SCANLOG_BODY_MINVALUE, val);
            }
        }

        // ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        // ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

    }
}
