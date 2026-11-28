using PresidentSimulator.Journal;
using PresidentSimulator.Simulation;

namespace PresidentSimulator.Economy
{
    public sealed class LoanRules
    {
        private readonly BalanceConfig _config;

        public LoanRules(BalanceConfig config)
        {
            _config = config;
        }

        public double Amount(GameState state) => state.Gdp * _config.LoanShare;

        public double Repayment(GameState state) => Amount(state) * (1d + _config.LoanPremium);

        public int DueMonth(GameState state) => state.Month + _config.LoanTermMonths;

        public bool FitsTerm(GameState state) => DueMonth(state) < _config.TermLengthMonths;

        public bool CanTake(GameState state) => !state.IsOver && !state.HasLoan && FitsTerm(state);

        public bool TryTake(GameState state)
        {
            if (!CanTake(state))
                return false;

            state.LoanDue = Repayment(state);
            state.LoanDueMonth = DueMonth(state);
            state.Treasury += Amount(state);
            JournalRules.Add(state, JournalKind.Economy, JournalTexts.LoanTaken);
            return true;
        }

        public static double Settle(GameState state)
        {
            if (!state.HasLoan || state.Month < state.LoanDueMonth)
                return 0d;

            var repaid = state.LoanDue;
            state.Treasury -= repaid;
            state.LoanDue = 0d;
            state.LoanDueMonth = GameState.Never;
            JournalRules.Add(state, JournalKind.Economy, JournalTexts.LoanRepaid);
            return repaid;
        }
    }
}
