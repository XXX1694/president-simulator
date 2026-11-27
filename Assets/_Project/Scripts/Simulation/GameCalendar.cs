namespace PresidentSimulator.Simulation
{
    public static class GameCalendar
    {
        private const int MonthsPerYear = 12;

        private static readonly string[] MonthNames =
        {
            "Январь", "Февраль", "Март", "Апрель", "Май", "Июнь",
            "Июль", "Август", "Сентябрь", "Октябрь", "Ноябрь", "Декабрь"
        };

        public static int Year(int startYear, int month) => startYear + month / MonthsPerYear;

        public static int MonthOfYear(int month) => month % MonthsPerYear + 1;

        public static string Format(int startYear, int month) => $"{MonthNames[MonthOfYear(month) - 1]} {Year(startYear, month)}";
    }
}
