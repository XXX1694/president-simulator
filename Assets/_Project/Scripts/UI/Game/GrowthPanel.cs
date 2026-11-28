using System;
using System.Text;
using PresidentSimulator.Economy;
using PresidentSimulator.Simulation;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PresidentSimulator.UI
{
    public sealed class GrowthPanel : MonoBehaviour
    {
        private const float HiddenThreshold = 0.00005f;

        [SerializeField] private BalanceConfig _balance;
        [SerializeField] private Button _toggle;
        [SerializeField] private GameObject _panel;
        [SerializeField] private TMP_Text _labels;
        [SerializeField] private TMP_Text _values;
        [SerializeField] private TMP_Text _note;

        public event Action Opened;

        public bool IsOpen => _panel.activeSelf;

        private void Awake()
        {
            _toggle.onClick.AddListener(Toggle);
            _panel.SetActive(false);
        }

        public void Hide() => _panel.SetActive(false);

        public void Bind(TurnResolver resolver, GameState state)
        {
            var labels = new StringBuilder();
            var values = new StringBuilder();
            var total = 0f;
            foreach (var factor in resolver.GrowthBreakdown(state))
            {
                total += factor.Value;
                if (factor.Kind != GrowthFactorKind.Base && Mathf.Abs(factor.Value) < HiddenThreshold)
                    continue;

                labels.AppendLine(GrowthTexts.Label(factor.Kind));
                values.AppendLine(Format.SignedPercentage(factor.Value));
            }

            _labels.text = labels.ToString().TrimEnd();
            _values.text = values.ToString().TrimEnd();
            var market = MarketTexts.Describe(MarketRules.Phase(state, _balance), MarketRules.IsRising(state, _balance));
            _note.text = $"Итог {Format.SignedPercentage(total)} · Мировой рынок: {market}";
        }

        private void Toggle()
        {
            var open = !_panel.activeSelf;
            _panel.SetActive(open);
            if (open)
                Opened?.Invoke();
        }
    }
}
