namespace Void_Buddy.Models {

    public class ScanOrganic {

        public DateTimeOffset Timestamp { get; set; }
        public string Event { get; set; } = "ScanOrganic";

        public enum ScanTypes { Default, Log, Sample, Analyse } // Analyse = fully finished sample, pops Sample and Analyse
        public ScanTypes ScanType { get; set; } = ScanTypes.Default;

        public Exobiology Exobiology { get; set; }

        public string Genus { get; set; } = string.Empty;
        public string GenusLocalized { get; set; } = string.Empty;

        public string Species { get; set; } = string.Empty;
        public string SpeciesLocalized { get; set; } = string.Empty;

        public string Variant { get; set; } = string.Empty;
        public string VariantLocalized { get; set; } = string.Empty;

        public bool WasLogged { get; set; }

        public string SystemAddress { get; set; } = string.Empty;
        public long BodyID { get; set; }

    }
}
