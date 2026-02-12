using Void_Buddy.Models;

namespace Void_Buddy.Internals {

    public class Buddy {

        public enum EventTypes { Default, Scan, FSDJump }

        private StarSystem CurrentStarSystem { get; set; } = new StarSystem();

        // ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        // ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        /// <summary>
        /// Receives a Log Entry (from the Watcher), parses it and calls another Function to create a usable Object.
        /// </summary>
        public void Receive(string _entry) {
            string eventString = Helpers.FindPropertyInEntry(_entry, "event");
            Logger.DebugMessage($"Received a '{eventString}' Event!\n", Logger.MessageTypes.Information);

            switch (eventString.ToLower()) {
                case "scan": { HandleScanEvent(_entry); } break;
                case "scanorganic": { HandleScanOrganicEvent(_entry); } break;
                case "fsdjump": { HandleFSDJumpEvent(_entry); } break;

                default: break;
            }
        }

        // ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        // ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        /// <summary>
        /// Handles "scan" Type Events.
        /// </summary>
        public void HandleScanEvent(string _entry) {
            // Skip Asteroid Belt Clusters
            if (Helpers.FindPropertyInEntry(_entry, "bodyname").ToLower().Contains("belt cluster")) return;

            // Create a new Scan Object
            Scan scan = new Scan() {
                Timestamp = DateTimeOffset.Parse(Helpers.FindPropertyInEntry(_entry, "timestamp")),

                // Create a new Planet Object
                Body = new Body() {
                    StarSystem = Helpers.FindPropertyInEntry(_entry, "starsystem"),
                    SystemAdress = long.TryParse(Helpers.FindPropertyInEntry(_entry, "starsystem"), out var systemadress) == true ? systemadress : -1,
                    Name = Helpers.FindPropertyInEntry(_entry, "bodyname"),
                    ID = int.TryParse(Helpers.FindPropertyInEntry(_entry, "starsystem"), out var bodyid) == true ? bodyid : -1,
                    DistanceFromArrivalLS = double.TryParse(Helpers.FindPropertyInEntry(_entry, "distancefromarrivalls"), out var distancefromarrivalls) == true ? distancefromarrivalls : -1,
                    SubClass = "",
                    Atmosphere = "",
                    AtmosphereType = "",
                    AtmosphereComposition = "",
                    SurfaceGravity = double.TryParse(Helpers.FindPropertyInEntry(_entry, "surfacegravity"), out var surfacegravity) == true ? surfacegravity : -1,
                    SurfaceTemperature = double.TryParse(Helpers.FindPropertyInEntry(_entry, "surfacetemperature"), out var surfacetemperature) == true ? surfacetemperature : -1,
                    Landable = bool.TryParse(Helpers.FindPropertyInEntry(_entry, "landable"), out var landable) == true ? landable : false,
                    WasDiscovered = bool.TryParse(Helpers.FindPropertyInEntry(_entry, "wasdiscovered"), out var wasdiscovered) == true ? wasdiscovered : false,
                    WasMapped = bool.TryParse(Helpers.FindPropertyInEntry(_entry, "wasmapped"), out var wasmapped) == true ? wasmapped : false,
                    WasFootFalled = bool.TryParse(Helpers.FindPropertyInEntry(_entry, "wasfootfalled"), out var wasfootfalled) == true ? wasfootfalled : false,
                },
            };

            // Determine whether the Body is a Star or Planet, then find its Class and Mass.
            var sc = Helpers.FindPropertyInEntry(_entry, "startype").ToLower();
            var pc = Helpers.FindPropertyInEntry(_entry, "planetclass").ToLower();

            if (!string.IsNullOrEmpty(sc)) { // Star
                BodyParameters? bp = Data.BodyParameters.FirstOrDefault(x => x.ClassString.ToLower() == sc);

                if (bp.HasValue) {
                    scan.Body.IsStar = true;
                    scan.Body.Class = bp.Value.Class;
                    scan.Body.ClassString = bp.Value.ClassString;
                    scan.Body.ClassDisplayString = bp.Value.ClassDisplayString;
                    scan.Body.Mass = double.TryParse(Helpers.FindPropertyInEntry(_entry, "stellarmass"), out var stellarmass) == true ? stellarmass : -1;
                } else { scan.Body.Class = Body.ClassTypes.Other; Logger.DebugMessage($"Potentially unhandled StarType: SC: '{sc}', (PC: '{pc}')", Logger.MessageTypes.Error); }

            } else if (!string.IsNullOrEmpty(pc)) { // Planet
                BodyParameters? bp = Data.BodyParameters.FirstOrDefault(x => x.ClassString.ToLower() == pc);

                if (bp.HasValue) {
                    scan.Body.IsPlanet = true;
                    scan.Body.Class = bp.Value.Class;
                    scan.Body.ClassString = bp.Value.ClassString;
                    scan.Body.ClassDisplayString = bp.Value.ClassDisplayString;
                    scan.Body.Mass = double.TryParse(Helpers.FindPropertyInEntry(_entry, "massem"), out var massem) == true ? massem : -1;
                } else { scan.Body.Class = Body.ClassTypes.Other; Logger.DebugMessage($"Potentially unhandled PlanetClass: PC: '{pc}', (SC: '{sc}')", Logger.MessageTypes.Error); }
            } else { scan.Body.Class = Body.ClassTypes.Other; Logger.DebugMessage($"Unhandled Star or Planet Class: SC: '{sc}', PC: '{pc}'", Logger.MessageTypes.Error); }

            // Find Terraform State
            if (Enum.TryParse<Body.TerraformStates>(Helpers.FindPropertyInEntry(_entry, "terraformstate"), true, out var terraformstate)) {
                scan.Body.TerraformState = terraformstate;
            } else { scan.Body.TerraformState = Body.TerraformStates.Default; }

            // Find Reserve Levels
            if (Enum.TryParse<Body.ReserveLevels>(Helpers.FindPropertyInEntry(_entry, "reservelevel"), true, out var reservelevel)) {
                scan.Body.ReserveLevel = reservelevel;
            } else { scan.Body.ReserveLevel = Body.ReserveLevels.Default; }

            // Find Scan Type
            if (Enum.TryParse<Scan.ScanTypes>(Helpers.FindPropertyInEntry(_entry, "scantype"), true, out var scantype)) {
                scan.ScanType = scantype;
            } else { scan.ScanType = Scan.ScanTypes.Default; }

            // string materialData = Helpers.FindJsonPropertyInEntry(_entry, "materials");

            scan.CalculateBodyValues();

            CurrentStarSystem.ProcessScan(scan);
            // Main.Journal.HandleScanEvent(scan);

            // Determine what Information to send to the Overlays
            if (scan.ScanType == Scan.ScanTypes.Basic || scan.ScanType == Scan.ScanTypes.Detailed || scan.ScanType == Scan.ScanTypes.AutoScan) {
                if (CurrentStarSystem.IsFSSBody(scan.Body)) {
                    OverlayManager.Instance.Overlay_ScanInformation?.Add(scan);
                    OverlayManager.Instance.Overlay_SystemScanLog?.Add(scan);
                }

                if (CurrentStarSystem.IsDSSBody(scan.Body)) {
                    OverlayManager.Instance.Overlay_SystemScanLog?.Remove(scan);
                }

                Main.Journal.HandleScanEvent(scan);
            }
        }

