namespace PresidentSimulator.UI
{
    public static class ArmyTexts
    {
        public const string Drills = "Учения";
        public const string Rearm = "Перевооружение";
        public const string Parade = "Парад";
        public const string Downsize = "Сокращение";
        public const string Barracks = "Позиция войск: в казармах";
        public const string StayInBarracks = "В казармах";
        public const string Recall = "Вернуть в казармы";
        public const string RecallDetail = "бесплатно · отношения перестанут падать";
        public const string AllyRefused = "союзник по пакту безопасности";
        public const string MovedThisMonth = "позицию можно сменить в следующем месяце";
        public const string OrderGiven = "Приказ отдан, следующий через месяц";
        public const string OneOrder = "Один приказ в месяц, позиция войск — отдельно";
        public const string NoNeighbours = "Нет соседей";

        public static string Wait(int months) => $"через {months} мес.";

        public static string Pair(string first, string second) => $"{first}\n{second}";

        public static string Strength(string amount) => "сила\u00A0" + amount;

        public static string Readiness(string amount) => "готовность\u00A0" + amount;

        public static string Approval(string amount) => "рейтинг\u00A0" + amount;

        public static string Trend(string now, string next) => now == next ? now : $"{now} → {next}";

        public static string Deployed(string country) => $"Позиция войск: у границы, {country}";

        public static string DeployTitle(string country) => $"Выдвинуть к границе: {country}";

        public static string DeployDetail(string money, int relationLoss, string bonus)
        {
            return $"казна {money} · отношения −{relationLoss} в месяц\nмощь в кризисах с ним {bonus}";
        }

        public static string Power(string power, string bonus) => string.IsNullOrEmpty(bonus) ? power : $"{power} · {bonus} у границы";

        public static string NeedArmy(string level) => $"нужна сила от {level}";
    }
}
