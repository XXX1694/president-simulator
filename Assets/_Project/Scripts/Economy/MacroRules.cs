using PresidentSimulator.Simulation;
using PresidentSimulator.World;
using UnityEngine;

namespace PresidentSimulator.Economy
{
    public static class MacroRules
    {
        private const float Percent = 100f;

        public static void EnsureStarted(GameState state, BalanceConfig config, CountryDefinition country = null)
        {
            if (state.Inflation <= 0f)
                state.Inflation = country != null && country.StartInflation > 0f ? country.StartInflation : config.BaseInflation;
            if (state.Unemployment <= 0f)
                state.Unemployment = country != null && country.StartUnemployment > 0f ? country.StartUnemployment : config.NaturalUnemployment;
        }

        public static float InflationTarget(GameState state, BalanceConfig config, float annualGrowth, float lawBudgetShare)
        {
            var policy = state.Policy;
            var gap = policy.SpendingRate - policy.TaxRate - lawBudgetShare;
            var target = config.BaseInflation
                + config.DeficitInflation * (1f + config.BoomInflationBoost * MarketRules.Boom(state)) * Mathf.Max(0f, gap)
                - config.SurplusDisinflation * Mathf.Max(0f, -gap)
                + config.OverheatInflation * Mathf.Max(0f, annualGrowth - config.PotentialGrowth)
                + (state.HasLoan ? config.LoanInflation : 0f);
            return Mathf.Clamp(target, config.MinInflation, config.MaxInflation);
        }

        public static float UnemploymentTarget(GameState state, BalanceConfig config, float annualGrowth)
        {
            var target = config.NaturalUnemployment
                - config.OkunFactor * (annualGrowth - config.TrendGrowth)
                + config.TaxWedge * Mathf.Max(0f, state.Policy.TaxRate - config.NeutralTaxRate);
            return Mathf.Clamp(target, config.MinUnemployment, config.MaxUnemployment);
        }

        public static void Advance(GameState state, BalanceConfig config, float annualGrowth, float lawBudgetShare)
        {
            state.Inflation = Mathf.Lerp(state.Inflation, InflationTarget(state, config, annualGrowth, lawBudgetShare), config.InflationInertia);
            state.Unemployment = Mathf.Lerp(state.Unemployment, UnemploymentTarget(state, config, annualGrowth), config.UnemploymentInertia);
        }

        public static float InflationApproval(GameState state, BalanceConfig config)
        {
            return -config.InflationApprovalPenaltyPerPoint * Mathf.Max(0f, state.Inflation - config.ToleratedInflation) * Percent;
        }

        public static float UnemploymentApproval(GameState state, BalanceConfig config)
        {
            return -config.UnemploymentApprovalPenaltyPerPoint * Mathf.Max(0f, state.Unemployment - config.ToleratedUnemployment) * Percent;
        }

        public static float GrowthDrag(GameState state, BalanceConfig config)
        {
            return -config.InflationGrowthDrag * Mathf.Max(0f, state.Inflation - config.HighInflation);
        }

        public static float DemandGrowth(GameState state, BalanceConfig config, float lawBudgetShare)
        {
            var gap = state.Policy.SpendingRate - state.Policy.TaxRate - lawBudgetShare;
            var slack = 1f + config.SlumpStimulusBoost * MarketRules.Slump(state);
            return gap >= 0f
                ? Mathf.Min(config.DeficitStimulus * gap, config.StimulusCap) * slack
                : config.SurplusDrag * gap;
        }

        public static float InterestPremium(GameState state, BalanceConfig config)
        {
            return config.InflationInterestPass * Mathf.Max(0f, state.Inflation - config.ToleratedInflation);
        }
    }
}
