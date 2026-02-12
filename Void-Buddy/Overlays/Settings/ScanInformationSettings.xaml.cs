using System.Windows;
using System.Windows.Controls;
using Void_Buddy.Internals;
using TextBox = System.Windows.Controls.TextBox;

namespace Void_Buddy.Overlays.Settings {

    public partial class ScanInformationSettings : SettingsBase {

        public ScanInformationSettings() {
            InitializeComponent();
            FetchValuesFromSettings();
        }

        // ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        // ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        public override void FetchValuesFromSettings() {
            sld_windowscale.Value = Main.Settings.SCANINFO_WINDOW_SCALE;
            sld_displayduration.Value = Math.Round(Main.Settings.SCANINFO_ANIMATIONTIMER_VISIBILITY_DURATIONMS * 0.001);
            tex_highlightbodyminvalue.Text = Main.Settings.SCANINFO_HIGHLIGHT_BODY_MINVALUE.ToString();
            tex_highlightexobiologyminvalue.Text = Main.Settings.SCANINFO_HIGHLIGHT_EXOBIOLOGY_MINVALUE.ToString();
        }

        // ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        // ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        private void HandleSliderDragCompleted_WindowScale(object sender, RoutedEventArgs e) {
            Main.SetSettingsProperty(() => Main.Settings.SCANINFO_WINDOW_SCALE, ((Slider)sender).Value);
        }

        private void HandleSliderDragCompleted_DisplayDuration(object sender, RoutedEventArgs e) {
            Main.SetSettingsProperty(() => Main.Settings.SCANINFO_ANIMATIONTIMER_VISIBILITY_DURATIONMS, (int)((Slider)sender).Value * 1000);
        }

        private void HandleTextboxLostFocus_HighlightBodyMinValue(object sender, RoutedEventArgs e) {
            if (int.TryParse(((TextBox)sender).Text, out int val)) {
                Main.SetSettingsProperty(() => Main.Settings.SCANINFO_HIGHLIGHT_BODY_MINVALUE, val);
            }
        }

        private void HandleTextboxLostFocus_HighlightExobiologyMinValue(object sender, RoutedEventArgs e) {
            if (int.TryParse(((TextBox)sender).Text, out int val)) {
                Main.SetSettingsProperty(() => Main.Settings.SCANINFO_HIGHLIGHT_EXOBIOLOGY_MINVALUE, val);
            }
        }
    }
}
