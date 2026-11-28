namespace PresidentSimulator.Simulation
{
    public readonly struct BudgetBreakdown
    {
        public BudgetBreakdown(double taxes, double economy, double social, double defense, double laws, double interest, double resources)
        {
            Taxes = taxes;
            Economy = economy;
            Social = social;
            Defense = defense;
            Laws = laws;
            Interest = interest;
            Resources = resources;
        }

        public double Taxes { get; }
        public double Economy { get; }
        public double Social { get; }
        public double Defense { get; }
        public double Laws { get; }
        public double Interest { get; }
        public double Resources { get; }
        public double Balance => Taxes - Economy - Social - Defense + Laws + Interest + Resources;
    }
}
