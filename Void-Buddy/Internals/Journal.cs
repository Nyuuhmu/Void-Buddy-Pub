using System.Text.Json.Serialization;
using Void_Buddy.Models;

namespace Void_Buddy.Internals {

    public class Journal {

        [JsonPropertyName("TotalScanCount")]
        public int TotalScanCount { get; set; } = 0;

        [JsonPropertyName("BodyRecords")]
        public List<Journal_BodyRecord> BodyRecords { get; set; } = new List<Journal_BodyRecord>();

        // ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        // ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        public Journal() {
            TotalScanCount = 0;

            foreach (var bodyClass in Enum.GetValues(typeof(Body.ClassTypes))) {
                BodyRecords.Add(new Journal_BodyRecord() { BodyClass = (Body.ClassTypes)bodyClass });
            }
        }

        // ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        // ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        /// <summary>
        /// Handles a Scan Event and updates related Records.
        /// </summary>
        public void HandleScanEvent(Scan _scan) {
            TotalScanCount++;

            var bodyClass = _scan.Body.Class;
            var record = BodyRecords.FirstOrDefault(x => x.BodyClass == bodyClass);

            if (record != null) {
                record.ScanCount++;

                record.MassAvg = record.MassAvg + ((_scan.Body.Mass - record.MassAvg) / record.ScanCount);

                if (_scan.Body.Mass < record.MassMin) {
                    record.MassMin = _scan.Body.Mass;
                    record.MassMinBodyName = _scan.Body.Name;
                }

                if (_scan.Body.Mass > record.MassMax) {
                    record.MassMax = _scan.Body.Mass;
                    record.MassMaxBodyName = _scan.Body.Name;
                }
            }

            FileUtility.WriteJournalFile(this);
        }

    }

    // ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
    // ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

    public class Journal_BodyRecord {

        public Body.ClassTypes BodyClass { get; set; }
        public int ScanCount { get; set; } = 0;
        public double MassAvg { get; set; } = 0.0;
        public double MassMin { get; set; } = double.MaxValue;
        public string MassMinBodyName { get; set; } = string.Empty;
        public double MassMax { get; set; } = 0.0;
        public string MassMaxBodyName { get; set; } = string.Empty;
    }

}
