using PresidentSimulator.Diplomacy;
using PresidentSimulator.Economy;
using PresidentSimulator.Intelligence;
using PresidentSimulator.Military;
using PresidentSimulator.Society;

namespace PresidentSimulator.Journal
{
    public static class JournalTexts
    {
        public const string LoanTaken = "Взят госзаём";
        public const string LoanRepaid = "Госзаём погашен";
        public const string Forecast = "Разведка: прогноз";
        public const string CounterIntel = "Разведка: контрразведка";
        public const string Recall = "Армия: войска вернулись в казармы";

        public static string Event(string title, string choice) => $"{title}: {choice}";

        public static string Technology(string title) => $"Изучено: {title}";

        public static string Promise(string title) => $"Обещание: {title}";

        public static string Law(string title) => $"Закон: {title}";

        public static string Diplomacy(string country, DiplomaticAction action) => $"{country}: {Name(action)}";

        public static string Army(ArmyOrder order) => $"Армия: {Name(order)}";

        public static string Deploy(string country) => $"Армия: войска у границы, {country}";

        public static string Influence(string country, IntelOutcome outcome)
        {
            return outcome == IntelOutcome.Exposed ? $"{country}: операция раскрыта" : $"{country}: влияние";
        }

        public static string Mood(string group, GroupMood mood) => $"{group}: {Name(mood)}";

        public static string Market(MarketPhase phase) => $"Мировой рынок: {Name(phase)}";

        public static string Name(MarketPhase phase) => phase switch
        {
            MarketPhase.Boom => "подъём",
            MarketPhase.Slump => "спад",
            _ => "норма"
        };

        public static string Name(GroupMood mood) => mood switch
        {
            GroupMood.Support => "опора",
            GroupMood.Discontent => "недовольство",
            _ => "нейтралитет"
        };

        private static string Name(DiplomaticAction action) => action switch
        {
            DiplomaticAction.Aid => "помощь",
            DiplomaticAction.Trade => "торговый договор",
            DiplomaticAction.Security => "пакт безопасности",
            DiplomaticAction.Pressure => "давление",
            _ => string.Empty
        };

        private static string Name(ArmyOrder order) => order switch
        {
            ArmyOrder.Drills => "учения",
            ArmyOrder.Rearm => "перевооружение",
            ArmyOrder.Downsize => "сокращение",
            ArmyOrder.Parade => "парад",
            _ => string.Empty
        };
    }
}
