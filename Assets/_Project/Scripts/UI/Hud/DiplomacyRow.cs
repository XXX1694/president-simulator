using System;
using PresidentSimulator.Diplomacy;
using PresidentSimulator.World;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PresidentSimulator.UI
{
    public sealed class DiplomacyRow : MonoBehaviour
    {
        private const float Range = 100f;

        [SerializeField] private UiPalette _palette;
        [SerializeField] private Button _button;
        [SerializeField] private Image _flag;
        [SerializeField] private TMP_Text _name;
        [SerializeField] private TMP_Text _value;
        [SerializeField] private Image _fill;
        [SerializeField] private Graphic _trade;
        [SerializeField] private Graphic _security;
        [SerializeField, Range(0f, 1f)] private float _missingAlpha = 0.18f;

        private CountryDefinition _country;

        public event Action<CountryDefinition> Picked;

        private void Awake() => _button.onClick.AddListener(() => Picked?.Invoke(_country));

        public void Show(CountryDefinition country, RelationState relation)
        {
            _country = country;
            _flag.sprite = country.Flag;
            _name.text = country.DisplayName;
            _value.text = Format.SignedInt(relation.Value);
            var tone = _palette.Tone(relation.Value, _palette.Gold);
            _value.color = tone;
            _fill.color = tone;
            _fill.fillAmount = (relation.Value + Range) / (Range * 2f);
            Mark(_trade, relation.HasTrade);
            Mark(_security, relation.HasSecurity);
            gameObject.SetActive(true);
        }

        public void Hide() => gameObject.SetActive(false);

        private void Mark(Graphic graphic, bool signed)
        {
            var color = signed ? _palette.GoldBright : _palette.TextDim;
            color.a = signed ? 1f : _missingAlpha;
            graphic.color = color;
        }
    }
}
