namespace PresidentSimulator.Simulation
{
    public static class SeasonRules
    {
        private const int MonthsPerYear = 12;
        private const int MonthsPerSeason = 3;

        public static Season Of(int month) => (Season)(GameCalendar.MonthOfYear(month) % MonthsPerYear / MonthsPerSeason);

        public static float YearProgress(int month) => (float)GameCalendar.MonthOfYear(month) / MonthsPerYear;
    }
}
