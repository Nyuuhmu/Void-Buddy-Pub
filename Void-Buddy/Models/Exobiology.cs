namespace Void_Buddy.Models {

    public class Exobiology {

        public string Name { get; set; } = string.Empty;

        public int Value { get; set; } = 0;

        public enum SpeciesTypes {
            Default = 0,
            Other = 1,
            Aleoids = 101,
            AmphoraPlants = 102,
            Anemone = 103,
            Bacterial = 104,
            BarkMounds = 105,
            Barnacles = 106,
            BrainTree = 107,
            Cactoid = 108,
            Clypeus = 109,
            Conchas = 110,
            CrystallineShard = 111,
            Electricae = 112,
            Fonticulus = 113,
            Fumerolas = 114,
            Fungoids = 115,
            Frutexa = 116,
            Osseus = 117,
            Recepta = 118,
            Shrubs = 119,
            SinuousTubers = 120,
            Stratum = 121,
            Tubus = 122,
            Tussocks = 123,
        }
        public SpeciesTypes Species { get; set; } = SpeciesTypes.Default;

    }
}
