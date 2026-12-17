namespace PresidentSimulator.UI
{
    public static class EventTexts
    {
        public const string Success = "успех";
        public const string Failure = "провал";
        public const string Separator = ", ";

        public static string ArmyCheck(string strength, string required, bool passes) => $"армия {strength} из {required}: {(passes ? Success : Failure)}";

        public static string Treasury(string amount) => "казна " + amount;

        public static string Approval(string amount) => "рейтинг " + amount;

        public static string Army(string amount) => "армия " + amount;

        public static string Gdp(string points) => "ВВП " + points + "%";

        public static string Named(string name, string amount) => name + " " + amount;

        public static string Inflation(string points) => "инфляция " + points + "%";

        public static string Unemployment(string points) => "безработица " + points + "%";

        public static string FollowUp(int months) => $"отклик через {months} мес.";
    }
}
