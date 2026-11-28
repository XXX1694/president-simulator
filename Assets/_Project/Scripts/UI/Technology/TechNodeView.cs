using System;
using PresidentSimulator.Simulation;
using PresidentSimulator.Technology;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PresidentSimulator.UI
{
    public sealed class TechNodeView : MonoBehaviour
    {
        private const float LockedAlpha = 0.45f;

        [SerializeField] private TechDefinition _tech;
        [SerializeField] private UiPalette _palette;
        [SerializeField] private Button _button;
        [SerializeField] private Image _background;
        [SerializeField] private Image _border;
        [SerializeField] private Image _progress;
        [SerializeField] private TMP_Text _label;

        public event Action<TechDefinition> Clicked;

        public TechDefinition Tech => _tech;

        private void Awake() => _button.onClick.AddListener(() => Clicked?.Invoke(_tech));

        public void Bind(GameState state, BalanceConfig config)
        {
            var researched = TechRules.IsResearched(state, _tech);
            var available = TechRules.IsAvailable(state, _tech);
            var active = TechRules.IsActive(state, _tech);
            var points = TechRules.Points(state, _tech);

            _button.interactable = TechRules.CanSelect(state, _tech, config);
            _background.color = researched ? _palette.Gold : _palette.PanelLight;
            _border.color = active ? _palette.Accent : _palette.GoldDim;
            _progress.fillAmount = researched ? 0f : points / _tech.Cost;

            var status = researched
                ? TechTexts.Effects(_tech)
                : $"{Progress(state, config, points)}, {TechTexts.Effects(_tech)}";
            _label.text = $"{_tech.Title}\n<size=76%><alpha=#CC>{status}";
            _label.color = researched ? _palette.Background : _palette.Text;
            _label.alpha = researched || available ? 1f : LockedAlpha;
        }

        private string Progress(GameState state, BalanceConfig config, float points)
        {
            return TechRules.IsStarted(state, _tech)
                ? $"{Format.Decimal(points)} из {Format.Decimal(_tech.Cost)}"
                : $"казна {Format.SignedMoney(-TechRules.Cost(state, _tech, config))}";
        }
    }
}
