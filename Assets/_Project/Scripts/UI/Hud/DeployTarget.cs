using System;
using PresidentSimulator.World;
using UnityEngine;
using UnityEngine.UI;

namespace PresidentSimulator.UI
{
    public sealed class DeployTarget : MonoBehaviour
    {
        [SerializeField] private UiPalette _palette;
        [SerializeField] private Button _button;
        [SerializeField] private Image _flag;
        [SerializeField] private Image _frame;
        [SerializeField] private GameObject _troops;
        [SerializeField] private GlowPulse _glow;
        [SerializeField, Range(0f, 1f)] private float _idleAlpha = 0.25f;
        [SerializeField, Range(0f, 1f)] private float _allyAlpha = 0.4f;

        private CountryDefinition _country;

        public event Action<CountryDefinition> Picked;

        public CountryDefinition Country => _country;

        private void Awake() => _button.onClick.AddListener(() => Picked?.Invoke(_country));

        public void Show(CountryDefinition country, int relation, bool ally, bool selected, bool deployed)
        {
            _country = country;
            _flag.sprite = country.Flag;
            _flag.color = new Color(1f, 1f, 1f, ally ? _allyAlpha : 1f);
            var frame = selected ? _palette.Accent : _palette.Tone(relation, _palette.TextDim);
            frame.a = selected ? 1f : _idleAlpha;
            _frame.color = frame;
            _troops.SetActive(deployed);
            if (_glow != null && selected)
                _glow.Show(_palette.Accent);
            else if (_glow != null)
                _glow.Hide();
            gameObject.SetActive(true);
        }

        public void Hide() => gameObject.SetActive(false);
    }
}
