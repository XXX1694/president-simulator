using PresidentSimulator.Audio;
using PresidentSimulator.Globe;
using UnityEngine;
using UnityEngine.UI;

namespace PresidentSimulator.UI
{
    public sealed class MapLayerBar : MonoBehaviour
    {
        [SerializeField] private GlobeView _globe;
        [SerializeField] private Toggle _fills;
        [SerializeField] private HudIcon _fillsIcon;
        [SerializeField] private Toggle _labels;
        [SerializeField] private HudIcon _labelsIcon;
        [SerializeField] private Toggle _pins;
        [SerializeField] private HudIcon _pinsIcon;

        private void Awake()
        {
            _fills.onValueChanged.AddListener(on => Change(_fillsIcon, on, _globe.ShowFills));
            _labels.onValueChanged.AddListener(on => Change(_labelsIcon, on, _globe.ShowLabels));
            _pins.onValueChanged.AddListener(on => Change(_pinsIcon, on, _globe.ShowPins));
        }

        private void Start()
        {
            _fillsIcon.SetSelected(_fills.isOn);
            _labelsIcon.SetSelected(_labels.isOn);
            _pinsIcon.SetSelected(_pins.isOn);
        }

        public void ToggleFills() => _fills.isOn = !_fills.isOn;

        public void ToggleLabels() => _labels.isOn = !_labels.isOn;

        public void TogglePins() => _pins.isOn = !_pins.isOn;

        private static void Change(HudIcon icon, bool on, System.Action<bool> apply)
        {
            icon.SetSelected(on);
            apply(on);
            AudioDirector.Play(on ? SoundId.SwitchOn : SoundId.SwitchOff);
        }
    }
}
