using System.IO;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml.Serialization;
using Microsoft.Xna.Framework.Input;

namespace NullSpace
{
    static class Setting
    {
        // General
        public static int MAXWIDTH = 1920;
        public static int MAXHEIGHT = 1080;
        public static float BRIGHTNESS = 1.0f;
        public static float SATURATION = 1.0f;
        public static string DISPLAYMODE = "Windowed";
        public static bool SKIPSPLASH = false;
        public static bool AUTOSAVE = false;
        // Audio
        public static float MUSICVOLUME = 1.0f;
        public static float SFXVOLUME;
        public static bool MUTEGAMEINBACKGROUND = true;
        // Advanced - Not shown in game
        public static int STARTINGX = -1;
        public static int STARTINGY = -1;
    }

    partial class NullSpace
    {
        // constants
        string SETTINGS_FILE_PATH = "settings.cfg";

        /* 
            Read settings/key assosciations from file, update settings object    
        */
        void LoadSettingsAndKeys()
        {
            // Load user settings
            string[] fileLines = { };
            try
            {
                fileLines = File.ReadAllLines(SETTINGS_FILE_PATH);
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
                    string keyName = settingTuple[0];

                    if (settingName.EndsWith("_1") || settingName.EndsWith("_2"))
                        keyName = keyName.Substring(0, keyName.Length - 2);

                    // used for helpful error message
                    currentSettingString = settingName;
                    currentValueString = valueString;
                    // get the key type
                    // its a setting
                    if (typeof(Setting).GetField(settingName) != null)
                    {
                        FieldInfo field = typeof(Setting).GetField(settingName);

                        if (settingName == "MAXWIDTH")
                        {
                            if (Convert.ToInt32(valueString) <= 640 || Convert.ToInt32(valueString) >= 8640)
                            {
                                //System.Windows.Forms.MessageBox.Show("Invalid Width: \"" + valueString + "\".");
                            }
                            valueString = Math.Min(Math.Max(640, Convert.ToInt32(valueString)), 8640).ToString();
                        }
                        else if (settingName == "MAXHEIGHT")
                        {
                            if (Convert.ToInt32(valueString) <= 480 || Convert.ToInt32(valueString) >= 8640)
                            {
                                //System.Windows.Forms.MessageBox.Show("Invalid Height: \"" + valueString + "\".");
                            }
                            valueString = Math.Min(Math.Max(480, Convert.ToInt32(valueString)), 8640).ToString();
                        }
                        else if (settingName == "BRIGHTNESS")
                        {
                            if (Convert.ToDouble(valueString) < 0.1)
                            {
                                valueString = "0.1";
                            }
                            if (Convert.ToDecimal(valueString) > 5)
                            {
                                valueString = "5";
                            }
                        }
                        else if (settingName == "SATURATION")
                        {
                            if (Convert.ToDouble(valueString) < 0.1)
                            {
                                valueString = "0.1";
                            }
                            if (Convert.ToDecimal(valueString) > 5)
                            {
                                valueString = "5";
                            }
                        }
                        else if (settingName == "PORT")
                        {
                            if (Convert.ToInt32(valueString) <= 1024 || Convert.ToInt32(valueString) >= 65535)
                            {
                                //System.Windows.Forms.MessageBox.Show("Invalid Port: \"" + valueString + "\", using 52525.");
                                valueString = "52525";
                            }
                        }
                        else if (settingName == "MUSICVOLUME")
                        {
                            if (Convert.ToDecimal(valueString) < 0)
                            {
                                valueString = "0";
                            }
                            if (Convert.ToDecimal(valueString) > 1)
                            {
                                valueString = "1";
                            }
                        }
                        else if (settingName == "SFXVOLUME")
                        {
                            if (Convert.ToDecimal(valueString) < 0)
                            {
                                valueString = "0";
                            }
                            if (Convert.ToDecimal(valueString) > 1)
                            {
                                valueString = "1";
                            }
                        }
                        else if (settingName == "MUTEBACKGROUND")
                        {
                            if (Convert.ToDecimal(valueString) == 1)
                            {
                                valueString = "true";
                            }
                            else
                            {
                                valueString = "false";
                            }
                        }
                        else if (settingName == "SKIPSPLASH")
                        {
                            if (Convert.ToDecimal(valueString) == 1)
                            {
                                valueString = "true";
                            }
                            else
                            {
                                valueString = "false";
                            }
                        }
                        else if (settingName == "SKIPSPLASH")
                        {
                            if (Convert.ToDecimal(valueString) == 1)
                            {
                                valueString = "true";
                            }
                            else
                            {
                                valueString = "false";
                            }
                        }
                        else if (settingName == "AUTOSAVE")
                        {
                            if (Convert.ToDecimal(valueString) == 1)
                            {
                                valueString = "true";
                            }
                            else
                            {
                                valueString = "false";
                            }
                        }

                        // try to cast the string value to the desired type
                        var value = Convert.ChangeType(valueString, field.FieldType);

                        // set the setting value
                        field.SetValue(null, value);
                    }
                    // its a keybinding
                    else if (keyName != "" && Enum.Parse(typeof(InputType), keyName) != null)
                    {
                        InputType command = (InputType)Enum.Parse(typeof(InputType), keyName);

                        // get the exiting handler
                        Control control = Controls.Where(control => control.Input == command).FirstOrDefault();

                        // parse the key                       
                        Keys value = (Keys)Enum.Parse(typeof(Keys), valueString);

                        if (settingName.EndsWith("_1"))
                            control.Key1 = value;
                        if (settingName.EndsWith("_2"))
                            control.Key2 = value;
                    }
                    // its ???
                    else
                        throw new NullReferenceException();
                }
                catch (Exception e)
                {
                    // field not found
                    if (e is NullReferenceException)
                    {
                        //System.Windows.Forms.MessageBox.Show("Unknown setting: \"" + currentSettingString + "\", ignoring it.");
                    }
                    else if (e is FormatException)
                    {
                        FieldInfo field = typeof(Setting).GetField(currentSettingString);
                        var value = field.GetValue(null);
                        //System.Windows.Forms.MessageBox.Show("Unsupported value: \"" + currentValueString + "\", for setting: \"" + currentSettingString + "\", using default value: \"" + value.ToString() + "\".");
                    }
                    else if (e is ArgumentException)
                    {
                        //System.Windows.Forms.MessageBox.Show("Unknown key: \"" + currentValueString + "\", ignoring binding entry for: \"" + currentSettingString + "\".");
                    }
                    //System.Windows.Forms.MessageBox.Show("Unknown exception: \n" + e.Message + "\n\nUsing default setting for \"" + currentSettingString + "\" .");
                }
            }
        }

