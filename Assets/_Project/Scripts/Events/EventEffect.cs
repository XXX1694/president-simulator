namespace PresidentSimulator.Events
{
    public readonly struct EventEffect
    {
        public EventEffect(double treasuryBillions, float approval, float army, float gdpPercent, int relation, float groupShift = 0f, float inflationPoints = 0f, float unemploymentPoints = 0f)
        {
            TreasuryBillions = treasuryBillions;
            Approval = approval;
            Army = army;
            GdpPercent = gdpPercent;
            Relation = relation;
            GroupShift = groupShift;
            InflationPoints = inflationPoints;
            UnemploymentPoints = unemploymentPoints;
        }

        public double TreasuryBillions { get; }
        public float Approval { get; }
        public float Army { get; }
        public float GdpPercent { get; }
        public int Relation { get; }
        public float GroupShift { get; }
        public float InflationPoints { get; }
        public float UnemploymentPoints { get; }
    }
}
