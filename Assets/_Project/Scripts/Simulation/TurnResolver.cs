using System;
using System.Collections.Generic;
using PresidentSimulator.Diplomacy;
using PresidentSimulator.Technology;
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
        private readonly IReadOnlyList<TechDefinition> _techs;

        public TurnResolver(BalanceConfig config, IReadOnlyList<TechDefinition> techs = null)
        {
            _config = config;
            _techs = techs;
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
                return new MonthReport(state.Month, 0d, 0d, 0f, 0f, state.LastAnnualGrowth, 0f, state.Outcome, null);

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
            var completed = TechRules.Advance(state, _techs, _config);
            state.Month++;
            state.Outcome = EvaluateOutcome(state);

            return new MonthReport(state.Month, gdpDelta, treasuryDelta, approvalDelta, armyDelta, growth, shock, state.Outcome, completed != null ? completed.Title : null);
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
            var hostility = _config.HostileGrowthPenalty * DiplomacyRules.HostileCount(state);
            return _config.BaseAnnualGrowth + investment - taxDrag + trade - hostility + TechRules.Effects(state, _techs).Growth;
        }

        private double MonthlyBudgetBalance(GameState state)
        {
            var policy = state.Policy;
            return (policy.TaxRate - policy.SpendingRate) * state.Gdp / MonthsPerYear;
        }

        private double MonthlyDebtInterest(GameState state)
        {
            if (state.Treasury >= 0d)
                return 0d;

            return state.Treasury * _config.DebtAnnualInterest * TechRules.Effects(state, _techs).InterestMultiplier / MonthsPerYear;
        }

        private float ApprovalTarget(GameState state, float annualGrowth)
        {
            var policy = state.Policy;
            var social = SocialApproval(policy.SocialSpending);
            var taxes = TaxApproval(policy.TaxRate);
            var growth = _config.GrowthApprovalPerPoint * annualGrowth * Percent;
            var debt = _config.DebtApprovalPenaltyPerPoint * (float)state.DebtRatio * Percent;
            var secureLevel = _config.SecureArmyLevel + _config.HostileSecurityDemand * DiplomacyRules.HostileCount(state);
            var insecurity = _config.InsecurityApprovalPenaltyPerPoint * Mathf.Max(0f, secureLevel - state.Army);
            var pressure = DifficultyRules.PressureMultiplier(state.Difficulty, _config);
            var fatigue = _config.ApprovalFatiguePerYear * pressure * state.Month / MonthsPerYear;
            var difficulty = DifficultyRules.ApprovalOffset(state.Difficulty, _config);
            var deficit = _config.DeficitApprovalPenaltyPerPoint * Mathf.Max(0f, policy.SpendingRate - policy.TaxRate - _config.ToleratedDeficit) * Percent;
            var target = _config.BaseApproval + difficulty + social - taxes + growth - debt - deficit - insecurity - fatigue + TechRules.Effects(state, _techs).Approval;
            return Mathf.Clamp(target, 0f, MaxStat);
        }

        private float SocialApproval(float socialSpending)
        {
            var capped = Mathf.Min(socialSpending, _config.SocialSoftCap);
            var excess = Mathf.Max(0f, socialSpending - _config.SocialSoftCap);
            return (_config.SocialApprovalPerPoint * capped + _config.SocialApprovalAboveCap * excess) * Percent;
        }

        private float TaxApproval(float taxRate)
        {
            var delta = (taxRate - _config.NeutralTaxRate) * Percent;
            var perPoint = _config.TaxApprovalPenaltyPerPoint;
            return delta >= 0f ? perPoint * delta : perPoint * _config.TaxCutApprovalShare * delta;
        }

        private float ArmyTarget(GameState state)
        {
            var own = _config.ArmyPerDefensePoint * state.Policy.DefenseSpending * Percent;
            var allies = _config.SecurityArmyBonus * DiplomacyRules.SecurityCount(state);
            return Mathf.Clamp(own + allies + TechRules.Effects(state, _techs).Army, 0f, MaxStat);
        }

        private float RollShock(GameState state)
        {
            var years = (float)state.Month / MonthsPerYear;
            var amplitude = (_config.ShockBaseAmplitude + _config.ShockAmplitudePerYear * years) * DifficultyRules.PressureMultiplier(state.Difficulty, _config);
            var random = new System.Random(unchecked(state.Seed * SeedMultiplier + state.Month));
            var unit = (float)random.NextDouble() * 2f - 1f;
            return unit * amplitude;
        }
    }
}
