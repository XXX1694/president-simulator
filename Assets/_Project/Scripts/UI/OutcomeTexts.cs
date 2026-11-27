using PresidentSimulator.Simulation;

namespace PresidentSimulator.UI
{
    public static class OutcomeTexts
    {
        public static string Title(GameOutcome outcome) => outcome switch
        {
            GameOutcome.Reelected => "Вы переизбраны",
            GameOutcome.LostElection => "Поражение на выборах",
            GameOutcome.Bankrupt => "Государство обанкротилось",
            GameOutcome.Ousted => "Вынужденная отставка",
            _ => string.Empty
        };

        public static string Description(GameOutcome outcome) => outcome switch
        {
            GameOutcome.Reelected => "Народ доверил вам второй срок. Степь помнит тех, кто строит.",
            GameOutcome.LostElection => "Срок закончился, и избиратели выбрали другого кандидата. На выборах решает рейтинг.",
            GameOutcome.Bankrupt => "Долг вырос больше, чем готовы были терпеть кредиторы. Следите за бюджетом.",
            GameOutcome.Ousted => "Рейтинг рухнул, площади заполнили протесты. Следите за налогами и социальными расходами.",
            _ => string.Empty
        };

        public static bool IsVictory(GameOutcome outcome) => outcome == GameOutcome.Reelected;
    }
}
