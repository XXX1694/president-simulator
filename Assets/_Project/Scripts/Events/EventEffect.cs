namespace PresidentSimulator.Events
{
    public readonly struct EventEffect
    {
        public EventEffect(double treasuryBillions, float approval, float army, float gdpPercent, int relation)
        {
            TreasuryBillions = treasuryBillions;
            Approval = approval;
            Army = army;
            GdpPercent = gdpPercent;
            Relation = relation;
        }

        public double TreasuryBillions { get; }
        public float Approval { get; }
        public float Army { get; }
        public float GdpPercent { get; }
        public int Relation { get; }
    }
}
