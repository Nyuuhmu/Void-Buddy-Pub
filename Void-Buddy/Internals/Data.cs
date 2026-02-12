using Void_Buddy.Models;

namespace Void_Buddy.Internals {

    public class Data {

        public static List<BodyParameters> BodyParameters { get; private set; }
        public static List<ExobiologyParameters> ExobiologyParameters { get; private set; }

        // ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        // ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        public Data() {
            BodyParameters = FileUtility.ReadBodyParametersFile();
            ExobiologyParameters = FileUtility.ReadExobiologyParametersFile();
        }

        // ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        // ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        public static Dictionary<Body.ClassTypes, string> BodyClassImageSources = new Dictionary<Body.ClassTypes, string>() {
            { Body.ClassTypes.Default, "/resources/images/bodies/placeholderbody.png"},
            { Body.ClassTypes.Other, "/resources/images/bodies/placeholderbody.png"},
            { Body.ClassTypes.Star_O, "/resources/images/bodies/starbody.png"},
            { Body.ClassTypes.Star_B, "/resources/images/bodies/starbody.png"},
            { Body.ClassTypes.Star_A, "/resources/images/bodies/starbody.png"},
            { Body.ClassTypes.Star_F, "/resources/images/bodies/starbody.png"},
            { Body.ClassTypes.Star_G, "/resources/images/bodies/starbody.png"},
            { Body.ClassTypes.Star_K, "/resources/images/bodies/starbody.png"},
            { Body.ClassTypes.Star_M, "/resources/images/bodies/starbody.png"},
            { Body.ClassTypes.Star_L, "/resources/images/bodies/starbody.png"},
            { Body.ClassTypes.Star_T, "/resources/images/bodies/starbody.png"},
            { Body.ClassTypes.Star_Y, "/resources/images/bodies/starbody.png"},
            { Body.ClassTypes.Star_Proto, "/resources/images/bodies/starbody.png"},
            { Body.ClassTypes.Star_Carbon, "/resources/images/bodies/starbody.png"},
            { Body.ClassTypes.Star_WolfRayet, "/resources/images/bodies/starbody.png"},
            { Body.ClassTypes.Star_WhiteDrawf, "/resources/images/bodies/starbody.png"},
            { Body.ClassTypes.Star_NonSequence, "/resources/images/bodies/starbody.png"},
            { Body.ClassTypes.Planet_AmmoniaWorld, "/resources/images/bodies/earthlikebody.png"},
            { Body.ClassTypes.Planet_EarthlikeWorld, "/resources/images/bodies/earthlikebody.png"},
            { Body.ClassTypes.Planet_WaterWorld, "/resources/images/bodies/earthlikebody.png"},
            { Body.ClassTypes.Planet_WaterWorld_Terraformable, "/resources/images/bodies/earthlikebody.png"},
            { Body.ClassTypes.Planet_HighMetalContentBody, "/resources/images/bodies/planetbody.png"},
            { Body.ClassTypes.Planet_HighMetalContentBody_Terraformable, "/resources/images/bodies/planetbody.png"},
            { Body.ClassTypes.Planet_IcyBody, "/resources/images/bodies/planetbody.png"},
            { Body.ClassTypes.Planet_MetalRichBody, "/resources/images/bodies/planetbody.png"},
            { Body.ClassTypes.Planet_RockyBody, "/resources/images/bodies/planetbody.png"},
            { Body.ClassTypes.Planet_RockyBodyTerraformable, "/resources/images/bodies/planetbody.png"},
            { Body.ClassTypes.Planet_RockyIceBody, "/resources/images/bodies/planetbody.png"},
            { Body.ClassTypes.Planet_Class1GasGiant, "/resources/images/bodies/gasgiantbody.png"},
            { Body.ClassTypes.Planet_Class2GasGiant, "/resources/images/bodies/gasgiantbody.png"},
            { Body.ClassTypes.Planet_Class3GasGiant, "/resources/images/bodies/gasgiantbody.png"},
            { Body.ClassTypes.Planet_Class4GasGiant, "/resources/images/bodies/gasgiantbody.png"},
            { Body.ClassTypes.Planet_Class5GasGiant, "/resources/images/bodies/gasgiantbody.png"},
            { Body.ClassTypes.Planet_GasGiantAmmoniaLife, "/resources/images/bodies/gasgiantbody.png"},
            { Body.ClassTypes.Planet_GasGiantWaterLife, "/resources/images/bodies/gasgiantbody.png"},
            { Body.ClassTypes.Planet_HeliumRichGasGiant, "/resources/images/bodies/gasgiantbody.png"},
            { Body.ClassTypes.Planet_WaterGiant, "/resources/images/bodies/gasgiantbody.png"},
        };

        public static Dictionary<Exobiology.SpeciesTypes, string> ExobiologySpeciesImageSources = new Dictionary<Exobiology.SpeciesTypes, string>() {
            { Exobiology.SpeciesTypes.Default, "/resources/images/bodies/placeholderexobiology.png"},
            { Exobiology.SpeciesTypes.Other, "/resources/images/bodies/placeholderexobiology.png"},
            { Exobiology.SpeciesTypes.Aleoids, "/resources/images/bodies/placeholderexobiology.png"},
            { Exobiology.SpeciesTypes.AmphoraPlants, "/resources/images/bodies/placeholderexobiology.png"},
            { Exobiology.SpeciesTypes.Anemone, "/resources/images/bodies/placeholderexobiology.png"},
            { Exobiology.SpeciesTypes.Bacterial, "/resources/images/bodies/placeholderexobiology.png"},
            { Exobiology.SpeciesTypes.BarkMounds, "/resources/images/bodies/placeholderexobiology.png"},
            { Exobiology.SpeciesTypes.Barnacles, "/resources/images/bodies/placeholderexobiology.png"},
            { Exobiology.SpeciesTypes.BrainTree, "/resources/images/bodies/placeholderexobiology.png"},
            { Exobiology.SpeciesTypes.Cactoid, "/resources/images/bodies/placeholderexobiology.png"},
            { Exobiology.SpeciesTypes.Clypeus, "/resources/images/bodies/placeholderexobiology.png"},
            { Exobiology.SpeciesTypes.Conchas, "/resources/images/bodies/placeholderexobiology.png"},
            { Exobiology.SpeciesTypes.CrystallineShard, "/resources/images/bodies/placeholderexobiology.png"},
            { Exobiology.SpeciesTypes.Electricae, "/resources/images/bodies/placeholderexobiology.png"},
            { Exobiology.SpeciesTypes.Fonticulus, "/resources/images/bodies/placeholderexobiology.png"},
            { Exobiology.SpeciesTypes.Fumerolas, "/resources/images/bodies/placeholderexobiology.png"},
            { Exobiology.SpeciesTypes.Fungoids, "/resources/images/bodies/placeholderexobiology.png"},
            { Exobiology.SpeciesTypes.Frutexa, "/resources/images/bodies/placeholderexobiology.png"},
            { Exobiology.SpeciesTypes.Osseus, "/resources/images/bodies/placeholderexobiology.png"},
            { Exobiology.SpeciesTypes.Recepta, "/resources/images/bodies/placeholderexobiology.png"},
            { Exobiology.SpeciesTypes.Shrubs, "/resources/images/bodies/placeholderexobiology.png"},
            { Exobiology.SpeciesTypes.SinuousTubers, "/resources/images/bodies/placeholderexobiology.png"},
            { Exobiology.SpeciesTypes.Stratum, "/resources/images/bodies/placeholderexobiology.png"},
            { Exobiology.SpeciesTypes.Tubus, "/resources/images/bodies/placeholderexobiology.png"},
            { Exobiology.SpeciesTypes.Tussocks, "/resources/images/bodies/placeholderexobiology.png"},
        };


    }
}
