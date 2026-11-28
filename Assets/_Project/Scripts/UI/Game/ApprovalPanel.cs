using System;
using System.Collections.Generic;
using System.Text;
using PresidentSimulator.Economy;
using PresidentSimulator.Simulation;
using PresidentSimulator.Society;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PresidentSimulator.UI
{
    public sealed class ApprovalPanel : MonoBehaviour
    {
        private const float HiddenThreshold = 0.05f;
        private const float MaxStat = 100f;

        [SerializeField] private BalanceConfig _balance;
        [SerializeField] private UiPalette _palette;
        [SerializeField] private Button _toggle;
        [SerializeField] private GameObject _panel;
        [SerializeField] private TMP_Text _labels;
        [SerializeField] private TMP_Text _values;
        [SerializeField] private TMP_Text _goal;
        [SerializeField] private GroupRow[] _groups = Array.Empty<GroupRow>();

        public event Action Opened;

        public bool IsOpen => _panel.activeSelf;

        private void Awake()
        {
            _toggle.onClick.AddListener(Toggle);
            _panel.SetActive(false);
        }

        public void Hide() => _panel.SetActive(false);

        public void Bind(TurnResolver resolver, GameState state, IReadOnlyList<SocialGroupDefinition> groups)
        {
            var labels = new StringBuilder();
            var values = new StringBuilder();
            foreach (var factor in resolver.ApprovalBreakdown(state))
            {
                if (factor.Kind != ApprovalFactorKind.Base && Mathf.Abs(factor.Value) < HiddenThreshold)
                    continue;

                labels.AppendLine(factor.Kind == ApprovalFactorKind.Taxes ? TaxLabel(state) : Label(factor.Kind));
                values.AppendLine(factor.Kind == ApprovalFactorKind.Base ? Format.Points(factor.Value) : Format.SignedPoints(factor.Value));
            }

            _labels.text = labels.ToString().TrimEnd();
            _values.text = values.ToString().TrimEnd();
            _goal.text = $"Цель {Format.Points(resolver.Forecast(state).ApprovalTarget)}% · Выборы {Format.Points(ElectionRules.Score(state, _balance))}% из {Format.Points(_balance.ReelectionApproval)}%";
            ShowGroups(state, groups);
        }

        private string TaxLabel(GameState state)
        {
            var habit = Format.Percentage(MacroRules.HabitualTax(state, _balance));
            var label = Label(ApprovalFactorKind.Taxes);
            return habit == Format.Percentage(state.Policy.TaxRate) ? label : $"{label} (привычка {habit})";
        }

        private void Toggle()
        {
            var open = !_panel.activeSelf;
            _panel.SetActive(open);
            if (open)
                Opened?.Invoke();
        }

        private void ShowGroups(GameState state, IReadOnlyList<SocialGroupDefinition> groups)
        {
            for (var i = 0; i < _groups.Length; i++)
            {
                var group = groups != null && i < groups.Count ? groups[i] : null;
                if (group == null)
                {
                    _groups[i].Hide();
                    continue;
                }

                var approval = SocietyRules.Approval(state, group);
                var mood = SocietyRules.Mood(state, group, _balance);
                _groups[i].Show(group.Title, Format.Points(approval) + "%", approval / MaxStat, Tone(mood), Effect(group, mood));
            }
        }

        private Color Tone(GroupMood mood) => mood switch
        {
            GroupMood.Support => _palette.Positive,
            GroupMood.Discontent => _palette.Negative,
            _ => _palette.Text
        };

        private static string Effect(SocialGroupDefinition group, GroupMood mood)
        {
            if (mood == GroupMood.Neutral)
                return string.Empty;

            var influence = mood == GroupMood.Support ? group.Support : group.Discontent;
            var parts = new List<string>();
            if (influence.Growth != 0f)
                parts.Add("рост " + Format.SignedPercentage(influence.Growth));
            if (influence.Approval != 0f)
                parts.Add("рейтинг " + Format.SignedCompact(influence.Approval));
            if (influence.Army != 0f)
                parts.Add("армия " + Format.SignedCompact(influence.Army));
            if (influence.Research != 0f)
                parts.Add("наука " + Format.SignedCompact(influence.Research));
            return string.Join(", ", parts);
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
            ApprovalFactorKind.Inflation => "Инфляция",
            ApprovalFactorKind.Unemployment => "Безработица",
            ApprovalFactorKind.Society => "Общество",
            ApprovalFactorKind.Reserves => "Запас в казне",
            _ => string.Empty
        };
    }
}
