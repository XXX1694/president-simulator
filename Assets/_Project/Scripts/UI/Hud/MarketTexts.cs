using PresidentSimulator.Economy;
using PresidentSimulator.Journal;

namespace PresidentSimulator.UI
{
    public static class MarketTexts
    {
        public static string Describe(MarketPhase phase, bool rising) => $"{JournalTexts.Name(phase)}, {(rising ? "растёт" : "падает")}";
    }
}
