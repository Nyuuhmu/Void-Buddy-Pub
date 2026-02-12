using System.ComponentModel;
using System.Linq.Expressions;
using System.Timers;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using Void_Buddy.Internals;
using Void_Buddy.Models;
using Label = System.Windows.Controls.Label;
using Timer = System.Timers.Timer;

namespace Void_Buddy.Overlays {

    public partial class ScanInformation : Overlay {

        // ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        // ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        protected override Expression<Func<int>> WindowXPositionProperty => () => Main.Settings.SCANINFO_WINDOW_XPOSITION;
        protected override Expression<Func<int>> WindowYPositionProperty => () => Main.Settings.SCANINFO_WINDOW_YPOSITION;

        // ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        // ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        private Timer? AnimationTimer { get; set; }
        private int AnimationTimerVisibilityDuration { get; set; } = 0;

        private AutoQueue<Scan> AutoQueueScan { get; set; }
        private AutoQueue<ScanOrganic> AutoQueueScanOrganic { get; set; }

        private int HighlightMinValue { get; set; }

        // ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        // ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        public ScanInformation() {
            InitializeComponent();
            Initialize("Scan Information");

            double windowScale = Main.Settings.SCANINFO_WINDOW_SCALE;
            Width = Math.Floor(Width * windowScale);
            Height = Math.Floor(Height * windowScale);

            if (this.Resources["WindowScaleTransform"] is ScaleTransform scale) {
                scale.ScaleX = windowScale;
                scale.ScaleY = windowScale;
            }

            SetDisplayMode(DisplayModes.Default);

            AutoQueueScan = new AutoQueue<Scan>(100, 2000, DrawOverlay);
            AutoQueueScan.StartAsync();

            AutoQueueScanOrganic = new AutoQueue<ScanOrganic>(100, 2000, DrawOverlay);
            AutoQueueScanOrganic.StartAsync();

            AnimationTimerVisibilityDuration = Main.Settings.SCANINFO_ANIMATIONTIMER_VISIBILITY_DURATIONMS;

            // Check if a Timer is necessary (0 = keep open anyways)
            if (AnimationTimerVisibilityDuration > 0) {
                AnimationTimer = new Timer();

                // Setup the AnimationTimer, keep open for a little bit when opening the Overlay and then Fade Out
                AnimationTimer.Interval = AnimationTimerVisibilityDuration;
                AnimationTimer.AutoReset = false;
                AnimationTimer.Elapsed += new ElapsedEventHandler(OnAnimationTimerElapsed);
                AnimationTimer.Start();
            }

            HighlightMinValue = Main.Settings.SCANINFO_HIGHLIGHT_BODY_MINVALUE;
        }

        public override void OnClosing(object sender, CancelEventArgs e) {
            AutoQueueScan.Stop();
            AutoQueueScanOrganic.Stop();

            base.OnClosing(sender, e);
        }

        // ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        // ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        /// <summary>
        /// Adds the Data received from the Buddy on a Scan Event.
        /// </summary>
        public void Add(Scan _scan) {
            AutoQueueScan.Enqueue(_scan);
        }

        /// <summary>
        /// Adds the Data received from the Buddy on a ScanOrganic Event.
        /// </summary>
        public void Add(ScanOrganic _scanOrganic) {
            AutoQueueScanOrganic.Enqueue(_scanOrganic);
        }

        // ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        // ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        /// <summary>
        /// Populates and draws the Overlay.
        /// </summary>
        private void DrawOverlay(Scan _scan) {
            string classString = string.Empty;
            string informationString = string.Empty;

            img_body.Source = new BitmapImage(new Uri(Data.BodyClassImageSources.GetValueOrDefault(_scan.Body.Class, Data.BodyClassImageSources[Body.ClassTypes.Default]), UriKind.Relative));

            if (_scan.Body.IsStar) {
                SetDisplayMode(DisplayModes.Star);

                classString = $"{_scan.Body.ClassDisplayString} Star ({Main.Journal.BodyRecords.FirstOrDefault(x => x.BodyClass == _scan.Body.Class)?.ScanCount + 1 ?? 0}x)";

                informationString = _scan.Body.WasDiscovered ?
                    "Known System" :
                    "Undiscovered System";

                bdr_starinfo.Background = _scan.Body.WasDiscovered ?
                    WhiteBrush :
                    AccentBrush;

                Label_SetTextWithAnimation(lbl_starinfo, informationString, 5);

            } else if (_scan.Body.IsPlanet) {
                SetDisplayMode(DisplayModes.Planet);

                classString = $"{_scan.Body.ClassDisplayString} ({Main.Journal.BodyRecords.FirstOrDefault(x => x.BodyClass == _scan.Body.Class)?.ScanCount + 1 ?? 0}x)";

                informationString = _scan.Body.TerraformState == Body.TerraformStates.Terraformable ?
                    $"{_scan.Value_FSS.ToString("N0")}cr - {_scan.Value_FSS_DSS.ToString("N0")}cr (Terraformable)" :
                    $"{_scan.Value_FSS.ToString("N0")}cr - {_scan.Value_FSS_DSS.ToString("N0")}cr";

                bdr_bodyinfo.Background = _scan.Value_FSS_DSS >= HighlightMinValue ?
                    AccentBrush :
                    WhiteBrush;

                bdr_discovered.Background = _scan.Body.WasDiscovered ?
                    WhiteBrush :
                    AccentBrush;

                bdr_footfalled.Visibility = Visibility.Visible;

                bdr_mapped.Background = _scan.Body.WasMapped ?
                    WhiteBrush :
                    AccentBrush;

                if (_scan.Body.Landable) {
                    bdr_footfalled.Background = _scan.Body.WasFootFalled ?
                        WhiteBrush :
                        AccentBrush;
                } else {
                    bdr_footfalled.Background = GreyBrush;
                }

                Label_SetTextWithAnimation(lbl_bodyinfo, informationString, 5);
            }

            Label_SetTextWithAnimation(lbl_bodyclass, classString, 10);
            Label_SetTextWithAnimation(lbl_bodyname, _scan.Body.Name, 20);

            AnimationCycle();
        }

