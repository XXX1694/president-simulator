namespace PresidentSimulator.Simulation
{
    public readonly struct MonthChange
    {
        private const int FirstTurnMonth = 1;

        public MonthChange(double treasury, double gdp, float growth, float inflation, float unemployment, float approval, float army)
        {
            Treasury = treasury;
            Gdp = gdp;
            Growth = growth;
            Inflation = inflation;
            Unemployment = unemployment;
            Approval = approval;
            Army = army;
        }

        public double Treasury { get; }
        public double Gdp { get; }
        public float Growth { get; }
        public float Inflation { get; }
        public float Unemployment { get; }
        public float Approval { get; }
        public float Army { get; }

        public static bool TryRead(GameState state, out MonthChange change)
        {
            var before = state.BeforeTurn;
            if (before == null || before.Month < FirstTurnMonth || before.Month != state.Month)
            {
                change = default;
                return false;
            }

            change = new MonthChange(
                state.Treasury - before.Treasury,
                state.Gdp - before.Gdp,
                state.LastAnnualGrowth - before.Growth,
                state.Inflation - before.Inflation,
                state.Unemployment - before.Unemployment,
                state.Approval - before.Approval,
                state.Army - before.Army);
            return true;
        }
    }
}
