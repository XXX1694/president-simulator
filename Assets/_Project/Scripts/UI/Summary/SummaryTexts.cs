using PresidentSimulator.Alerts;
using PresidentSimulator.Reports;

namespace PresidentSimulator.UI
{
    public static class SummaryTexts
    {
        public const string Continue = "Продолжить";
        public const string ToEvent = "К событию";
        public const string Unchanged = "без изменений";
        public const string NoReasons = "Слагаемые не изменились";
        public const string NoBudget = "Доходов и расходов нет";

        public static string Was(string value) => $"было {value}";

        public static string Goal(string target) => $"цель {target}%";

        public static string More(int count, string total) => $"Ещё {count}: {total}";

        public static string More(int count) => $"Ещё {count}";

        public static string Date(string date, int month, int termLength) => $"{date} · месяц {month} из {termLength}";

        public static string Line(BudgetLineKind kind) => kind switch
        {
            BudgetLineKind.Taxes => "Налоги",
            BudgetLineKind.Resources => "Сырьё",
            BudgetLineKind.Economy => "Экономика",
            BudgetLineKind.Social => "Соцсфера",
            BudgetLineKind.Defense => "Оборона",
            BudgetLineKind.Laws => "Законы",
            BudgetLineKind.Interest => "Проценты по долгу",
            BudgetLineKind.LoanRepaid => "Возврат займа",
            _ => string.Empty
        };

        public static string Action(AlertKind kind) => kind switch
        {
            AlertKind.Resignation => "Разбор рейтинга",
            AlertKind.Election => "Разбор рейтинга",
            AlertKind.Group => "Разбор рейтинга",
            AlertKind.Debt => "Политика",
            AlertKind.Inflation => "Политика",
            AlertKind.Unemployment => "Политика",
            AlertKind.Relation => "Дипломатия",
            AlertKind.Market => "Экономика",
            AlertKind.Research => "Наука",
            _ => string.Empty
        };
    }
}
