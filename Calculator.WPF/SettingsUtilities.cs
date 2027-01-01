using System;
using System.Collections.Generic;

using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace Calculator.WPF
{
    public static class SettingsUtilities
    {
        public const string DefaultAngleMode = "rad";
        public const string DefaultRoundingMode = "halfup";
        public const string DefaultShowGridlines = "yes";
        public const string DefaultConstantPrecision = "default";
        public const string DefaultSaveBetweenSessions = "no";

        private static readonly string settingsPath =
            Path.Combine(AppContext.BaseDirectory, "settings.json");

        private static readonly Dictionary<string, string> settings = Load(); // loaded when this class is first used

        public static string ReadSetting(string name)
        {
            return settings[name];   //fast
        }

        public static void ChangeOneSetting(string name, string newValue)
        {
            settings[name] = newValue;
            Save();
        }

        public static void ChangeSettings(List<string> newSettings)
        {
            settings["AngleMode"] = newSettings[0];
            settings["RoundingMode"] = newSettings[1];
            settings["ShowGridlines"] = newSettings[2];
            settings["ConstantPrecision"] = newSettings[3];
            settings["SaveBetweenSessions"] = newSettings[4];
            Save();
        }

        public static void ReturnToDefaults()
        {
            ChangeSettings([DefaultAngleMode, DefaultRoundingMode, DefaultShowGridlines,
                        DefaultConstantPrecision, DefaultSaveBetweenSessions]);
        }

        private static Dictionary<string, string> Load()
        {
            var result = new Dictionary<string, string>
        {
            { "AngleMode", DefaultAngleMode },
            { "RoundingMode", DefaultRoundingMode },
            { "ShowGridlines", DefaultShowGridlines },
            { "ConstantPrecision", DefaultConstantPrecision },
            { "SaveBetweenSessions", DefaultSaveBetweenSessions }
        };

            if (File.Exists(settingsPath))
            {
                try
                {
                    var saved = JsonSerializer.Deserialize<Dictionary<string, string>>(File.ReadAllText(settingsPath));

                    if (saved != null)
                    {
                        foreach (var pair in saved)
                        {
                            result[pair.Key] = pair.Value;
                        }
                    }
                }
                catch
                {
                    // just incase file gets corupted
                }
            }

            return result;
        }

        private static void Save()
        {
            File.WriteAllText(settingsPath, JsonSerializer.Serialize(settings));
        }
    }
}

