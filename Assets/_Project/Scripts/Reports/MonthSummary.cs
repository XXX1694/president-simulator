using System.Collections.Generic;
using PresidentSimulator.Alerts;
using PresidentSimulator.Journal;
using PresidentSimulator.Simulation;

namespace PresidentSimulator.Reports
{
    public sealed class MonthSummary
    {
        public MonthSummary(int month, double treasury, double gdp, float approval, float army, MonthChange change, float approvalTarget, IReadOnlyList<ApprovalFactor> approvalReasons, IReadOnlyList<BudgetLine> budget, IReadOnlyList<JournalEntry> happened, IReadOnlyList<Alert> attention, bool hasEvent, bool isSignificant)
        {
            Month = month;
            Treasury = treasury;
            Gdp = gdp;
            Approval = approval;
            Army = army;
            Change = change;
            ApprovalTarget = approvalTarget;
            ApprovalReasons = approvalReasons;
            Budget = budget;
            Happened = happened;
            Attention = attention;
            HasEvent = hasEvent;
            IsSignificant = isSignificant;
        }

        public int Month { get; }
        public double Treasury { get; }
        public double Gdp { get; }
        public float Approval { get; }
        public float Army { get; }
        public MonthChange Change { get; }
        public float ApprovalTarget { get; }
        public IReadOnlyList<ApprovalFactor> ApprovalReasons { get; }
        public IReadOnlyList<BudgetLine> Budget { get; }
        public IReadOnlyList<JournalEntry> Happened { get; }
        public IReadOnlyList<Alert> Attention { get; }
        public bool HasEvent { get; }
        public bool IsSignificant { get; }
    }
}
