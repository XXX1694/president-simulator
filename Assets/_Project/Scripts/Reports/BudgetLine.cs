namespace PresidentSimulator.Reports
{
    public readonly struct BudgetLine
    {
        public BudgetLine(BudgetLineKind kind, double amount)
        {
            Kind = kind;
            Amount = amount;
        }

        public BudgetLineKind Kind { get; }
        public double Amount { get; }
    }
}
