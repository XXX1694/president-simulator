using System.Text;
using PresidentSimulator.Simulation;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PresidentSimulator.UI
{
    public sealed class ApprovalPanel : MonoBehaviour
    {
        private const float HiddenThreshold = 0.05f;

        [SerializeField] private BalanceConfig _balance;
        [SerializeField] private Button _toggle;
        [SerializeField] private GameObject _panel;
        [SerializeField] private TMP_Text _labels;
        [SerializeField] private TMP_Text _values;
        [SerializeField] private TMP_Text _goal;

        public bool IsOpen => _panel.activeSelf;

        private void Awake()
        {
            _toggle.onClick.AddListener(() => _panel.SetActive(!_panel.activeSelf));
            _panel.SetActive(false);
        }

        public void Hide() => _panel.SetActive(false);

        public void Bind(TurnResolver resolver, GameState state)
        {
            var labels = new StringBuilder();
            var values = new StringBuilder();
            foreach (var factor in resolver.ApprovalBreakdown(state))
            {
                if (factor.Kind != ApprovalFactorKind.Base && Mathf.Abs(factor.Value) < HiddenThreshold)
                    continue;

                labels.AppendLine(Label(factor.Kind));
                values.AppendLine(factor.Kind == ApprovalFactorKind.Base ? Format.Points(factor.Value) : Format.SignedPoints(factor.Value));
            }

            _labels.text = labels.ToString().TrimEnd();
            _values.text = values.ToString().TrimEnd();
            _goal.text = $"Цель {Format.Points(resolver.Forecast(state).ApprovalTarget)}%, на выборах нужно {Format.Points(_balance.ReelectionApproval)}%";
        }

        private static string Label(ApprovalFactorKind kind) => kind switch
        {
            ApprovalFactorKind.Base => "База",
            ApprovalFactorKind.Social => "Соцсфера",
            ApprovalFactorKind.Taxes => "Налоги",
            ApprovalFactorKind.Growth => "Рост экономики",
            ApprovalFactorKind.Debt => "Долг",
            ApprovalFactorKind.Deficit => "Дефицит",
            ApprovalFactorKind.Security => "Безопасность",
            ApprovalFactorKind.Fatigue => "Усталость избирателей",
            ApprovalFactorKind.Science => "Наука",
            ApprovalFactorKind.Laws => "Законы",
            _ => string.Empty
        };
    }
}
