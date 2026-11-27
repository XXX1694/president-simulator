namespace PresidentSimulator.Simulation
{
    public readonly struct ApprovalFactor
    {
        public ApprovalFactor(ApprovalFactorKind kind, float value)
        {
            Kind = kind;
            Value = value;
        }

        public ApprovalFactorKind Kind { get; }
        public float Value { get; }
    }
}
