using PresidentSimulator.Alerts;
using PresidentSimulator.Reports;

namespace PresidentSimulator.UI
{
    public static class SummaryTexts
    {
        public const string Continue = "Продолжить";
        public const string ToEvent = "К событию";
        public const string Unchanged = "без изменений";
        public const string NoReasons = "Цель не изменилась";
        public const string NoBudget = "Бюджет без движения";
        public const string Breakdown = "Разбор рейтинга";

        public static string Was(string value) => $"было {value}";

        public static string Toast(string gdp, string treasury, string approval) => $"ВВП {gdp}   ·   Казна {treasury}   ·   Рейтинг {approval}";

        public static string ApprovalTitle(string target) => $"Рейтинг идёт к {target}%";

        public static string PreviousTarget(string target) => $"месяц назад — к {target}%";

        public static string Pace(string share) => $"За месяц рейтинг проходит {share} пути";

        public static string MoreReasons(int count, string total) => $"Ещё {count} {Format.Plural(count, "причина", "причины", "причин")}: {total}";

        public static string MoreLines(int count, string total) => $"Ещё {count} {Format.Plural(count, "статья", "статьи", "статей")}: {total}";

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
            AlertKind.Resignation => Breakdown,
            AlertKind.Election => Breakdown,
            AlertKind.Group => Breakdown,
            AlertKind.Debt => "К политике",
            AlertKind.Inflation => "К политике",
            AlertKind.Unemployment => "К политике",
            AlertKind.Relation => "К дипломатии",
            AlertKind.Market => "К экономике",
            AlertKind.Research => "К науке",
            _ => string.Empty
        };
    }
}