        /* 
            Apply settings to our game window    
        */
        void ApplySettings()
        {
            // if in settings, read in any settings
            // if (Screens.UI_Settings.Elements.ContainsKey("Settings_entry_full2"))
            // {
            //     Button butt = (Button)Screens.UI_Settings.Elements["Settings_entry_full2"];
            //     Element mark = butt.GetChild("mark");
            //
            //     Button butt2 = (Button)Screens.UI_Settings.Elements["Settings_entry_bord2"];
            //     Element mark2 = butt2.GetChild("mark");
            //
            //     bool fullscreen = mark.Visible;
            //     bool borderless = mark2.Visible;
            //     
            //     if (fullscreen)
            //     {
            //         Setting.DISPLAYMODE = "Fullscreen";
            //     }
            //     else if (borderless)
            //     {
            //         Setting.DISPLAYMODE = "Borderless";
            //     }
            //     else
            //     {
            //         Setting.DISPLAYMODE = "Windowed";
            //     }
            // }
            
            // if (Screens.UI_Settings.Elements.ContainsKey("Settings_entry_backgroundBut"))
            // {
            //     Button butt = (Button)Screens.UI_Settings.Elements["Settings_entry_backgroundBut"];
            //     Element mark = butt.GetChild("mark");
            //
            //     Setting.MUTEGAMEINBACKGROUND = mark.Visible;
            // }
            
            // apply Width and Height
            graphicsManager.PreferredBackBufferWidth = WIDTH;
            graphicsManager.PreferredBackBufferHeight = HEIGHT;
            graphicsManager.SynchronizeWithVerticalRetrace = true;
            //IsFixedTimeStep = true
            //SynchronizeWithVerticalRetrace = true
            
            // display mode
            Window.IsBorderless = false;
            graphicsManager.IsFullScreen = false;
            //switch (Setting.DISPLAYMODE)
            //{
            //    case "Borderless":
            //        Window.IsBorderless = true;
            //        break;
            //    case "Fullscreen":
            //        graphicsManager.IsFullScreen = true;
            //    break;
            //    // windowed
            //}
            
            Setting.MUSICVOLUME = Math.Clamp(Setting.MUSICVOLUME, 0, 1);
            Setting.SFXVOLUME = Math.Clamp(Setting.SFXVOLUME, 0, 1);
            
            // always deny user to resize window
            Window.AllowUserResizing = false;
            
            // apply Cursor            
            IsMouseVisible = true;
            
            // apply settings
            graphicsManager.ApplyChanges();
            
            OnResize(new Object(), new EventArgs());
        }

