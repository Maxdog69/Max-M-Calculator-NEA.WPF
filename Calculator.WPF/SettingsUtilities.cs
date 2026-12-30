using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using static System.Runtime.InteropServices.JavaScript.JSType;
using System.Collections.Generic;

namespace Calculator.WPF
{
    public static class SettingsUtilities
    {

        public const string DefaultAngleMode = "rad";
        public const string DefaultRoundingMode = "halfup";
        public const string DefaultShowGridlines = "yes";
        public const string DefaultConstantPrecision = "default";


        private static readonly string settingsPath =
                Path.Combine(AppContext.BaseDirectory, "settings.json");

        public static string ReadSetting(string settingName)
        {
            return Load()[settingName]!.ToString();
        }

        public static void ChangeOneSetting(string setting, string newValue)
        {
            JsonNode json = Load();
            json[setting] = newValue;
            File.WriteAllText(settingsPath, json.ToString());
        }

        public static void ChangeSettings(List<string> newSettings)
        {
            JsonNode json = Load();
            json["AngleMode"] = newSettings[0];
            json["RoundingMode"] = newSettings[1];
            json["ShowGridlines"] = newSettings[2];
            json["ConstantPrecision"] = newSettings[3];
            json["SaveBetweenSessions"] = newSettings[4];
            File.WriteAllText(settingsPath, json.ToString());
        }

        public static void ReturnToDefaults()
        {
            ChangeSettings([DefaultAngleMode, DefaultRoundingMode, DefaultShowGridlines, DefaultConstantPrecision, "no"]);
        }

        private static JsonNode Load()
        {
            // First run: start from an empty object, then fill in the defaults
            if (!File.Exists(settingsPath))
            {
                File.WriteAllText(settingsPath, "{}");
                ReturnToDefaults();
            }
            return JsonNode.Parse(File.ReadAllText(settingsPath))!;
        }
    }
}
