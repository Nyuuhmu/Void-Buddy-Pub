using System;
using System.Collections.Generic;

namespace Void_Buddy.Models {
    public class StarSystem {

        public string Name { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;

        public List<Body> FSSBodies { get; set; } = new List<Body>();
        public List<Body> DSSBodies { get; set; } = new List<Body>();

        // ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        // ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        /// <summary>
        /// Handles "scan" Type Events.
        /// </summary>
        public void ProcessScan(Scan _scan) {
            // Ignore if we already DSS-Scanned the Body
            if (DSSBodies.Any(x => x.Name == _scan.Body.Name)) return;

            // Move Entry from FSS to DSS if scanned twice (most likely Scenario)
            if (FSSBodies.Any(x => x.Name == _scan.Body.Name)) {
                Body body = FSSBodies.First(x => x.Name == _scan.Body.Name);

                DSSBodies.Add(body);
                FSSBodies.Remove(body);

                return;
            }

            // Add as a new Entry
            FSSBodies.Add(_scan.Body);
        }

        // ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        // ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        /// <summary>
        /// Checks if the provided Body is contained within the FSSBodies List. (Body was FSS-Scanned)
        /// </summary>
        /// <returns>bool, whether the Body was FSS-Scanned.</returns>
        public bool IsFSSBody(Body _body) {
            return FSSBodies.Any(x => x.Name == _body.Name) ? true : false;
        }

        /// <summary>
        /// Checks if the provided Body is contained within the DSSBodies List. (Body was DSS-Scanned)
        /// </summary>
        /// <returns>bool, whether the Body was DSS-Scanned.</returns>
        public bool IsDSSBody(Body _body) {
            return DSSBodies.Any(x => x.Name == _body.Name) ? true : false;
        }

    }
}
