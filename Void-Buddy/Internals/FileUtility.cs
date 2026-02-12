using System.IO;
using System.Text.Json;
using Void_Buddy.Models;

namespace Void_Buddy.Internals {

    public class FileUtility {

        public static string WorkingDirectory { get; } = Directory.GetCurrentDirectory();

        // ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        // ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        private static string JournalFileLocation => Path.Combine(WorkingDirectory, "Journal.json");
        private static string SettingsFileLocation => Path.Combine(WorkingDirectory, "Settings.json");
        private static string BodyParametersFileLocation => Path.Combine(WorkingDirectory, "Resources", "BodyParameters.csv");
        private static string ExobiologyParametersFileLocation => Path.Combine(WorkingDirectory, "Resources", "ExobiologyParameters.csv");

        private static string ExplorationLogFileLocation => Path.Combine(WorkingDirectory, "Exploration.log");

        // ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        // ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        /// <summary>
        /// Logfile Location Validation Checks
        /// Normal -> Checks if the provided Location has any .log or .json Files.
        /// Strict -> Performs all normal checks and additionally checks if Elite Dangerous Files are present.
        /// </summary>
        /// <returns>bool, whether or not the Location is valid.</returns>
        public static bool ValidateLogfileLocation(string _location, bool _strict) {
            if (!Directory.Exists(_location)) {
                Logger.DebugMessage($"Logfile Location Validation: Directory not found.", Logger.MessageTypes.Error);
                return false;
            }

            DirectoryInfo directory = new DirectoryInfo(_location);

            bool logExists = directory.GetFiles("*.log").Any();
            bool jsonExists = directory.GetFiles("*.json").Any();

            if (logExists || jsonExists) {
                if (!_strict) {
                    Logger.DebugMessage($"Logfile Location Validation: Normal: 'true'", Logger.MessageTypes.Information);
                    return true;
                }

                bool backpackExists = directory.GetFiles("*.json").Select(x => x.Name.ToLower().Contains("backpack")).Any();
                bool journalExists = directory.GetFiles("*.log").Select(x => x.Name.ToLower().Contains("journal")).Any();

                if (backpackExists && journalExists) {
                    Logger.DebugMessage($"Logfile Location Validation: Normal: 'true', Strict: 'true'", Logger.MessageTypes.Information);
                    return true;
                } else {
                    Logger.DebugMessage($"Logfile Location Validation: Normal: 'true', Strict: 'false'", Logger.MessageTypes.Error);
                    return false;
                }
            }

            Logger.DebugMessage($"Logfile Location Validation: Normal: 'false'", Logger.MessageTypes.Error);
            return false;
        }

        // ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        // ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        /// <summary>
        /// Attempts to read an existing Journal .json File, or creates and saves a new one.
        /// </summary>
        /// <returns>Journal</returns>
        public static Journal ReadJournalFile() {
            if (File.Exists(JournalFileLocation)) {
                try {
                    string json = string.Empty;
                    using (StreamReader sr = new StreamReader(JournalFileLocation)) {
                        json = sr.ReadToEnd();
                    }

                    Journal? journal = JsonSerializer.Deserialize<Journal>(json,
                    new JsonSerializerOptions { IncludeFields = true, PropertyNameCaseInsensitive = true });

                    if (journal != null) return journal;
                } catch { Logger.DebugMessage($"Unable to read Journal File at '{JournalFileLocation}'!", Logger.MessageTypes.Error); }
            };

            // Initialize new Journal
            Journal defaultJournal = new Journal();
            WriteJournalFile(defaultJournal);
            return defaultJournal;
        }

        /// <summary>
        /// Writes the provided Journal Data to a File.
        /// </summary>
        public static void WriteJournalFile(Journal _journal) {
            if (!Directory.Exists(WorkingDirectory)) {
                Logger.DebugMessage($"Unable to write Journal File! Directory '{WorkingDirectory}' not found!", Logger.MessageTypes.Error);
                return;
            };

            string json = JsonSerializer.Serialize(_journal,
                new JsonSerializerOptions { IncludeFields = true, PropertyNameCaseInsensitive = true, WriteIndented = true });

            try {
                using (StreamWriter sw = new StreamWriter(JournalFileLocation)) {
                    sw.Write(json);
                    Logger.DebugMessage($"Saved '{JournalFileLocation}'!", Logger.MessageTypes.Information);
                }
            } catch { Logger.DebugMessage($"Something went wrong when writing to the Journal File at '{JournalFileLocation}'!", Logger.MessageTypes.Error); }
        }

        // ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        // ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        /// <summary>
        /// Attempts to read an existing Settings .json File, or creates and saves a new one.
        /// </summary>
        /// <returns>Settings</returns>
        public static Settings ReadSettingsFile() {
            if (File.Exists(SettingsFileLocation)) {
                try {
                    string json = string.Empty;
                    using (StreamReader sr = new StreamReader(SettingsFileLocation)) {
                        json = sr.ReadToEnd();
                    }

                    Settings? settings = JsonSerializer.Deserialize<Settings>(json,
                    new JsonSerializerOptions { IncludeFields = true, PropertyNameCaseInsensitive = true });

                    if (settings != null) return settings;
                } catch { Logger.DebugMessage($"Unable to read Settings File at '{SettingsFileLocation}'!", Logger.MessageTypes.Error); }
            }
            ;

            // Initialize new Settings
            Settings defaultSettings = new Settings();
            WriteSettingsFile(defaultSettings);
            return defaultSettings;
        }

        /// <summary>
        /// Writes the provided Settings Data to a File.
        /// </summary>
        public static void WriteSettingsFile(Settings _settings) {
            if (!Directory.Exists(WorkingDirectory)) {
                Logger.DebugMessage($"Unable to write Settings File! Directory '{WorkingDirectory}' not found!", Logger.MessageTypes.Error);
                return;
            };

            string json = JsonSerializer.Serialize(_settings,
                new JsonSerializerOptions { IncludeFields = true, PropertyNameCaseInsensitive = true, WriteIndented = true });

            try {
                using (StreamWriter sw = new StreamWriter(SettingsFileLocation)) {
                    sw.Write(json);
                    Logger.DebugMessage($"Saved '{SettingsFileLocation}'!", Logger.MessageTypes.Information);
                }
            } catch { Logger.DebugMessage($"Something went wrong when writing to the Settings File at '{SettingsFileLocation}'!", Logger.MessageTypes.Error); }
        }

        // ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        // ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        /// <summary>
        /// Attempts to read the bodyparameters.csv File and creates an Object, or creates a new Object.
        /// Values inside the File taken from https://elite-dangerous.fandom.com/wiki/Explorer#Scan_Values and https://forums.frontier.co.uk/threads/exploration-value-formulae.232000/
        /// </summary>
        /// <returns>List of BodyParameters.</returns>
        public static List<BodyParameters> ReadBodyParametersFile() {
            if (File.Exists(BodyParametersFileLocation)) {
                var lines = File.ReadAllLines(BodyParametersFileLocation).Skip(1).Select(x => x.Split(","));

                List<BodyParameters> bps = new List<BodyParameters>();

                foreach (var line in lines) {
                    bps.Add(new BodyParameters() {
                        Class = (Body.ClassTypes)int.Parse(line[0]),
                        ClassString = line[1],
                        ClassDisplayString = line[2],
                        BaseValue = int.Parse(line[3]),
                        TerraformValue = int.Parse(line[4]),
                        Landable = bool.Parse(line[5]),
                    });
                }

                return bps;
            }

            return new List<BodyParameters>();
        }

        /// <summary>
        /// Attempts to read the ExobiologyParameters.csv File and creates a new Object.
        /// Values inside the File taken from https://docs.google.com/spreadsheets/d/15lqZtqJk7B2qUV5Jb4tlnst6i1B7pXlAUzQnacX64Kc/edit?gid=0#gid=0
        /// </summary>
        /// <returns>List of ExobiologyParameters.</returns>
        public static List<ExobiologyParameters> ReadExobiologyParametersFile() {
            if (File.Exists(ExobiologyParametersFileLocation)) {
                var lines = File.ReadAllLines(ExobiologyParametersFileLocation).Skip(1).Select(x => x.Split(","));

                List<ExobiologyParameters> eps = new List<ExobiologyParameters>();

                foreach (var line in lines) {
                    eps.Add(new ExobiologyParameters() {
                        Species = (Exobiology.SpeciesTypes)int.Parse(line[0]),
                        SpeciesString = line[1],
                        SpeciesDisplayString = line[2],
                        Value = int.Parse(line[3]),
                    });
                }

                return eps;
            }

            return new List<ExobiologyParameters>();
        }

        // ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        // ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        /// <summary>
        /// Writes the provided Entry into the Exploration Log.
        /// Creates the Exploration Log if none exists within the WorkingDirectory yet.
        /// </summary>
        public static void WriteToExplorationLog(string _entry) {
            if (!File.Exists(ExplorationLogFileLocation)) {
                FileStream fs = File.Create(ExplorationLogFileLocation);
                fs.Close();
            }

            File.AppendAllText(ExplorationLogFileLocation, $"[{DateTimeOffset.UtcNow}] {_entry}{Environment.NewLine}");
        }

    }
}
