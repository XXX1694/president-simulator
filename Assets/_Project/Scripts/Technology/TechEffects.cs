namespace PresidentSimulator.Technology
{
    public readonly struct TechEffects
    {
        public static readonly TechEffects None = new(0f, 0f, 0f, 1f);

        public TechEffects(float growth, float army, float approval, float interestMultiplier)
        {
            Growth = growth;
            Army = army;
            Approval = approval;
            InterestMultiplier = interestMultiplier;
        }

        public float Growth { get; }
        public float Army { get; }
        public float Approval { get; }
        public float InterestMultiplier { get; }
    }
}
