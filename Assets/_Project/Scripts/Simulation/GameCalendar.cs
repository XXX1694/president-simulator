using System.Globalization;

namespace PresidentSimulator.Simulation
{
    public static class GameCalendar
    {
        private const int MonthsPerYear = 12;

        public static int Year(int startYear, int month) => startYear + month / MonthsPerYear;

        public static int MonthOfYear(int month) => month % MonthsPerYear + 1;

        public static string Format(int startYear, int month)
        {
            var name = CultureInfo.InvariantCulture.DateTimeFormat.GetMonthName(MonthOfYear(month));
            return $"{name} {Year(startYear, month)}";
        }
    }
}
