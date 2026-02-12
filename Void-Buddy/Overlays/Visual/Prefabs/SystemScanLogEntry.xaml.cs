using System.Windows.Media;
using System.Windows.Media.Imaging;
using Void_Buddy.Internals;
using Void_Buddy.Models;
using UserControl = System.Windows.Controls.UserControl;

namespace Void_Buddy.Overlays.Visual.Prefabs {

    public partial class SystemScanLogEntry : UserControl {

        public SystemScanLogEntry(Scan _scan, double _opacity = 1f) {
            InitializeComponent();

            Content.Opacity = _opacity;

            SolidColorBrush whiteBrush = new SolidColorBrush(Colors.WhiteSmoke);
            SolidColorBrush greyBrush = new BrushConverter().ConvertFrom(Main.Settings.GENERAL_COLOR_INACTIVE) as SolidColorBrush;
            SolidColorBrush accentBrush = new BrushConverter().ConvertFrom(Main.Settings.GENERAL_COLOR_ACCENT) as SolidColorBrush;

            img_body.Source = new BitmapImage(new Uri(Data.BodyClassImageSources.GetValueOrDefault(_scan.Body.Class, Data.BodyClassImageSources[Body.ClassTypes.Default]), UriKind.Relative));

            txt_bodyname.Text = _scan.Body.Name;

            lbl_bodyinfo.Content = $"{_scan.Value_FSS_DSS.ToString("N0")}cr";
            bdr_bodyinfo.Background = accentBrush;

            bdr_discovered.Background = _scan.Body.WasDiscovered ?
                whiteBrush :
                accentBrush;

            if (_scan.Body.IsPlanet) {
                bdr_mapped.Background = _scan.Body.WasMapped ?
                    whiteBrush :
                    accentBrush;
            } else {
                bdr_mapped.Background = greyBrush;
            }

            if (_scan.Body.Landable) {
                bdr_footfalled.Background = _scan.Body.WasFootFalled ?
                    whiteBrush :
                    accentBrush;
            } else {
                bdr_footfalled.Background = greyBrush;
            }

        }
    }
}
