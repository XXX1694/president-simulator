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
        [SerializeField] private ModalWindow _window;
        [SerializeField] private UiPalette _palette;
        [SerializeField] private TMP_Text _date;
        [SerializeField] private SummaryCard _treasury;
        [SerializeField] private SummaryCard _gdp;
        [SerializeField] private SummaryCard _approval;
        [SerializeField] private SummaryCard _army;
        [SerializeField] private TMP_Text _approvalTitle;
        [SerializeField] private TMP_Text _goal;
        [SerializeField] private TMP_Text _pace;
        [SerializeField] private SummaryRow[] _approvalRows = Array.Empty<SummaryRow>();
        [SerializeField] private TMP_Text _approvalMore;
        [SerializeField] private SummaryRow[] _budgetRows = Array.Empty<SummaryRow>();
        [SerializeField] private TMP_Text _budgetMore;
        [SerializeField] private GameObject _details;
        [SerializeField] private GameObject _happened;
        [SerializeField] private SummaryRow[] _happenedRows = Array.Empty<SummaryRow>();
        [SerializeField] private TMP_Text _happenedMore;
        [SerializeField] private GameObject _attention;
        [SerializeField] private AttentionRow[] _attentionRows = Array.Empty<AttentionRow>();
        [SerializeField] private Sprite _attentionSign;
        [SerializeField] private Sprite _dangerSign;
        [SerializeField] private Button _continue;
        [SerializeField] private TMP_Text _continueLabel;
        [SerializeField] private Button _breakdown;

        private MonthSummary _summary;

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
            _date.text = date;
            ShowCards(summary);
            ShowApproval(summary);
            ShowBudget(summary);
            ShowHappened(summary);
            ShowAttention(summary);
            _details.SetActive(summary.Happened.Count > 0 || summary.Attention.Count > 0);
            _continueLabel.text = summary.HasEvent ? SummaryTexts.ToEvent : SummaryTexts.Continue;
            _breakdown.gameObject.SetActive(!LeadsToBreakdown(summary));
            _window.Show();
        }

        public void Dismiss()
        {
            if (_window.AcceptsInput)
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
            if (_summary == null || index >= _summary.Attention.Count || !_window.AcceptsInput)
                return;

            var alert = _summary.Attention[index];
            Close();
            AlertChosen?.Invoke(alert);
        }

        private static bool LeadsToBreakdown(MonthSummary summary)
        {
            foreach (var alert in summary.Attention)
            {
                if (SummaryTexts.Action(alert.Kind) == SummaryTexts.Breakdown)
                    return true;
            }

            return false;
        }

        private void ShowCards(MonthSummary summary)
        {
            var change = summary.Change;
            ShowMoney(_treasury, summary.Treasury, change.Treasury, LevelColor(summary.TreasuryLevel));
            ShowMoney(_gdp, summary.Gdp, change.Gdp, _palette.Text);
            ShowPoints(_approval, summary.Approval, change.Approval, "%", LevelColor(summary.ApprovalLevel));
            ShowPoints(_army, summary.Army, change.Army, string.Empty, LevelColor(summary.ArmyLevel));
        }

        private Color LevelColor(IndicatorLevel level) => level switch
        {
            IndicatorLevel.Danger => _palette.Negative,
            IndicatorLevel.Attention => _palette.Warning,
            _ => _palette.Text
        };

        private static void ShowMoney(SummaryCard card, double value, double change, Color color)
        {
            card.Show(Format.Money(value), color, change, Format.Amount(change), Format.Money(value - change));
        }

        private static void ShowPoints(SummaryCard card, float value, float change, string unit, Color color)
        {
            card.Show(Format.Magnitude(value) + unit, color, change, Format.Magnitude(change), Format.Magnitude(value - change) + unit);
        }

        private void ShowApproval(MonthSummary summary)
        {
            var target = Format.Points(summary.ApprovalTarget);
            var previous = Format.Points(summary.PreviousApprovalTarget);
            _approvalTitle.text = SummaryTexts.ApprovalTitle(target);
            _goal.text = previous == target ? string.Empty : SummaryTexts.PreviousTarget(previous);
            _pace.text = SummaryTexts.Pace(Format.Percentage(summary.ApprovalPace));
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
            _approvalMore.text = reasons.Count == 0 ? SummaryTexts.NoReasons : SummaryTexts.MoreReasons(hidden, Format.SignedPoints(rest));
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
            _budgetMore.text = lines.Count == 0 ? SummaryTexts.NoBudget : SummaryTexts.MoreLines(hidden, Format.SignedMoney(rest));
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
                    _attentionRows[i].Show(alerts[i].Text, Tone(alerts[i].Severity), Sign(alerts[i].Severity), SummaryTexts.Action(alerts[i].Kind));
                else
                    _attentionRows[i].Hide();
            }
        }

        private Sprite Sign(AlertSeverity severity) => severity switch
        {
            AlertSeverity.Danger => _dangerSign,
            AlertSeverity.Warning => _attentionSign,
            _ => null
        };

        private Color Tone(AlertSeverity severity) => severity switch
        {
            AlertSeverity.Danger => _palette.Negative,
            AlertSeverity.Warning => _palette.Warning,
            _ => _palette.Accent
        };
    }
}
