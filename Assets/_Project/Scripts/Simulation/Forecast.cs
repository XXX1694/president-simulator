namespace PresidentSimulator.Simulation
{
    public readonly struct Forecast
    {
        public Forecast(double monthlyBalance, float annualGrowth, float approvalTarget, float armyTarget)
        {
            MonthlyBalance = monthlyBalance;
            AnnualGrowth = annualGrowth;
            ApprovalTarget = approvalTarget;
            ArmyTarget = armyTarget;
        }

        public double MonthlyBalance { get; }
        public float AnnualGrowth { get; }
        public float ApprovalTarget { get; }
        public float ArmyTarget { get; }
    }
}
