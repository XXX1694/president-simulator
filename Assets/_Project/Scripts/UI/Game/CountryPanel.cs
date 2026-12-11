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
        [SerializeField] private Image _flag;
        [SerializeField] private TMP_Text _name;
        [SerializeField] private Image _portrait;
        [SerializeField] private LeaderPortrait _livePortrait;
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
        [SerializeField] private Button _talks;
        [SerializeField] private Button _close;

        public event Action CloseRequested;
        public event Action TalksRequested;
        public event Action<bool> Toggled;

        public bool IsOpen => gameObject.activeSelf;

        private void Awake()
        {
            _close.onClick.AddListener(() => CloseRequested?.Invoke());
            _talks.onClick.AddListener(() => TalksRequested?.Invoke());
        }

        private void OnEnable() => Toggled?.Invoke(true);

        private void OnDisable() => Toggled?.Invoke(false);

        public void Show(CountryDefinition country, bool isNeighbor, int relation)
        {
            _flag.sprite = country.Flag;
            _name.text = country.DisplayName;
            _leader.text = country.LeaderName;
            _livePortrait.Show(country);
            _portrait.enabled = country.Portrait != null;
            _initial.enabled = country.Portrait == null;
            _initial.text = string.IsNullOrEmpty(country.LeaderName) ? string.Empty : country.LeaderName.Substring(0, 1);
            _leaderTitle.text = country.LeaderTitle;
            _capital.text = country.Capital;
            _population.text = Format.Millions(country.PopulationMillions);
            _character.text = country.Character;
            _focus.text = country.Focus;

            _relationBlock.SetActive(isNeighbor);
            _relationValue.text = Format.SignedInt(relation);
            _relationFill.fillAmount = (relation + RelationOffset) / RelationRange;
            _relationFill.color = relation < 0 ? _palette.Negative : _palette.Positive;
            gameObject.SetActive(true);
        }

        public void Hide() => gameObject.SetActive(false);
    }
}
