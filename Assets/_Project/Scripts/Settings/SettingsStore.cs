using System;
using UnityEngine;

namespace PresidentSimulator.Settings
{
    public static class SettingsStore
    {
        private const string PrefsKey = "president-simulator.settings.v1";

        public static GameSettings Load() => FromJson(PlayerPrefs.GetString(PrefsKey, string.Empty));

        public static void Save(GameSettings settings)
        {
            PlayerPrefs.SetString(PrefsKey, ToJson(settings));
            PlayerPrefs.Save();
        }

        public static string ToJson(GameSettings settings) => JsonUtility.ToJson(settings);

        public static GameSettings FromJson(string json)
        {
            var settings = Parse(json) ?? new GameSettings();
            settings.Sanitize();
            return settings;
        }

        private static GameSettings Parse(string json)
        {
            if (string.IsNullOrEmpty(json))
                return null;

            try
            {
                return JsonUtility.FromJson<GameSettings>(json);
            }
            catch (ArgumentException)
            {
                return null;
            }
        }
    }
}
