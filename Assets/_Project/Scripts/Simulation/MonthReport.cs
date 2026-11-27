namespace PresidentSimulator.Simulation
{
    public readonly struct MonthReport
    {
        public MonthReport(int month, double gdpDelta, double treasuryDelta, float approvalDelta, float armyDelta, float annualGrowth, float shock, GameOutcome outcome)
        {
            Month = month;
            GdpDelta = gdpDelta;
            TreasuryDelta = treasuryDelta;
            ApprovalDelta = approvalDelta;
            ArmyDelta = armyDelta;
            AnnualGrowth = annualGrowth;
            Shock = shock;
            Outcome = outcome;
        }

        public int Month { get; }
        public double GdpDelta { get; }
        public double TreasuryDelta { get; }
        public float ApprovalDelta { get; }
        public float ArmyDelta { get; }
        public float AnnualGrowth { get; }
        public float Shock { get; }
        public GameOutcome Outcome { get; }
    }
}
