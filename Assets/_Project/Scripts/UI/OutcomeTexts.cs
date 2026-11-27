using PresidentSimulator.Simulation;

namespace PresidentSimulator.UI
{
    public static class OutcomeTexts
    {
        public static string Title(GameOutcome outcome) => outcome switch
        {
            GameOutcome.Reelected => "Переизбраны",
            GameOutcome.LostElection => "Поражение на выборах",
            GameOutcome.Bankrupt => "Банкротство",
            GameOutcome.Ousted => "Отставка",
            _ => string.Empty
        };

        public static string Description(GameOutcome outcome) => outcome switch
        {
            GameOutcome.Reelected => "Народ доверил вам второй срок.",
            GameOutcome.LostElection => "Избиратели выбрали другого.",
            GameOutcome.Bankrupt => "Долг превысил предел.",
            GameOutcome.Ousted => "Рейтинг рухнул, начались протесты.",
            _ => string.Empty
        };

        public static bool IsVictory(GameOutcome outcome) => outcome == GameOutcome.Reelected;
    }
}
