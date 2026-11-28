using System.Collections.Generic;
using PresidentSimulator.Alerts;
using PresidentSimulator.Journal;
using PresidentSimulator.Simulation;

namespace PresidentSimulator.Reports
{
    public sealed class MonthTracker
    {
        private readonly BalanceConfig _config;
        private IReadOnlyList<ApprovalFactor> _factors = new List<ApprovalFactor>();
        private IReadOnlyList<Alert> _alerts = new List<Alert>();
        private float _target;
        private JournalEntry _lastEntry;
        private BudgetBreakdown _budget;
        private double _loanDue;

        public MonthTracker(BalanceConfig config) => _config = config;

        public void Start(IReadOnlyList<ApprovalFactor> factors, float approvalTarget)
        {
            _factors = factors;
            _target = approvalTarget;
        }

        public void BeforeTurn(GameState state, BudgetBreakdown budget, IReadOnlyList<Alert> alerts)
        {
            _budget = budget;
            _alerts = alerts;
            _loanDue = state.HasLoan ? state.LoanDue : 0d;
            _lastEntry = state.Journal.Count > 0 ? state.Journal[0] : null;
        }

        public MonthSummary AfterTurn(GameState state, IReadOnlyList<ApprovalFactor> factors, IReadOnlyList<Alert> alerts, float approvalTarget)
        {
            MonthChange.TryRead(state, out var change);
            var budget = MonthSummaryRules.BudgetLines(_budget, state.HasLoan ? 0d : _loanDue);
            var happened = MonthSummaryRules.NewEntries(state, _lastEntry);
            var attention = MonthSummaryRules.NewAlerts(_alerts, alerts);
            var summary = new MonthSummary
            {
                Month = state.Month,
                Treasury = state.Treasury,
                Gdp = state.Gdp,
                Approval = state.Approval,
                Army = state.Army,
                TreasuryLevel = IndicatorRules.Treasury(state, _config),
                ApprovalLevel = IndicatorRules.Approval(state, _config),
                ArmyLevel = IndicatorRules.Army(state, _config),
                Change = change,
                ApprovalTarget = approvalTarget,
                PreviousApprovalTarget = _target,
                ApprovalPace = _config.ApprovalInertia,
                ApprovalReasons = MonthSummaryRules.ApprovalReasons(_factors, factors),
                Budget = budget,
                Happened = happened,
                Attention = attention,
                HasEvent = !string.IsNullOrEmpty(state.PendingEventId),
                IsSignificant = MonthSummaryRules.IsSignificant(state, change, budget, happened, attention)
            };
            Start(factors, approvalTarget);
            return summary;
        }
    }
}
