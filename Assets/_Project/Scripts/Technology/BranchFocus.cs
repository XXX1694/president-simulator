namespace PresidentSimulator.Technology
{
    public readonly struct BranchFocus
    {
        public BranchFocus(BranchFocusKind kind, TechDefinition tech, float fraction, int monthsLeft, BranchProgress progress)
        {
            Kind = kind;
            Tech = tech;
            Fraction = fraction;
            MonthsLeft = monthsLeft;
            Progress = progress;
        }

        public BranchFocusKind Kind { get; }
        public TechDefinition Tech { get; }
        public float Fraction { get; }
        public int MonthsLeft { get; }
        public BranchProgress Progress { get; }
    }
}
