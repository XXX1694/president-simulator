using PresidentSimulator.Simulation;

namespace PresidentSimulator.UI
{
    public static class OutcomeTexts
    {
        public static string Title(GameOutcome outcome) => outcome switch
        {
            GameOutcome.Reelected => "Re-elected",
            GameOutcome.LostElection => "Defeated at the polls",
            GameOutcome.Bankrupt => "The state is bankrupt",
            GameOutcome.Ousted => "Forced to resign",
            _ => string.Empty
        };

        public static string Description(GameOutcome outcome) => outcome switch
        {
            GameOutcome.Reelected => "The people trusted you with a second term. The steppe remembers those who build.",
            GameOutcome.LostElection => "Your term is over and voters chose someone else. Approval decides elections.",
            GameOutcome.Bankrupt => "Debt grew beyond what lenders would carry. Keep the budget under control.",
            GameOutcome.Ousted => "Approval collapsed and protests filled the squares. Mind taxes and social spending.",
            _ => string.Empty
        };

        public static bool IsVictory(GameOutcome outcome) => outcome == GameOutcome.Reelected;
    }
}
