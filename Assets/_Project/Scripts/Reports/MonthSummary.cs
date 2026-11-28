using System.Collections.Generic;
using PresidentSimulator.Alerts;
using PresidentSimulator.Journal;
using PresidentSimulator.Simulation;

namespace PresidentSimulator.Reports
{
    public sealed class MonthSummary
    {
        public int Month { get; set; }
        public double Treasury { get; set; }
        public double Gdp { get; set; }
        public float Approval { get; set; }
        public float Army { get; set; }
        public IndicatorLevel TreasuryLevel { get; set; }
        public IndicatorLevel ApprovalLevel { get; set; }
        public IndicatorLevel ArmyLevel { get; set; }
        public MonthChange Change { get; set; }
        public float ApprovalTarget { get; set; }
        public float PreviousApprovalTarget { get; set; }
        public float ApprovalPace { get; set; }
        public IReadOnlyList<ApprovalFactor> ApprovalReasons { get; set; }
        public IReadOnlyList<BudgetLine> Budget { get; set; }
        public IReadOnlyList<JournalEntry> Happened { get; set; }
        public IReadOnlyList<Alert> Attention { get; set; }
        public bool HasEvent { get; set; }
        public bool IsSignificant { get; set; }
    }
}
