using PresidentSimulator.Diplomacy;

namespace PresidentSimulator.Simulation
{
    public static class IndicatorRules
    {
        public static IndicatorLevel Approval(GameState state, BalanceConfig config)
        {
            if (state.Approval < config.OustedApproval + config.AlertApprovalMargin)
                return IndicatorLevel.Danger;
            return state.Approval < config.ReelectionApproval ? IndicatorLevel.Attention : IndicatorLevel.Normal;
        }

        public static IndicatorLevel Treasury(GameState state, BalanceConfig config)
        {
            if (state.DebtRatio > DangerousDebt(config))
                return IndicatorLevel.Danger;
            return state.DebtRatio > config.ToleratedDebt ? IndicatorLevel.Attention : IndicatorLevel.Normal;
        }

        public static float DangerousDebt(BalanceConfig config) => config.BankruptcyDebtRatio - config.AlertDebtMargin;

        public static IndicatorLevel Inflation(GameState state, BalanceConfig config)
        {
            if (state.Inflation > config.HighInflation)
                return IndicatorLevel.Danger;
            return state.Inflation > config.ToleratedInflation ? IndicatorLevel.Attention : IndicatorLevel.Normal;
        }

        public static IndicatorLevel Unemployment(GameState state, BalanceConfig config)
        {
            return state.Unemployment > config.ToleratedUnemployment ? IndicatorLevel.Attention : IndicatorLevel.Normal;
        }

        public static IndicatorLevel Army(GameState state, BalanceConfig config)
        {
            return state.Army < SecureArmyLevel(state, config) ? IndicatorLevel.Attention : IndicatorLevel.Normal;
        }

        public static float SecureArmyLevel(GameState state, BalanceConfig config)
        {
            return config.SecureArmyLevel + config.HostileSecurityDemand * DiplomacyRules.HostileCount(state);
        }
    }
}