        /// <summary>
        /// Handles "scanOrganic" Type Events.
        /// </summary>
        public void HandleScanOrganicEvent(string _entry) {
            // Create ScanOrganic Object
            ScanOrganic scanOrganic = new ScanOrganic() {
                Timestamp = DateTimeOffset.Parse(Helpers.FindPropertyInEntry(_entry, "timestamp")),
                Genus = Helpers.FindPropertyInEntry(_entry, "genus"),
                GenusLocalized = Helpers.FindPropertyInEntry(_entry, "genus_localised"),
                Species = Helpers.FindPropertyInEntry(_entry, "species"),
                SpeciesLocalized = Helpers.FindPropertyInEntry(_entry, "species_localised"),
                Variant = Helpers.FindPropertyInEntry(_entry, "variant"),
                VariantLocalized = Helpers.FindPropertyInEntry(_entry, "variant_localised"),
                WasLogged = bool.TryParse(Helpers.FindPropertyInEntry(_entry, "waslogged"), out var waslogged) == true ? waslogged : false,
                SystemAddress = Helpers.FindPropertyInEntry(_entry, "systemaddress"),
                BodyID = int.TryParse(Helpers.FindPropertyInEntry(_entry, "body"), out var bodyid) == true ? bodyid : -1,
            };

            // Create a new Exobiology Object
            ExobiologyParameters? ep = Data.ExobiologyParameters.FirstOrDefault(ep => ep.SpeciesString == scanOrganic.SpeciesLocalized);

            if (ep != null) {
                scanOrganic.Exobiology = new Exobiology() {
                    Name = ep.Value.SpeciesDisplayString,
                    Value = ep.Value.Value,
                    Species = ep.Value.Species,
                };
            }

            // Find ScanType and send Data to the Overlay whenever appropriate
            if (Enum.TryParse<ScanOrganic.ScanTypes>(Helpers.FindPropertyInEntry(_entry, "scantype"), true, out var scantype)) {
                scanOrganic.ScanType = scantype;

                if (scantype != ScanOrganic.ScanTypes.Analyse) {
                    OverlayManager.Instance.Overlay_ScanInformation?.Add(scanOrganic);
                    //Main.Journal.HandleScanEvent(scanOrganic);
                }
            } else { scanOrganic.ScanType = ScanOrganic.ScanTypes.Default; }
        }

        /// <summary>
        /// Handles all FSDJump Events
        /// </summary>
        private void HandleFSDJumpEvent(string _entry) {
            CurrentStarSystem = new StarSystem() {
                Name = Helpers.FindPropertyInEntry(_entry, "starsystem"),
                Address = Helpers.FindPropertyInEntry(_entry, "systemaddress")
            };

            FileUtility.WriteToExplorationLog($">>> '{CurrentStarSystem.Name} {CurrentStarSystem.Address})");

            OverlayManager.Instance.Overlay_SystemScanLog?.HandleFSDJumpEvent(CurrentStarSystem.Name);
        }

        // ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        // ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

    }
}
