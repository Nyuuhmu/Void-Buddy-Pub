using Void_Buddy.Internals;

namespace Void_Buddy.Models {

    public class Scan {

        public DateTimeOffset Timestamp { get; set; }
        public string Event { get; set; } = "Scan";

        public enum ScanTypes { Default, Basic, Detailed, NavBeacon, NavBeaconDetail, AutoScan }
        public ScanTypes ScanType { get; set; } = ScanTypes.Default;

        public Body Body { get; set; }

        public double Value_FSS { get; set; }
        public double Value_FSS_DSS { get; set; }

        // ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        // ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        /// <summary>
        /// Calculates potential Sell-Value of the Planet based on its Mass. 
        /// https://forums.frontier.co.uk/threads/exploration-value-formulae.232000/
        /// </summary>
        public void CalculateBodyValues() {
            const double q = 0.56591828; // ???
            const double mult_FSS_FD = 2.6;
            const double mult_DSS = 3.33;
            const double mult_DSS_FM = 8.1; // Why is this so high?
            const double mult_DSS_FDFM = 3.7;
            const double mult_FullScan = 1.05;

            BodyParameters bp = Data.BodyParameters.FirstOrDefault(x => x.Class == Body.Class);

            // FFS Base Value
            int baseValue = Body.TerraformState == Body.TerraformStates.Terraformable ?
                bp.TerraformValue :
                bp.BaseValue;

            Value_FSS = baseValue + (baseValue * q * Math.Pow(Body.Mass, 0.2f));

            // DSS Mapping Bonus
            if (!Body.WasMapped) {                                       // User has first Map?
                if (!Body.WasDiscovered) {                                  // User has first Discover?
                    Value_FSS_DSS = Value_FSS * mult_DSS_FDFM;                  // Bonus for first Map + first Discover
                } else { Value_FSS_DSS = Value_FSS * mult_DSS_FM; }         // Bonus for first Map
            } else { Value_FSS_DSS = Value_FSS * mult_DSS; }             // Normal Mapping Bonus

            // Minimum FSS Value is 500
            Value_FSS = Math.Max(500, Value_FSS);

            // Odyssey and Efficiency Bonus
            Value_FSS_DSS += Math.Max(Value_FSS_DSS * 0.3, 555);
            Value_FSS_DSS *= 1.25;

            // Full Scan Bonus
            Value_FSS *= mult_FullScan;
            Value_FSS_DSS *= mult_FullScan;

            // FSS & DSS First Discovery Bonus
            if (!Body.WasDiscovered) {
                Value_FSS *= mult_FSS_FD;
                Value_FSS_DSS *= mult_FSS_FD;
            }

            // Cleanup Values
            Value_FSS = Math.Round(Value_FSS);
            Value_FSS_DSS = Math.Round(Value_FSS_DSS);

            // PlanetMassFactor = Math.Round(Body.Mass / bp.MassMedian, 2);

            // Write to Debug and Log

            if (Body.IsStar) {
                Logger.DebugMessage($"Scanned '{Body.Name}' ({Body.ClassString}, {Body.Mass} Mass), est. Value {Value_FSS.ToString("N0")}cr", Logger.MessageTypes.Information);

                if (Body.TerraformState == Body.TerraformStates.Terraformable) {
                    FileUtility.WriteToExplorationLog($"Scanned '{Body.Name}' ({Body.ClassString}, {Body.Mass} Mass, Terraformable), est. Value {Value_FSS.ToString("N0")}cr");
                } else { FileUtility.WriteToExplorationLog($"Scanned '{Body.Name}' ({Body.ClassString}, {Body.Mass} Mass), est. Value {Value_FSS.ToString("N0")}cr"); }
            } else {
                Logger.DebugMessage($"Scanned '{Body.Name}' ({Body.ClassString}, {Body.Mass} Mass), est. Value {Value_FSS.ToString("N0")}cr - {Value_FSS_DSS.ToString("N0")}cr", Logger.MessageTypes.Information);

                if (Body.TerraformState == Body.TerraformStates.Terraformable) {
                    FileUtility.WriteToExplorationLog($"Scanned '{Body.Name}' ({Body.ClassString}, {Body.Mass} Mass, Terraformable), est. Value {Value_FSS.ToString("N0")}cr - {Value_FSS_DSS.ToString("N0")}cr");
                } else { FileUtility.WriteToExplorationLog($"Scanned '{Body.Name}' ({Body.ClassString}, {Body.Mass} Mass), est. Value {Value_FSS.ToString("N0")}cr - {Value_FSS_DSS.ToString("N0")}cr"); }
            }

        }






    }
}
