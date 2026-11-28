using System;
using PresidentSimulator.Alerts;
using PresidentSimulator.Reports;
using PresidentSimulator.Simulation;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PresidentSimulator.UI
{
    public sealed class MonthSummaryWindow : MonoBehaviour
    {
        private const double MoneyEpsilon = 0.005d;
        private const float PointEpsilon = 0.05f;

        [SerializeField] private ModalWindow _window;
        [SerializeField] private UiPalette _palette;
        [SerializeField] private TMP_Text _date;
        [SerializeField] private SummaryCard _treasury;
        [SerializeField] private SummaryCard _gdp;
        [SerializeField] private SummaryCard _approval;
        [SerializeField] private SummaryCard _army;
        [SerializeField] private TMP_Text _goal;
        [SerializeField] private SummaryRow[] _approvalRows = Array.Empty<SummaryRow>();
        [SerializeField] private TMP_Text _approvalMore;
        [SerializeField] private SummaryRow[] _budgetRows = Array.Empty<SummaryRow>();
        [SerializeField] private TMP_Text _budgetMore;
        [SerializeField] private GameObject _happened;
        [SerializeField] private SummaryRow[] _happenedRows = Array.Empty<SummaryRow>();
        [SerializeField] private TMP_Text _happenedMore;
        [SerializeField] private GameObject _attention;
        [SerializeField] private AttentionRow[] _attentionRows = Array.Empty<AttentionRow>();
        [SerializeField] private Button _continue;
        [SerializeField] private TMP_Text _continueLabel;
        [SerializeField] private Button _breakdown;
        [SerializeField, Min(0f)] private float _keyGuardSeconds = 0.4f;

        private MonthSummary _summary;
        private float _shownAt;

        public event Action Closed;
        public event Action BreakdownRequested;
        public event Action<Alert> AlertChosen;

        public bool IsOpen => _window.IsOpen;

        private void Awake()
        {
            _continue.onClick.AddListener(Dismiss);
            _breakdown.onClick.AddListener(OpenBreakdown);
            for (var i = 0; i < _attentionRows.Length; i++)
            {
                var index = i;
                _attentionRows[i].Clicked += () => Choose(index);
            }
        }

        public void Show(MonthSummary summary, string date)
        {
            _summary = summary;
            _shownAt = Time.unscaledTime;
            _date.text = date;
            ShowCards(summary);
            ShowApproval(summary);
            ShowBudget(summary);
            ShowHappened(summary);
            ShowAttention(summary);
            _continueLabel.text = summary.HasEvent ? SummaryTexts.ToEvent : SummaryTexts.Continue;
            _breakdown.gameObject.SetActive(!summary.HasEvent);
            _window.Show();
        }

        public void Dismiss()
        {
            if (Time.unscaledTime - _shownAt >= _keyGuardSeconds)
                Close();
        }

        public void Close()
        {
            if (!_window.IsOpen)
                return;

            _window.Hide();
            Closed?.Invoke();
        }

        private void OpenBreakdown()
        {
            Close();
            BreakdownRequested?.Invoke();
        }

        private void Choose(int index)
        {
            if (_summary == null || _summary.HasEvent || index >= _summary.Attention.Count)
                return;

            var alert = _summary.Attention[index];
            Close();
            AlertChosen?.Invoke(alert);
        }

        private void ShowCards(MonthSummary summary)
        {
            var change = summary.Change;
            ShowMoney(_treasury, summary.Treasury, change.Treasury);
            ShowMoney(_gdp, summary.Gdp, change.Gdp);
            ShowPoints(_approval, summary.Approval, change.Approval, "%");
            ShowPoints(_army, summary.Army, change.Army, string.Empty);
        }

        private static void ShowMoney(SummaryCard card, double value, double change)
        {
            if (Math.Abs(change) < MoneyEpsilon)
                card.ShowUnchanged(Format.Money(value));
            else
                card.Show(Format.Money(value), change, Format.Amount(change), Format.Money(value - change));
        }

        private static void ShowPoints(SummaryCard card, float value, float change, string unit)
        {
            if (Mathf.Abs(change) < PointEpsilon)
                card.ShowUnchanged(Format.Magnitude(value) + unit);
            else
                card.Show(Format.Magnitude(value) + unit, change, Format.Magnitude(change), Format.Magnitude(value - change) + unit);
        }

        private void ShowApproval(MonthSummary summary)
        {
            _goal.text = SummaryTexts.Goal(Format.Points(summary.ApprovalTarget));
            var reasons = summary.ApprovalReasons;
            var rest = 0f;
            for (var i = 0; i < Mathf.Max(reasons.Count, _approvalRows.Length); i++)
            {
                if (i >= reasons.Count)
                    _approvalRows[i].Hide();
                else if (i < _approvalRows.Length)
                    _approvalRows[i].Show(ApprovalTexts.Label(reasons[i].Kind), Format.SignedPoints(reasons[i].Value), _palette.Tone(reasons[i].Value, _palette.Text));
                else
                    rest += reasons[i].Value;
            }

            var hidden = reasons.Count - _approvalRows.Length;
            _approvalMore.gameObject.SetActive(reasons.Count == 0 || hidden > 0);
            _approvalMore.text = reasons.Count == 0 ? SummaryTexts.NoReasons : SummaryTexts.More(hidden, Format.SignedPoints(rest));
        }

        private void ShowBudget(MonthSummary summary)
        {
            var lines = summary.Budget;
            var rest = 0d;
            for (var i = 0; i < Mathf.Max(lines.Count, _budgetRows.Length); i++)
            {
                if (i >= lines.Count)
                    _budgetRows[i].Hide();
                else if (i < _budgetRows.Length)
                    _budgetRows[i].Show(SummaryTexts.Line(lines[i].Kind), Format.SignedMoney(lines[i].Amount), _palette.Tone((float)lines[i].Amount, _palette.Text));
                else
                    rest += lines[i].Amount;
            }

            var hidden = lines.Count - _budgetRows.Length;
            _budgetMore.gameObject.SetActive(lines.Count == 0 || hidden > 0);
            _budgetMore.text = lines.Count == 0 ? SummaryTexts.NoBudget : SummaryTexts.More(hidden, Format.SignedMoney(rest));
        }

        private void ShowHappened(MonthSummary summary)
        {
            var entries = summary.Happened;
            _happened.SetActive(entries.Count > 0);
            for (var i = 0; i < _happenedRows.Length; i++)
            {
                if (i < entries.Count)
                    _happenedRows[i].Show(entries[i].Text, string.Empty, _palette.Text);
                else
                    _happenedRows[i].Hide();
            }

            var hidden = entries.Count - _happenedRows.Length;
            _happenedMore.gameObject.SetActive(hidden > 0);
            _happenedMore.text = SummaryTexts.More(hidden);
        }

        private void ShowAttention(MonthSummary summary)
        {
            var alerts = summary.Attention;
            _attention.SetActive(alerts.Count > 0);
            for (var i = 0; i < _attentionRows.Length; i++)
            {
                if (i < alerts.Count)
                    _attentionRows[i].Show(alerts[i].Text, Tone(alerts[i].Severity), summary.HasEvent ? string.Empty : SummaryTexts.Action(alerts[i].Kind));
                else
                    _attentionRows[i].Hide();
            }
        }

        private Color Tone(AlertSeverity severity) => severity switch
        {
            AlertSeverity.Danger => _palette.Negative,
            AlertSeverity.Warning => _palette.Warning,
            _ => _palette.Accent
        };
    }
}
