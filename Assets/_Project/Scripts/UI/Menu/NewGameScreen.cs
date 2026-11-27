using System;
using PresidentSimulator.Simulation;
using PresidentSimulator.World;
using UnityEngine;
using UnityEngine.UI;

namespace PresidentSimulator.UI
{
    public sealed class NewGameScreen : MonoBehaviour
    {
        [SerializeField] private UiPalette _palette;
        [SerializeField] private ModalWindow _window;
        [SerializeField] private CountryDefinition[] _countries = Array.Empty<CountryDefinition>();
        [SerializeField] private Button[] _countryButtons = Array.Empty<Button>();
        [SerializeField] private Image[] _countryBorders = Array.Empty<Image>();
        [SerializeField] private Button[] _difficultyButtons = Array.Empty<Button>();
        [SerializeField] private Image[] _difficultyBorders = Array.Empty<Image>();
        [SerializeField] private Button _start;
        [SerializeField] private Button _back;

        private int _country;
        private Difficulty _difficulty = Difficulty.Normal;
        private Color _idleFill;

        public event Action<CountryDefinition, Difficulty> Started;
        public event Action<CountryDefinition> CountryPicked;

        public event Action Closed
        {
            add => _window.Closed += value;
            remove => _window.Closed -= value;
        }

        public bool IsOpen => _window.IsOpen;

        private void Awake()
        {
            _idleFill = _back.colors.normalColor;
            for (var i = 0; i < _countryButtons.Length; i++)
            {
                var index = i;
                _countryButtons[i].onClick.AddListener(() => PickCountry(index));
            }

            for (var i = 0; i < _difficultyButtons.Length; i++)
            {
                var level = (Difficulty)i;
                _difficultyButtons[i].onClick.AddListener(() => PickDifficulty(level));
            }

            _start.onClick.AddListener(() => Started?.Invoke(_countries[_country], _difficulty));
            _back.onClick.AddListener(Hide);
        }

        public void Show()
        {
            _window.Show();
            Refresh();
            CountryPicked?.Invoke(_countries[_country]);
        }

        public void Hide() => _window.Hide();

        private void PickCountry(int index)
        {
            _country = index;
            Refresh();
            CountryPicked?.Invoke(_countries[index]);
        }

        private void PickDifficulty(Difficulty difficulty)
        {
            _difficulty = difficulty;
            Refresh();
        }

        private void Refresh()
        {
            for (var i = 0; i < _countryBorders.Length; i++)
                Mark(_countryButtons[i], _countryBorders[i], i == _country);
            for (var i = 0; i < _difficultyBorders.Length; i++)
                Mark(_difficultyButtons[i], _difficultyBorders[i], i == (int)_difficulty);
        }

        private void Mark(Button button, Image border, bool selected)
        {
            border.color = selected ? _palette.Accent : _palette.GoldDim;
            var colors = button.colors;
            colors.normalColor = selected ? colors.highlightedColor : _idleFill;
            button.colors = colors;
        }
    }
}
