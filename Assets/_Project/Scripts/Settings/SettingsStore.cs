using System;
using UnityEngine;

namespace PresidentSimulator.Settings
{
    public static class SettingsStore
    {
        private const string PrefsKey = "president-simulator.settings.v1";

        public static GameSettings Load()
        {
            var json = PlayerPrefs.GetString(PrefsKey, string.Empty);
            var settings = Parse(json) ?? new GameSettings();
            settings.Sanitize();
            return settings;
        }

        public static void Save(GameSettings settings)
        {
            PlayerPrefs.SetString(PrefsKey, JsonUtility.ToJson(settings));
            PlayerPrefs.Save();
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
