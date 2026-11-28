namespace PresidentSimulator.Society
{
    public readonly struct SocietyEffects
    {
        public static readonly SocietyEffects None = new(0f, 0f, 0f, 0f);

        public SocietyEffects(float growth, float approval, float army, float research)
        {
            Growth = growth;
            Approval = approval;
            Army = army;
            Research = research;
        }

        public float Growth { get; }
        public float Approval { get; }
        public float Army { get; }
        public float Research { get; }
    }
}
