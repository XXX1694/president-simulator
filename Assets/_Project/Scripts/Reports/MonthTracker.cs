using System.Collections.Generic;
using PresidentSimulator.Alerts;
using PresidentSimulator.Journal;
using PresidentSimulator.Simulation;

namespace PresidentSimulator.Reports
{
    public sealed class MonthTracker
    {
        private IReadOnlyList<ApprovalFactor> _factors = new List<ApprovalFactor>();
        private IReadOnlyList<Alert> _alerts = new List<Alert>();
        private JournalEntry _lastEntry;
        private BudgetBreakdown _budget;
        private double _loanDue;

        public void Start(GameState state, IReadOnlyList<ApprovalFactor> factors, IReadOnlyList<Alert> alerts)
        {
            _factors = factors;
            _alerts = alerts;
            _lastEntry = Newest(state);
        }

        public void BeforeTurn(GameState state, BudgetBreakdown budget)
        {
            _budget = budget;
            _loanDue = state.HasLoan ? state.LoanDue : 0d;
        }

        public MonthSummary AfterTurn(GameState state, IReadOnlyList<ApprovalFactor> factors, IReadOnlyList<Alert> alerts, float approvalTarget)
        {
            var repaid = state.HasLoan ? 0d : _loanDue;
            var reasons = MonthSummaryRules.ApprovalReasons(_factors, factors);
            var budget = MonthSummaryRules.BudgetLines(_budget, repaid);
            var happened = MonthSummaryRules.NewEntries(state, _lastEntry);
            var attention = MonthSummaryRules.NewAlerts(_alerts, alerts);
            MonthChange.TryRead(state, out var change);
            var significant = MonthSummaryRules.IsSignificant(state, change, budget, happened, attention);
            Start(state, factors, alerts);
            return new MonthSummary(state.Month, state.Treasury, state.Gdp, state.Approval, state.Army, change, approvalTarget, reasons, budget, happened, attention, !string.IsNullOrEmpty(state.PendingEventId), significant);
        }

        private static JournalEntry Newest(GameState state) => state.Journal.Count > 0 ? state.Journal[0] : null;
    }
}
