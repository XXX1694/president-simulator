namespace PresidentSimulator.Simulation
{
    public readonly struct GrowthFactor
    {
        public GrowthFactor(GrowthFactorKind kind, float value)
        {
            Kind = kind;
            Value = value;
        }

        public GrowthFactorKind Kind { get; }
        public float Value { get; }
    }
}
