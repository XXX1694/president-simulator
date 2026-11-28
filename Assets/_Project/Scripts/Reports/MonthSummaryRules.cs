using System;
using System.Collections.Generic;
using PresidentSimulator.Alerts;
using PresidentSimulator.Journal;
using PresidentSimulator.Simulation;

namespace PresidentSimulator.Reports
{
    public static class MonthSummaryRules
    {
        public const float SignificantApprovalChange = 1f;
        private const float HiddenFactorChange = 0.05f;
        private const double HiddenAmount = 0.005d;

        public static List<ApprovalFactor> ApprovalReasons(IReadOnlyList<ApprovalFactor> before, IReadOnlyList<ApprovalFactor> after)
        {
            var reasons = new List<ApprovalFactor>();
            foreach (var factor in after)
            {
                var change = factor.Value - ValueOf(before, factor.Kind);
                if (Math.Abs(change) >= HiddenFactorChange)
                    reasons.Add(new ApprovalFactor(factor.Kind, change));
            }

            reasons.Sort((left, right) => Math.Abs(right.Value).CompareTo(Math.Abs(left.Value)));
            return reasons;
        }

        public static List<BudgetLine> BudgetLines(BudgetBreakdown budget, double loanRepaid)
        {
            var lines = new List<BudgetLine>();
            Add(lines, BudgetLineKind.Taxes, budget.Taxes);
            Add(lines, BudgetLineKind.Resources, budget.Resources);
            Add(lines, BudgetLineKind.Economy, -budget.Economy);
            Add(lines, BudgetLineKind.Social, -budget.Social);
            Add(lines, BudgetLineKind.Defense, -budget.Defense);
            Add(lines, BudgetLineKind.Laws, budget.Laws);
            Add(lines, BudgetLineKind.Interest, budget.Interest);
            Add(lines, BudgetLineKind.LoanRepaid, -loanRepaid);
            return lines;
        }

        public static List<JournalEntry> NewEntries(GameState state, JournalEntry lastSeen)
        {
            var entries = new List<JournalEntry>();
            foreach (var entry in state.Journal)
            {
                if (ReferenceEquals(entry, lastSeen))
                    break;

                entries.Add(entry);
            }

            return entries;
        }

        public static List<Alert> NewAlerts(IReadOnlyList<Alert> before, IReadOnlyList<Alert> after)
        {
            var alerts = new List<Alert>();
            foreach (var alert in after)
            {
                if (!WasKnown(before, alert))
                    alerts.Add(alert);
            }

            return alerts;
        }

        public static bool IsSignificant(GameState state, MonthChange change, IReadOnlyList<BudgetLine> budget, IReadOnlyList<JournalEntry> happened, IReadOnlyList<Alert> attention)
        {
            if (Math.Abs(change.Approval) >= SignificantApprovalChange || !string.IsNullOrEmpty(state.PendingEventId))
                return true;
            if (attention.Count > 0 || happened.Count > 0)
                return true;

            var before = state.Treasury - change.Treasury;
            return before < 0d != state.Treasury < 0d || HasLoanRepayment(budget);
        }

        private static bool HasLoanRepayment(IReadOnlyList<BudgetLine> budget)
        {
            foreach (var line in budget)
            {
                if (line.Kind == BudgetLineKind.LoanRepaid)
                    return true;
            }

            return false;
        }

        private static bool WasKnown(IReadOnlyList<Alert> before, Alert alert)
        {
            foreach (var known in before)
            {
                if (known.Kind == alert.Kind && known.Subject == alert.Subject && known.Severity >= alert.Severity)
                    return true;
            }

            return false;
        }

        private static float ValueOf(IReadOnlyList<ApprovalFactor> factors, ApprovalFactorKind kind)
        {
            foreach (var factor in factors)
            {
                if (factor.Kind == kind)
                    return factor.Value;
            }

            return 0f;
        }

        private static void Add(List<BudgetLine> lines, BudgetLineKind kind, double amount)
        {
            if (Math.Abs(amount) >= HiddenAmount)
                lines.Add(new BudgetLine(kind, amount));
        }
    }
}
