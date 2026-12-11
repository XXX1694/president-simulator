using System;
using System.Collections.Generic;
using PresidentSimulator.Simulation;
using PresidentSimulator.Technology;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PresidentSimulator.UI
{
    public sealed class ResearchWidget : MonoBehaviour
    {
        private const float IdleBorderAlpha = 0.35f;

        [SerializeField] private UiPalette _palette;
        [SerializeField] private Button _button;
        [SerializeField] private Image _border;
        [SerializeField] private TMP_Text _call;
        [SerializeField] private GameObject _glow;
        [SerializeField] private ResearchRow[] _rows = Array.Empty<ResearchRow>();

        public event Action Clicked;

        private void Awake() => _button.onClick.AddListener(() => Clicked?.Invoke());

        public void SetCovered(bool covered)
        {
            if (this != null)
                gameObject.SetActive(!covered);
        }

        public void Bind(GameState state, IReadOnlyList<TechDefinition> techs, BalanceConfig config, float bonusPoints)
        {
            var waiting = !state.IsOver && !TechOutlook.HasActive(state, techs) && HasChoice(state, techs);
            _call.text = waiting ? TechTexts.ChooseResearch : string.Empty;
            _call.color = _palette.Warning;
            _glow.SetActive(waiting);
            _border.color = waiting ? _palette.Warning : new Color(_palette.GoldDim.r, _palette.GoldDim.g, _palette.GoldDim.b, IdleBorderAlpha);
            foreach (var row in _rows)
                row.Bind(TechOutlook.Focus(state, techs, row.Branch, config, bonusPoints));
        }

        private static bool HasChoice(GameState state, IReadOnlyList<TechDefinition> techs)
        {
            foreach (var tech in techs)
            {
                if (tech != null && TechRules.IsAvailable(state, tech))
                    return true;
            }

            return false;
        }
    }
}
