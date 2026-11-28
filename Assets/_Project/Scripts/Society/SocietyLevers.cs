namespace PresidentSimulator.Society
{
    public readonly struct SocietyLevers
    {
        public SocietyLevers(float social, float taxes, float defense, float investment, float growth, float inflation, float unemployment)
        {
            Social = social;
            Taxes = taxes;
            Defense = defense;
            Investment = investment;
            Growth = growth;
            Inflation = inflation;
            Unemployment = unemployment;
        }

        public float Social { get; }
        public float Taxes { get; }
        public float Defense { get; }
        public float Investment { get; }
        public float Growth { get; }
        public float Inflation { get; }
        public float Unemployment { get; }
    }
}
