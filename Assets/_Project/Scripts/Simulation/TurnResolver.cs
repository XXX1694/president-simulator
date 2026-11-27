using System;
using PresidentSimulator.Diplomacy;
using UnityEngine;

namespace PresidentSimulator.Simulation
{
    public sealed class TurnResolver
    {
        private const int MonthsPerYear = 12;
        private const float Percent = 100f;
        private const float MaxStat = 100f;
        private const int SeedMultiplier = 7919;

        private readonly BalanceConfig _config;

        public TurnResolver(BalanceConfig config)
        {
            _config = config;
        }

        public Forecast Forecast(GameState state)
        {
            var growth = ExpectedAnnualGrowth(state);
            return new Forecast(
                MonthlyBudgetBalance(state),
                growth,
                ApprovalTarget(state, growth),
                ArmyTarget(state));
        }

        public MonthReport Advance(GameState state)
        {
            if (state.IsOver)
                return new MonthReport(state.Month, 0d, 0d, 0f, 0f, state.LastAnnualGrowth, 0f, state.Outcome);

            state.Policy.Sanitize(_config);

            var shock = RollShock(state);
            var growth = ExpectedAnnualGrowth(state) + shock;
            var treasuryDelta = MonthlyBudgetBalance(state) + MonthlyDebtInterest(state);
            var gdpDelta = state.Gdp * growth / MonthsPerYear;
            var approvalTarget = ApprovalTarget(state, growth);
            var approvalDelta = (approvalTarget - state.Approval) * _config.ApprovalInertia;
            var armyDelta = (ArmyTarget(state) - state.Army) * _config.ArmyInertia;

            state.Treasury += treasuryDelta;
            state.Gdp += gdpDelta;
            state.Approval = Mathf.Clamp(state.Approval + approvalDelta, 0f, MaxStat);
            state.Army = Mathf.Clamp(state.Army + armyDelta, 0f, MaxStat);
            state.LastAnnualGrowth = growth;
            state.Month++;
            state.Outcome = EvaluateOutcome(state);

            return new MonthReport(state.Month, gdpDelta, treasuryDelta, approvalDelta, armyDelta, growth, shock, state.Outcome);
        }

        public int MonthsLeft(GameState state) => Math.Max(0, _config.TermLengthMonths - state.Month);

        private GameOutcome EvaluateOutcome(GameState state)
        {
            if (state.DebtRatio > _config.BankruptcyDebtRatio)
                return GameOutcome.Bankrupt;
            if (state.Approval < _config.OustedApproval)
                return GameOutcome.Ousted;
            if (state.Month < _config.TermLengthMonths)
                return GameOutcome.InProgress;

            return state.Approval >= _config.ReelectionApproval ? GameOutcome.Reelected : GameOutcome.LostElection;
        }

        private float ExpectedAnnualGrowth(GameState state)
        {
            var policy = state.Policy;
            var investment = _config.InvestmentGrowthFactor * policy.EconomySpending;
            var taxDrag = _config.TaxGrowthDrag * Mathf.Max(0f, policy.TaxRate - _config.NeutralTaxRate);
            var trade = _config.TradeGrowthBonus * DiplomacyRules.TradeCount(state);
            return _config.BaseAnnualGrowth + investment - taxDrag + trade;
        }

        private double MonthlyBudgetBalance(GameState state)
        {
            var policy = state.Policy;
            return (policy.TaxRate - policy.SpendingRate) * state.Gdp / MonthsPerYear;
        }

        private double MonthlyDebtInterest(GameState state)
        {
            return state.Treasury < 0d ? state.Treasury * _config.DebtAnnualInterest / MonthsPerYear : 0d;
        }

        private float ApprovalTarget(GameState state, float annualGrowth)
        {
            var policy = state.Policy;
            var social = _config.SocialApprovalPerPoint * policy.SocialSpending * Percent;
            var taxes = _config.TaxApprovalPenaltyPerPoint * (policy.TaxRate - _config.NeutralTaxRate) * Percent;
            var growth = _config.GrowthApprovalPerPoint * annualGrowth * Percent;
            var debt = _config.DebtApprovalPenaltyPerPoint * (float)state.DebtRatio * Percent;
            var insecurity = _config.InsecurityApprovalPenaltyPerPoint * Mathf.Max(0f, _config.SecureArmyLevel - state.Army);
            var target = _config.BaseApproval + social - taxes + growth - debt - insecurity;
            return Mathf.Clamp(target, 0f, MaxStat);
        }

        private float ArmyTarget(GameState state)
        {
            var own = _config.ArmyPerDefensePoint * state.Policy.DefenseSpending * Percent;
            var allies = _config.SecurityArmyBonus * DiplomacyRules.SecurityCount(state);
            return Mathf.Clamp(own + allies, 0f, MaxStat);
        }

        private float RollShock(GameState state)
        {
            var years = (float)state.Month / MonthsPerYear;
            var amplitude = _config.ShockBaseAmplitude + _config.ShockAmplitudePerYear * years;
            var random = new System.Random(unchecked(state.Seed * SeedMultiplier + state.Month));
            var unit = (float)random.NextDouble() * 2f - 1f;
            return unit * amplitude;
        }
    }
}
