using System;
using Terraria.Localization;

namespace InfernumFables
{
    public static class InfernumIntroLocalizationHelper
    {
        public static bool TryGetIntroText(string introScreenKey, out string title, out string name)
        {
            title = "";
            name = "";

            if (string.IsNullOrWhiteSpace(introScreenKey))
                return false;

            string fullKey = $"Mods.InfernumMode.IntroScreen.{introScreenKey}.TextToDisplay";

            if (!Language.Exists(fullKey))
                return false;

            string raw = Language.GetTextValue(fullKey);
            if (string.IsNullOrWhiteSpace(raw))
                return false;

            string[] lines = raw
                .Replace("\r\n", "\n")
                .Replace('\r', '\n')
                .Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

            if (lines.Length == 0)
                return false;

            if (lines.Length == 1)
            {
                name = lines[0];
                return true;
            }

            title = lines[0];
            name = lines[1];
            return true;
        }
    }
}