        /// <summary>
        /// Populates and draws the Overlay.
        /// </summary>
        public void DrawOverlay(ScanOrganic _scanOrganic) {
            SetDisplayMode(DisplayModes.Exobiology);

            img_body.Source = new BitmapImage(new Uri(Data.ExobiologySpeciesImageSources.GetValueOrDefault(_scanOrganic.Exobiology.Species, Data.ExobiologySpeciesImageSources[Exobiology.SpeciesTypes.Default]), UriKind.Relative));

            bdr_exobiologyinfo.Background = AccentBrush;

            Label_SetTextWithAnimation(lbl_exobiologyinfo, $"{_scanOrganic.Exobiology.Value.ToString("N0")}cr", 5);
            Label_SetTextWithAnimation(lbl_exobiologyname, _scanOrganic.Exobiology.Name, 20);

            AnimationCycle();
        }


        // ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        // ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        /// <summary>
        /// Starts the FadeOut Animation of the Content's Control.
        /// </summary>
        private void OnAnimationTimerElapsed(object? source, ElapsedEventArgs e) {
            AnimationTimer?.Stop();

            Canvas_FadeOutAnimation(Content);
        }

        // ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        // ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        /// <summary>
        /// Resets the Animation Cycle.
        /// </summary>
        private void AnimationCycle() {
            if (AnimationTimer != null) {
                AnimationTimer.Stop();
                AnimationTimer.Interval = Main.Settings.SCANINFO_ANIMATIONTIMER_VISIBILITY_DURATIONMS;
                AnimationTimer.Start();

                Canvas_FadeInAnimation(Content);
            }
        }

        // ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        // ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        private enum DisplayModes { Default, Star, Planet, Exobiology }

        private void SetDisplayMode(DisplayModes _displayMode) {
            switch (_displayMode) {
                default:
                case DisplayModes.Default: {
                        bdr_starinfo.Visibility = Visibility.Collapsed;
                        bdr_bodyinfo.Visibility = Visibility.Collapsed;
                        bdr_exobiologyinfo.Visibility = Visibility.Collapsed;

                        lbl_bodyname.Visibility = Visibility.Collapsed;
                        lbl_bodyclass.Visibility = Visibility.Collapsed;
                        lbl_exobiologyname.Visibility = Visibility.Collapsed;

                        bdr_discovered.Visibility = Visibility.Collapsed;
                        bdr_mapped.Visibility = Visibility.Collapsed;
                        bdr_footfalled.Visibility = Visibility.Collapsed;
                    } break;

                case DisplayModes.Star: {
                        bdr_starinfo.Visibility = Visibility.Visible;
                        bdr_bodyinfo.Visibility = Visibility.Collapsed;
                        bdr_exobiologyinfo.Visibility = Visibility.Collapsed;

                        lbl_bodyname.Visibility = Visibility.Visible;
                        lbl_bodyclass.Visibility = Visibility.Visible;
                        lbl_exobiologyname.Visibility = Visibility.Collapsed;

                        bdr_discovered.Visibility = Visibility.Collapsed;
                        bdr_mapped.Visibility = Visibility.Collapsed;
                        bdr_footfalled.Visibility = Visibility.Collapsed;
                    } break;

                case DisplayModes.Planet: {
                        bdr_starinfo.Visibility = Visibility.Collapsed;
                        bdr_bodyinfo.Visibility = Visibility.Visible;
                        bdr_exobiologyinfo.Visibility = Visibility.Collapsed;

                        lbl_bodyname.Visibility = Visibility.Visible;
                        lbl_bodyclass.Visibility = Visibility.Visible;
                        lbl_exobiologyname.Visibility = Visibility.Collapsed;

                        bdr_discovered.Visibility = Visibility.Visible;
                        bdr_mapped.Visibility = Visibility.Visible;
                        bdr_footfalled.Visibility = Visibility.Visible;
                    } break;

                case DisplayModes.Exobiology: {
                        bdr_starinfo.Visibility = Visibility.Collapsed;
                        bdr_bodyinfo.Visibility = Visibility.Collapsed;
                        bdr_exobiologyinfo.Visibility = Visibility.Visible;

                        lbl_bodyname.Visibility = Visibility.Collapsed;
                        lbl_bodyclass.Visibility = Visibility.Collapsed;
                        lbl_exobiologyname.Visibility = Visibility.Visible;

                        bdr_discovered.Visibility = Visibility.Collapsed;
                        bdr_mapped.Visibility = Visibility.Collapsed;
                        bdr_footfalled.Visibility = Visibility.Collapsed;
                    } break;
            }
        }

    }
}
