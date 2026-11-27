using PresidentSimulator.Settings;
using UnityEngine;
using UnityEngine.UI;

namespace PresidentSimulator.UI
{
    [RequireComponent(typeof(CanvasScaler))]
    public sealed class UiScaleApplier : MonoBehaviour
    {
        [SerializeField] private CanvasScaler _scaler;
        [SerializeField] private Vector2 _baseResolution = new(1920f, 1080f);

        private void OnEnable()
        {
            SettingsService.Changed += Apply;
            Apply(SettingsService.Current);
        }

        private void OnDisable() => SettingsService.Changed -= Apply;

        private void Apply(GameSettings settings)
        {
            var scale = Mathf.Max(GameSettings.MinUiScale, settings.UiScale);
            _scaler.referenceResolution = _baseResolution / scale;
        }
    }
}
