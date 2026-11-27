using PresidentSimulator.Settings;
using UnityEngine;
using UnityEngine.UIElements;

namespace PresidentSimulator.UI
{
    public static class PanelScaler
    {
        private static PanelSettings _runtimeSettings;
        private static Vector2Int _baseResolution;

        public static void Attach(UIDocument document)
        {
            if (_runtimeSettings == null)
                CreateRuntimeSettings(document.panelSettings);

            document.panelSettings = _runtimeSettings;
            Apply(SettingsService.Current);
        }

        private static void CreateRuntimeSettings(PanelSettings source)
        {
            _runtimeSettings = Object.Instantiate(source);
            _runtimeSettings.name = source.name;
            _baseResolution = source.referenceResolution;
            SettingsService.Changed -= Apply;
            SettingsService.Changed += Apply;
        }

        private static void Apply(GameSettings settings)
        {
            if (_runtimeSettings == null)
                return;

            var scale = Mathf.Max(GameSettings.MinUiScale, settings.UiScale);
            _runtimeSettings.referenceResolution = new Vector2Int(
                Mathf.RoundToInt(_baseResolution.x / scale),
                Mathf.RoundToInt(_baseResolution.y / scale));
        }
    }
}
