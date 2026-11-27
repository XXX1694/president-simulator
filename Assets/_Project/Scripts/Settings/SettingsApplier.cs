using UnityEngine;

namespace PresidentSimulator.Settings
{
    public static class SettingsApplier
    {
        private const int VSyncEveryFrame = 1;
        private const int VSyncOff = 0;

        public static void Apply(GameSettings settings)
        {
            AudioListener.volume = settings.MasterVolume;
            QualitySettings.vSyncCount = settings.VSync ? VSyncEveryFrame : VSyncOff;
            ApplyDisplay(settings);
        }

        private static void ApplyDisplay(GameSettings settings)
        {
            if (Application.isEditor)
                return;

            var mode = settings.Fullscreen ? FullScreenMode.FullScreenWindow : FullScreenMode.Windowed;
            var hasResolution = settings.ResolutionWidth > 0 && settings.ResolutionHeight > 0;
            var width = hasResolution ? settings.ResolutionWidth : Screen.currentResolution.width;
            var height = hasResolution ? settings.ResolutionHeight : Screen.currentResolution.height;
            Screen.SetResolution(width, height, mode);
        }
    }
}
