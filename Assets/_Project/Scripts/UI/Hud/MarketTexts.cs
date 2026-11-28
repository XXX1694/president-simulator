using PresidentSimulator.Economy;

namespace PresidentSimulator.UI
{
    public static class MarketTexts
    {
        public static string Describe(MarketPhase phase, bool rising) => $"{Name(phase)}, {(rising ? "растёт" : "падает")}";

        public static string Name(MarketPhase phase) => phase switch
        {
            MarketPhase.Boom => "подъём",
            MarketPhase.Slump => "спад",
            _ => "ровно"
        };
    }
}
