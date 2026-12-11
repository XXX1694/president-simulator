using System;
using UnityEngine;

namespace PresidentSimulator.Settings
{
    public static class SettingsService
    {
        public static event Action<GameSettings> Changed;

        public static GameSettings Current { get; private set; } = new();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Initialize()
        {
            Changed = null;
            Current = SettingsStore.Load();
            SettingsApplier.Apply(Current);
        }

        public static void Update(GameSettings settings)
        {
            settings.Sanitize();
            Current = settings;
            SettingsStore.Save(settings);
            SettingsApplier.Apply(settings);
            Changed?.Invoke(settings);
        }

        public static void ResetToDefaults() => Update(new GameSettings { KeyBindings = Current.KeyBindings });
    }
}