        /*
        *  #
        *  # ==| Display |====
        *  #
        *  
        *  # Resolution (minimum 640x480)
        *  #
        *  #	DisplayWidth = 1920
        *  #	DisplayHeight = 1080
        *  
        *    DisplayWidth = 1920
        *    DisplayHeight = 1080
        *  
        *  # Sound Settings
        *  
        *      SFXVolume = 1
        *      MusicVolume = 0.75
        *      MuteBackground = 1
        *  
        *  # Starting Window Position 
        *  # 	use -1 to have the window centered on the axis
        *  
        *    StartingX = -1
        *    StartingY = -1
        *  
        *  # Options are: Windowed, Borderless, or Fullscreen
        *  
        *    DisplayMode = Windowed
        *  
        *  # Skip the opening sequence
        *  
        *    SkipSplash = 1
        *    AutoSave = 1
        *  
        *  # Keybindings
        *  
        */

        void SaveSettings()
        {
            List<string> config = new List<string>(); 
            config.Add("#");
            config.Add("# ==| Display |====");
            config.Add("#");
            config.Add("");
            config.Add("# Resolution (minimum 640x480)");
            config.Add("#");
            config.Add("#    MaxWidth = 1920");
            config.Add("#    MaxHeight = 1080");
            config.Add("");
            string MaxWidth = "    MaxWidth = " + Setting.MAXWIDTH;
            string MaxHeight = "    MaxHeight = " + Setting.MAXHEIGHT;
            config.Add(MaxWidth);
            config.Add(MaxHeight);

            config.Add("");
            config.Add("# Brightness/Contrast");
            config.Add("");
            string Brightness = "    Brightness = " + Setting.BRIGHTNESS.ToString("0.00");
            string Contrast = "    Saturation = " + Setting.SATURATION.ToString("0.00");
            config.Add(Brightness);
            config.Add(Contrast);

            config.Add("");
            config.Add("# Sound Settings");
            config.Add("");
            string SFXVolume = "    SFXVolume = " + Setting.SFXVOLUME.ToString("0.00");
            string MusicVolume = "    MusicVolume = " + Setting.MUSICVOLUME.ToString("0.00");
            string Background = "    MuteBackground = " + (Setting.MUTEGAMEINBACKGROUND ? "1" : "0");
            config.Add(SFXVolume);
            config.Add(MusicVolume);
            config.Add(Background);
            config.Add("");
            config.Add("# Starting Window Position ");
            config.Add("#     use -1 to have the window centered on the axis");
            config.Add("");
            string startingX = "    StartingX = " + Setting.STARTINGX;
            string startingY = "    StartingY = " + Setting.STARTINGY;
            config.Add(startingX);
            config.Add(startingY);
            config.Add("");
            config.Add("# Keybinds");
            config.Add("");
            for (int i = 0; i < Controls.Count; i++)
            {
                Control control = Controls[i];
                config.Add("    " + control.Input + "_1 = " + control.Key1);
                config.Add("    " + control.Input + "_2 = " + control.Key2);
            }

            File.WriteAllLines(SETTINGS_FILE_PATH, config);
        }
    }
}
