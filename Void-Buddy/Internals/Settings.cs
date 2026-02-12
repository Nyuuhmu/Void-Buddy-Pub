using System.Text.Json.Serialization;

namespace Void_Buddy.Internals {
    public class Settings {

        public bool DEBUG_OUTPUT_ENABLED { get; set; } = false;

        // ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        // ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        [JsonPropertyName("ED_LOGFILE_LOCATION")]
        public string ED_LOGFILE_LOCATION { get; set; } = string.Empty;

        // ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        // ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        [JsonPropertyName("GENERAL_COLOR_DRAG")]
        public string GENERAL_COLOR_DRAG { get; set; } = "#8a2be2";

        [JsonPropertyName("GENERAL_COLOR_ACCENT")]
        public string GENERAL_COLOR_ACCENT { get; set; } = "#ff7100";

        [JsonPropertyName("GENERAL_COLOR_ACCENT_FADED")]
        public string GENERAL_COLOR_ACCENT_FADED { get; set; } = "#ffa761";

        [JsonPropertyName("GENERAL_COLOR_HIGHLIGHT")]
        public string GENERAL_COLOR_HIGHLIGHT { get; set; } = "#ff0000";

        [JsonPropertyName("GENERAL_COLOR_INACTIVE")]
        public string GENERAL_COLOR_INACTIVE { get; set; } = "#3F3F3F";

        // ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        // ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        [JsonPropertyName("WATCHER_MANUALCHECKTIMER_INTERVALMS")]
        public int WATCHER_MANUALCHECKTIMER_INTERVALMS { get; set; } = 1000;


        // ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        // ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        [JsonPropertyName("SCANINFO_OPEN")]
        public bool SCANINFO_OPEN { get; set; } = false;

        [JsonPropertyName("SCANINFO_WINDOW_SCALE")]
        public double SCANINFO_WINDOW_SCALE { get; set; } = 1.0;

        [JsonPropertyName("SCANINFO_WINDOW_XPOSITION")]
        public int SCANINFO_WINDOW_XPOSITION { get; set; } = -1;

        [JsonPropertyName("SCANINFO_WINDOW_YPOSITION")]
        public int SCANINFO_WINDOW_YPOSITION { get; set; } = -1;

        [JsonPropertyName("SCANINFO_ANIMATIONTIMER_VISIBILITY_DURATIONMS")]
        public int SCANINFO_ANIMATIONTIMER_VISIBILITY_DURATIONMS { get; set; } = 15000;

        [JsonPropertyName("SCANINFO_HIGHLIGHT_BODY_MINVALUE")]
        public int SCANINFO_HIGHLIGHT_BODY_MINVALUE { get; set; } = 100000;

        [JsonPropertyName("SCANINFO_HIGHLIGHT_EXOBIOLOGY_MINVALUE")]
        public int SCANINFO_HIGHLIGHT_EXOBIOLOGY_MINVALUE { get; set; } = 5000000;

        // ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        // ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        [JsonPropertyName("SCANLOG_OPEN")]
        public bool SCANLOG_OPEN { get; set; } = false;

        [JsonPropertyName("SCANLOG_WINDOW_SCALE")]
        public double SCANLOG_WINDOW_SCALE { get; set; } = 1.0;

        [JsonPropertyName("SCANLOG_WINDOW_XPOSITION")]
        public int SCANLOG_WINDOW_XPOSITION { get; set; } = -1;

        [JsonPropertyName("SCANLOG_WINDOW_YPOSITION")]
        public int SCANLOG_WINDOW_YPOSITION { get; set; } = -1;

        [JsonPropertyName("SCANLOG_MODE_POI")]
        public bool SCANLOG_MODE_POI { get; set; } = true;

        [JsonPropertyName("SCANLOG_CAPACITY")]
        public int SCANLOG_CAPACITY { get; set; } = 3;

        [JsonPropertyName("SCANLOG_BODY_MINVALUE")]
        public int SCANLOG_BODY_MINVALUE { get; set; } = 100000;

        [JsonPropertyName("SCANLOG_EXOBIOLOGY_MINVALUE")]
        public int SCANLOG_EXOBIOLOGY_MINVALUE { get; set; } = 5000000;

    }
}
