namespace PresidentSimulator.Simulation
{
    public readonly struct Forecast
    {
        public Forecast(double monthlyBalance, float annualGrowth, float approvalTarget, float armyTarget, float inflationTarget, float unemploymentTarget)
        {
            MonthlyBalance = monthlyBalance;
            AnnualGrowth = annualGrowth;
            ApprovalTarget = approvalTarget;
            ArmyTarget = armyTarget;
            InflationTarget = inflationTarget;
            UnemploymentTarget = unemploymentTarget;
        }

        public double MonthlyBalance { get; }
        public float AnnualGrowth { get; }
        public float ApprovalTarget { get; }
        public float ArmyTarget { get; }
        public float InflationTarget { get; }
        public float UnemploymentTarget { get; }
    }
}
