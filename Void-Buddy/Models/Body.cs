namespace Void_Buddy.Models {

    public class Body {

        public bool IsStar { get; set; } = false;
        public bool IsPlanet { get; set; } = false;

        public enum ClassTypes {
            Default = 0,
            Other = 1,
            Star_O = 100,
            Star_B = 101,
            Star_A = 102,
            Star_F = 103,
            Star_G = 104,
            Star_K = 105,
            Star_M = 106,
            Star_L = 107,
            Star_T = 108,
            Star_Y = 109,
            Star_Proto = 110,
            Star_Carbon = 111,
            Star_WolfRayet = 112,
            Star_WhiteDrawf = 113,
            Star_NonSequence = 114,
            Planet_AmmoniaWorld = 201,
            Planet_EarthlikeWorld = 202,
            Planet_WaterWorld = 203,
            Planet_WaterWorld_Terraformable = 204,
            Planet_HighMetalContentBody = 205,
            Planet_HighMetalContentBody_Terraformable = 206,
            Planet_IcyBody = 207,
            Planet_MetalRichBody = 208,
            Planet_RockyBody = 209,
            Planet_RockyBodyTerraformable = 210,
            Planet_RockyIceBody = 211,
            Planet_Class1GasGiant = 212,
            Planet_Class2GasGiant = 213,
            Planet_Class3GasGiant = 214,
            Planet_Class4GasGiant = 215,
            Planet_Class5GasGiant = 216,
            Planet_GasGiantAmmoniaLife = 217,
            Planet_GasGiantWaterLife = 218,
            Planet_HeliumRichGasGiant = 219,
            Planet_WaterGiant = 220
        }
        public ClassTypes Class { get; set; } = ClassTypes.Default;
        public string ClassString { get; set; } = string.Empty;
        public string ClassDisplayString { get; set; } = string.Empty;

        public enum TerraformStates { Default, Terraformable, Terraformed }
        public TerraformStates TerraformState { get; set; }

        public enum AtmosphereTypes { Default, None, Water, Neon, NeonRich, MethaneRich, SulphurDioxide, SilicateVapour }

        public enum ReserveLevels { Default, Depleted, Low, Common, Major, Pristine }
        public ReserveLevels ReserveLevel { get; set; }

        public string StarSystem { get; set; } = string.Empty;
        public long SystemAdress { get; set; }
        public string Name { get; set; } = string.Empty;
        public int ID { get; set; }
        public double DistanceFromArrivalLS { get; set; }
        public string SubClass { get; set; }
        public string Atmosphere { get; set; }
        public string AtmosphereType { get; set; } // Enum, probably
        public string AtmosphereComposition { get; set; } // Array of Info
        public double Mass { get; set; } // StellarMass (Star) or MassEM (Planet)
        public double SurfaceGravity { get; set; }
        public double SurfaceTemperature { get; set; }
        public bool Landable { get; set; }
        public List<BodyMaterial> Materials { get; set; } = new List<BodyMaterial>();
        public List<BodyComposition> Composition { get; set; } = new List<BodyComposition>();
        public bool WasDiscovered { get; set; }
        public bool WasMapped { get; set; }
        public bool WasFootFalled { get; set; }

        // Stuff, that's currently not really interesting
        // public string Parents { get; set; } // Array of BodyType:BodyID pairs
        // public bool TidalLock { get; set; }
        // public double MassEM { get; set; }
        // public double SurfacePressure { get; set; }
        // public string Volcanism { get; set; }
        // public double Radius { get; set; }
        // public string AbsoluteMagnitude { get; set; }
        // public string RotationPeriod { get; set; }
        // public string AxialTilt { get; set; }
        // public double SemiMajorAxis { get; set; }
        // public double Eccentricity { get; set; }
        // public double OrbitalInclination { get; set; }
        // public double Periapsis { get; set; }
        // public double OrbitalPeriod { get; set; }
        // public double AscendingNode { get; set; }
        // public double MeanAnomaly { get; set; }
        // public string Luminosity { get; set; }
        // public string AgeMY { get; set; }
        // public string Rings { get; set; } // Array

    }
}
