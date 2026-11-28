namespace PresidentSimulator.Laws
{
    public readonly struct LawEffects
    {
        public static readonly LawEffects None = new(0f, 0f, 0f, 0f, 0f);

        public LawEffects(float growth, float approval, float army, float research, float budget)
        {
            Growth = growth;
            Approval = approval;
            Army = army;
            Research = research;
            Budget = budget;
        }

        public float Growth { get; }
        public float Approval { get; }
        public float Army { get; }
        public float Research { get; }
        public float Budget { get; }
    }
}
