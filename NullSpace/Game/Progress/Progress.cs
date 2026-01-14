using System.IO;
using System.Text.RegularExpressions;

namespace NullSpace
{
    public partial class NullSpace
    {
        public static class Flag
        {
            public static string FirstRun = "FIRSTRUN";
            public static string Exposition1 = "EXPOSITION1";
            public static string Exposition1Start = "EXPOSITION1START";
            public static string Exposition2 = "EXPOSITION2";
            public static string Debug = "DEBUG";
            public static string HideCursor = "HIDECURSOR";
            public static string InDialog = "INDIALOG";
            public static string InMenu = "INMENU";
            public static string InZoning = "INZONING";
            public static string MineCommissioned = "MINECOMMISSIONED";
            public static string CrafterCommissioned = "CRAFTERCOMMISSIONED";
            public static string PortalComissioned = "PORTALCOMISSIONED";
            public static string NullDirtFound = "NULLDIRTFOUND";
            public static string ResearchReady = "RESEARCHREADY";
            public static string PauseSim = "PAUSESIM";
            public static string LeybraxSmelted = "LEYBRAXSMELTED";
            public static string FlaskBuilt = "FLASKBUILT";
            public static string Chart1Found = "CHART1FOUND";
            public static string Chart2Found = "CHART2FOUND";
            public static string Chart3Found = "CHART3FOUND";
            public static string Chart4Found = "CHART4FOUND";
            public static string Chart5Found = "CHART5FOUND";
            public static string Chart6Found = "CHART6FOUND";
            public static string UpgradeSparkMade = "UPGRADESPARKMADE";
            public static string VimCommissioned = "VIMCOMMISSIONED";
        }

        static string PROGRESS_FILE_PATH = "flags.dtf";
        public static Dictionary<string, string> ProgressFlags = new Dictionary<string, string> {
            { Flag.FirstRun, "1" },
            { Flag.Exposition1, "0" },
            { Flag.Exposition2, "0" },
            { Flag.VimCommissioned, "0" },
            { Flag.LeybraxSmelted, "0" },
            { Flag.Chart1Found, "0" },
            { Flag.Chart2Found, "0" },
            { Flag.Chart3Found, "0" },
            { Flag.Chart4Found, "0" },
            { Flag.Chart5Found, "0" },
            { Flag.Chart6Found, "0" },
            { Flag.FlaskBuilt, "0" },
            { Flag.UpgradeSparkMade, "0" },
        };
        static Dictionary<string, bool> GlobalFlags = new Dictionary<string, bool>
        {
            { Flag.HideCursor, false },
            { Flag.Debug, false },
            { Flag.InMenu, false },
            { Flag.InDialog, false },
            { Flag.PauseSim, false },
            { Flag.InZoning, false }
        };

        static void SaveFlags()
        {
            using (StreamWriter file =
            new StreamWriter(PROGRESS_FILE_PATH))
            {
                // make it alphabetical
                List<string> keys = ProgressFlags.Keys.ToList();
                keys.Sort();

                foreach (string key in keys)
                {
                    string value = ProgressFlags[key];
                    file.WriteLine(key + " = " + value);
                }
            }
        }

        void LoadFlags()
        {
            // Load user settings
            string[] fileLines = { };
            try
            {
                fileLines = File.ReadAllLines(PROGRESS_FILE_PATH);
            }
            catch (Exception e)
            {
                if (e is FileNotFoundException)
                {
                    //System.Windows.Forms.MessageBox.Show("Could not find the settings file:\n\n" + e.Message + "\n\nUsing default settings.");
                }
                //System.Windows.Forms.MessageBox.Show("Unknown exception: \n" + e.Message + "\n\nUsing default settings.");
            }

            string currentSettingString = "", currentValueString = "";
            foreach (string line in fileLines)
            {
                try
                {
                    // remove all whitespace
                    string cleanLine = Regex.Replace(line, @"\s+", "");

                    // skip comment lines
                    if (cleanLine == "" || cleanLine.Substring(0, 1) == "#")
                        continue;

                    // parse the result into a pair
                    string[] settingTuple = cleanLine.Split('=');

                    // get the key/value
                    string settingName = settingTuple[0].ToUpper();
                    string valueString = settingTuple[1];
                    // if its a certain value thats not a process flag, capture it here
                    ProgressFlags[settingName] = valueString;
                }
                // used for helpful error message
                catch (Exception e)
                {
                    // field not found
                    if (e is NullReferenceException)
                    {
                    }
                    else if (e is FormatException)
                    {
                    }
                    else if (e is ArgumentException)
                    {
                    }
                }
            }
        }

        static bool GetFlagAsBool(string key)
        {
            key = key.ToUpper();
            
            if (ProgressFlags.ContainsKey(key))
                return ProgressFlags[key] == "True";

            return false;
        }

        static int GetFlagAsInt(string key)
        {
            key = key.ToUpper();
            
            if (ProgressFlags.ContainsKey(key))
                return Convert.ToInt16(ProgressFlags[key]);

            return 0;
        }

        static string GetFlag(string key)
        {
            key = key.ToUpper();
            
            if (ProgressFlags.ContainsKey(key))
                return ProgressFlags[key];

            return "";
        }

        static void SetFlag(string key, string value, bool saveProgress = false)
        {
            key = key.ToUpper();
            ProgressFlags[key] = value;
            
            if (saveProgress)
                SaveFlags();
        }

        static void SetFlag(string key, int value, bool saveProgress = false)
        {
            SetFlag(key, value.ToString(), saveProgress);
        }

        static void SetFlag(string key, bool value, bool saveProgress = false)
        {
            SetFlag(key, value.ToString(), saveProgress);
        }
    }
}
