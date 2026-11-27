using System;
using PresidentSimulator.World;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PresidentSimulator.UI
{
    public sealed class CountryPanel : MonoBehaviour
    {
        private const float RelationRange = 200f;
        private const float RelationOffset = 100f;

        [SerializeField] private UiPalette _palette;
        [SerializeField] private Image _swatch;
        [SerializeField] private TMP_Text _name;
        [SerializeField] private TMP_Text _initial;
        [SerializeField] private TMP_Text _leader;
        [SerializeField] private TMP_Text _leaderTitle;
        [SerializeField] private TMP_Text _capital;
        [SerializeField] private TMP_Text _population;
        [SerializeField] private TMP_Text _character;
        [SerializeField] private TMP_Text _focus;
        [SerializeField] private GameObject _relationBlock;
        [SerializeField] private TMP_Text _relationValue;
        [SerializeField] private Image _relationFill;
        [SerializeField] private Button _close;

        public event Action CloseRequested;

        public bool IsOpen => gameObject.activeSelf;

        private void Awake() => _close.onClick.AddListener(() => CloseRequested?.Invoke());

        public void Show(CountryDefinition country, bool isPlayer)
        {
            _swatch.color = country.MapColor;
            _name.text = country.DisplayName;
            _leader.text = country.LeaderName;
            _initial.text = string.IsNullOrEmpty(country.LeaderName) ? string.Empty : country.LeaderName.Substring(0, 1);
            _leaderTitle.text = country.LeaderTitle;
            _capital.text = country.Capital;
            _population.text = Format.Millions(country.PopulationMillions);
            _character.text = country.Character;
            _focus.text = country.Focus;

            var relation = country.InitialRelation;
            _relationBlock.SetActive(!isPlayer);
            _relationValue.text = (relation > 0 ? "+" : string.Empty) + relation;
            _relationFill.fillAmount = (relation + RelationOffset) / RelationRange;
            _relationFill.color = relation < 0 ? _palette.Negative : _palette.Positive;
            gameObject.SetActive(true);
        }

        public void Hide() => gameObject.SetActive(false);
    }
}
