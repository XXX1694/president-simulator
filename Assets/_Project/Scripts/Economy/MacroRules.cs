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
            var gap = BudgetGap(state, lawBudgetShare);
            var target = config.BaseInflation
                + config.ImpulseInflation * (1f - MarketRules.Slump(state)) * Mathf.Max(0f, gap - UsualGap(state, config, gap))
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
            var target = InflationTarget(state, config, annualGrowth, lawBudgetShare);
            state.Inflation = Mathf.Lerp(state.Inflation, target, target > state.Inflation ? config.InflationInertia : config.InflationInertiaDown);
            state.Unemployment = Mathf.Lerp(state.Unemployment, UnemploymentTarget(state, config, annualGrowth), config.UnemploymentInertia);
        }

        public static float BudgetGap(GameState state, float lawBudgetShare)
        {
            return state.Policy.SpendingRate - state.Policy.TaxRate - lawBudgetShare;
        }

        public static float UsualGap(GameState state, BalanceConfig config, float currentGap)
        {
            if (state.History == null || state.History.Count == 0)
                return currentGap;

            var first = Mathf.Max(0, state.History.Count - config.ImpulseMemoryMonths);
            var sum = 0f;
            for (var i = first; i < state.History.Count; i++)
                sum += state.History[i].BudgetGap;
            return sum / (state.History.Count - first);
        }

        public static float HabitualTax(GameState state, BalanceConfig config)
        {
            var current = state.Policy.TaxRate;
            if (state.History == null || state.History.Count == 0)
                return current;

            var first = Mathf.Max(0, state.History.Count - (config.TaxMemoryMonths - 1));
            var sum = current;
            for (var i = first; i < state.History.Count; i++)
                sum += state.History[i].TaxRate;
            return Mathf.Max(current, sum / (state.History.Count - first + 1));
        }

        public static float ReserveApproval(GameState state, BalanceConfig config)
        {
            if (state.Gdp <= 0d)
                return 0f;

            var reserve = (float)(state.Treasury / state.Gdp);
            return -config.ReserveApprovalPenaltyPerPoint * Mathf.Max(0f, reserve - config.ToleratedReserve) * Percent;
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
            var gap = BudgetGap(state, lawBudgetShare);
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
