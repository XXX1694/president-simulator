namespace PresidentSimulator.Technology
{
    public readonly struct BranchProgress
    {
        public BranchProgress(int researched, int total)
        {
            Researched = researched;
            Total = total;
        }

        public int Researched { get; }
        public int Total { get; }
        public float Fraction => Total > 0 ? (float)Researched / Total : 0f;
        public bool IsComplete => Total > 0 && Researched >= Total;
    }
}
