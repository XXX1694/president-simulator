using System;
using System.Collections.Generic;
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
        [SerializeField] private MapDefinition _map;
        [SerializeField] private CountryOption _countryTemplate;
        [SerializeField] private Button[] _difficultyButtons = Array.Empty<Button>();
        [SerializeField] private Image[] _difficultyBorders = Array.Empty<Image>();
        [SerializeField] private Button _start;
        [SerializeField] private Button _back;

        private readonly List<CountryDefinition> _countries = new();
        private readonly List<CountryOption> _options = new();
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
            CreateCountryOptions();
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

        public void Begin() => UiSubmit.TryPress(_start);

        public void PressDifficulty(int index)
        {
            if (index >= 0 && index < _difficultyButtons.Length)
                UiSubmit.TryPress(_difficultyButtons[index]);
        }

        private void CreateCountryOptions()
        {
            _countryTemplate.gameObject.SetActive(false);
            _countries.AddRange(_map.PlayableCountries());
            for (var i = 0; i < _countries.Count; i++)
            {
                var index = i;
                var option = Instantiate(_countryTemplate, _countryTemplate.transform.parent);
                option.Bind(_countries[i]);
                option.Button.onClick.AddListener(() => PickCountry(index));
                option.gameObject.SetActive(true);
                _options.Add(option);
            }
        }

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
            for (var i = 0; i < _options.Count; i++)
                Mark(_options[i].Button, _options[i].Border, i == _country);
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
