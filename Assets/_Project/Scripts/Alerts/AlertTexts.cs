namespace PresidentSimulator.Alerts
{
    public static class AlertTexts
    {
        public const string Resignation = "Рейтинг близок к отставке";
        public const string PromiseAtRisk = "Обещание под угрозой";
        public const string ResearchIdle = "Наука простаивает";
        public const string Slump = "Спад на рынке: дефицит даёт больше роста";
        public const string Boom = "Подъём на рынке: дефицит разгоняет цены";

        public static string Election(int monthsLeft) => $"Рейтинг ниже проходного, до выборов {monthsLeft} мес.";

        public static string Relation(string country, int value) => $"{country}: отношения {value}";

        public static string HighInflation(string rate, string limit) => $"Инфляция {rate}%: выше {limit}% тормозит рост";

        public static string Inflation(string rate) => $"Инфляция {rate}%";

        public static string Unemployment(string rate) => $"Безработица {rate}%";

        public static string DangerousDebt(string debt, string bankruptcy) => $"Долг {debt}% ВВП: банкротство при {bankruptcy}%";

        public static string CostlyDebt(string debt) => $"Долг {debt}% ВВП отнимает рейтинг";

        public static string ToleratedDebt(string debt, string limit) => $"Долг {debt}% ВВП, терпимо до {limit}%";

        public static string Discontent(string group) => $"{group}: недовольство";
    }
}
