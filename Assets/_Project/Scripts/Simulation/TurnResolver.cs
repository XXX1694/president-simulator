using System;
using System.Collections.Generic;
using PresidentSimulator.Diplomacy;
using PresidentSimulator.Economy;
using PresidentSimulator.Journal;
using PresidentSimulator.Laws;
using PresidentSimulator.Military;
using PresidentSimulator.Promises;
using PresidentSimulator.Society;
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
        private const int MaxHistory = 240;

        private readonly BalanceConfig _config;
        private readonly IReadOnlyList<TechDefinition> _techs;
        private readonly IReadOnlyList<PromiseDefinition> _promises;
        private readonly IReadOnlyList<LawDefinition> _laws;
        private readonly IReadOnlyList<SocialGroupDefinition> _groups;
        private readonly ArmyRules _army;

        public TurnResolver(BalanceConfig config, IReadOnlyList<TechDefinition> techs = null, IReadOnlyList<PromiseDefinition> promises = null, IReadOnlyList<LawDefinition> laws = null, IReadOnlyList<SocialGroupDefinition> groups = null)
        {
            _config = config;
            _techs = techs;
            _promises = promises;
            _laws = laws;
            _groups = groups;
            _army = new ArmyRules(config);
        }

        public Forecast Forecast(GameState state)
        {
            var growth = ExpectedAnnualGrowth(state);
            return new Forecast(
                MonthlyBudgetBalance(state),
                growth,
                ApprovalTarget(state, growth),
                ArmyTarget(state),
                MacroRules.InflationTarget(state, _config, growth, LawRules.Effects(state, _laws).Budget),
                MacroRules.UnemploymentTarget(state, _config, growth));
        }

        public MonthReport Advance(GameState state)
        {
            if (state.IsOver)
                return new MonthReport(state.Month, 0d, 0d, 0f, 0f, state.LastAnnualGrowth, 0f, state.Outcome, null);

            state.Policy.Sanitize(_config);
            MacroRules.EnsureStarted(state, _config);

            var before = IndicatorSnapshot.BeforeTurn(state);
            var shock = RollShock(state);
            var expected = ExpectedAnnualGrowth(state);
            var growth = expected + shock;
            var treasuryDelta = MonthlyBudgetBalance(state) + MonthlyDebtInterest(state);
            var gdpDelta = state.Gdp * growth / MonthsPerYear;
            var approvalTarget = ApprovalTarget(state, growth);
            var approvalDelta = (approvalTarget - state.Approval) * _config.ApprovalInertia;
            var armyDelta = (ArmyTarget(state) - state.Army) * _config.ArmyInertia;
            var research = ResearchBonus(state);
            var lawBudget = LawRules.Effects(state, _laws).Budget;

            state.Treasury += treasuryDelta;
            state.Gdp += gdpDelta;
            state.Approval = Mathf.Clamp(state.Approval + approvalDelta, 0f, MaxStat);
            state.Army = Mathf.Clamp(state.Army + armyDelta, 0f, MaxStat);
            state.LastAnnualGrowth = growth;
            _army.Advance(state);
            SocietyRules.Advance(state, _groups, _config, expected);
            MacroRules.Advance(state, _config, growth, lawBudget);
            var completed = TechRules.Advance(state, _techs, _config, research);
            state.Month++;
            ReportMarket(state);
            if (completed != null)
                JournalRules.Add(state, JournalKind.Technology, JournalTexts.Technology(completed.Title));
            treasuryDelta -= LoanRules.Settle(state);
            ReportMoods(state);
            Record(state, lawBudget);
            ApplyPromise(state);
            state.BeforeTurn = before;
            state.Outcome = EvaluateOutcome(state);

            return new MonthReport(state.Month, gdpDelta, treasuryDelta, approvalDelta, armyDelta, growth, shock, state.Outcome, completed != null ? completed.Title : null);
        }

        public int MonthsLeft(GameState state) => Math.Max(0, _config.TermLengthMonths - state.Month);

        public float NextArmy(GameState state)
        {
            return Mathf.Clamp(state.Army + (ArmyTarget(state) - state.Army) * _config.ArmyInertia, 0f, MaxStat);
        }

        public float ResearchBonus(GameState state)
        {
            return LawRules.Effects(state, _laws).Research + SocietyRules.Effects(state, _groups, _config).Research;
        }

        public List<GrowthFactor> GrowthBreakdown(GameState state)
        {
            var policy = state.Policy;
            return new List<GrowthFactor>
            {
                new(GrowthFactorKind.Base, _config.BaseAnnualGrowth),
                new(GrowthFactorKind.Investment, _config.InvestmentGrowthFactor * policy.EconomySpending),
                new(GrowthFactorKind.Taxes, -(_config.TaxGrowthDrag * Mathf.Max(0f, policy.TaxRate - _config.NeutralTaxRate))),
                new(GrowthFactorKind.Trade, _config.TradeGrowthBonus * DiplomacyRules.TradeCount(state)),
                new(GrowthFactorKind.Hostility, -(_config.HostileGrowthPenalty * DiplomacyRules.HostileCount(state))),
                new(GrowthFactorKind.Science, TechRules.Effects(state, _techs).Growth),
                new(GrowthFactorKind.Laws, LawRules.Effects(state, _laws).Growth),
                new(GrowthFactorKind.Inflation, MacroRules.GrowthDrag(state, _config)),
                new(GrowthFactorKind.Society, SocietyRules.Effects(state, _groups, _config).Growth),
                new(GrowthFactorKind.Demand, MacroRules.DemandGrowth(state, _config, LawRules.Effects(state, _laws).Budget)),
                new(GrowthFactorKind.Market, MarketRules.Growth(state, _config))
            };
        }

        public BudgetBreakdown Budget(GameState state)
        {
            var policy = state.Policy;
            var monthlyGdp = state.Gdp / MonthsPerYear;
            return new BudgetBreakdown(
                policy.TaxRate * monthlyGdp,
                policy.EconomySpending * monthlyGdp,
                policy.SocialSpending * monthlyGdp,
                policy.DefenseSpending * monthlyGdp,
                LawRules.Effects(state, _laws).Budget * monthlyGdp,
                MonthlyDebtInterest(state),
                MarketRules.Revenue(state) * monthlyGdp);
        }

        public List<ApprovalFactor> ApprovalBreakdown(GameState state)
        {
            return ApprovalFactors(state, ExpectedAnnualGrowth(state));
        }

        private void ApplyPromise(GameState state)
        {
            if (state.Month < _config.TermLengthMonths)
                return;

            state.PromiseEffect = PromiseRules.ElectionEffect(state, PromiseRules.Find(_promises, state.PromiseId));
            state.ElectionResult = ElectionRules.Result(state, _config, Outlook(state), state.PromiseEffect);
            state.Approval = Mathf.Clamp(state.Approval + state.PromiseEffect, 0f, MaxStat);
        }

        public float ElectionForecast(GameState state)
        {
            return state.Month >= _config.TermLengthMonths ? state.ElectionResult : ElectionRules.Forecast(state, _config, Outlook(state));
        }

        public float Outlook(GameState state)
        {
            var ahead = JsonUtility.FromJson<GameState>(JsonUtility.ToJson(state));
            ahead.Policy.Sanitize(_config);
            MacroRules.EnsureStarted(ahead, _config);
            var habitualTax = MacroRules.HabitualTax(ahead, _config);
            var sum = 0f;
            for (var month = 0; month < _config.ElectionOutlookMonths; month++)
            {
                StepAhead(ahead, habitualTax);
                sum += ahead.Approval;
            }

            return sum / _config.ElectionOutlookMonths;
        }

        private void StepAhead(GameState state, float habitualTax)
        {
            var growth = ExpectedAnnualGrowth(state);
            var lawBudget = LawRules.Effects(state, _laws).Budget;
            var target = ApprovalTarget(state, growth, habitualTax);
            state.Treasury += MonthlyBudgetBalance(state) + MonthlyDebtInterest(state);
            state.Gdp += state.Gdp * growth / MonthsPerYear;
            state.Approval = Mathf.Clamp(state.Approval + (target - state.Approval) * _config.ApprovalInertia, 0f, MaxStat);
            state.Army = Mathf.Clamp(state.Army + (ArmyTarget(state) - state.Army) * _config.ArmyInertia, 0f, MaxStat);
            state.LastAnnualGrowth = growth;
            SocietyRules.Advance(state, _groups, _config, growth);
            MacroRules.Advance(state, _config, growth, lawBudget);
            state.Month++;
            Record(state, lawBudget);
        }

        private void ReportMarket(GameState state)
        {
            var before = MarketRules.Phase(state, _config);
            MarketRules.Refresh(state, _config);
            var now = MarketRules.Phase(state, _config);
            if (now != before)
                JournalRules.Add(state, JournalKind.Economy, JournalTexts.Market(now));
        }

        private void ReportMoods(GameState state)
        {
            foreach (var group in SocietyRules.SettleMoods(state, _groups, _config))
                JournalRules.Add(state, JournalKind.Society, JournalTexts.Mood(group.Title, SocietyRules.Find(state, group.Id).Mood));
        }

        private static void Record(GameState state, float lawBudget)
        {
            state.History ??= new List<MonthRecord>();
            state.History.Add(new MonthRecord
            {
                Month = state.Month,
                Approval = state.Approval,
                Growth = state.LastAnnualGrowth,
                Inflation = state.Inflation,
                Unemployment = state.Unemployment,
                Treasury = state.Treasury,
                Gdp = state.Gdp,
                BudgetGap = MacroRules.BudgetGap(state, lawBudget),
                TaxRate = state.Policy.TaxRate
            });
            if (state.History.Count > MaxHistory)
                state.History.RemoveRange(0, state.History.Count - MaxHistory);
        }

        private GameOutcome EvaluateOutcome(GameState state)
        {
            if (state.DebtRatio > _config.BankruptcyDebtRatio)
                return GameOutcome.Bankrupt;
            if (state.Month >= _config.TermLengthMonths)
                return state.ElectionResult >= _config.ReelectionApproval ? GameOutcome.Reelected : GameOutcome.LostElection;
            if (state.Approval < _config.OustedApproval)
                return GameOutcome.Ousted;

            return GameOutcome.InProgress;
        }

        private float ExpectedAnnualGrowth(GameState state)
        {
            var total = 0f;
            foreach (var factor in GrowthBreakdown(state))
                total += factor.Value;
            return total;
        }

        private double MonthlyBudgetBalance(GameState state)
        {
            var policy = state.Policy;
            var share = policy.TaxRate - policy.SpendingRate + LawRules.Effects(state, _laws).Budget + MarketRules.Revenue(state);
            return share * state.Gdp / MonthsPerYear;
        }

        private double MonthlyDebtInterest(GameState state)
        {
            if (state.Treasury >= 0d)
                return 0d;

            var rate = (_config.DebtAnnualInterest + MacroRules.InterestPremium(state, _config)) * TechRules.Effects(state, _techs).InterestMultiplier;
            return state.Treasury * rate / MonthsPerYear;
        }

        private float ApprovalTarget(GameState state, float annualGrowth, float? habitualTax = null)
        {
            var target = 0f;
            foreach (var factor in ApprovalFactors(state, annualGrowth, habitualTax))
                target += factor.Value;
            return Mathf.Clamp(target, 0f, MaxStat);
        }

        private List<ApprovalFactor> ApprovalFactors(GameState state, float annualGrowth, float? habitualTax = null)
        {
            var policy = state.Policy;
            var secureLevel = IndicatorRules.SecureArmyLevel(state, _config);
            var pressure = DifficultyRules.PressureMultiplier(state.Difficulty, _config);
            return new List<ApprovalFactor>
            {
                new(ApprovalFactorKind.Base, _config.BaseApproval + DifficultyRules.ApprovalOffset(state.Difficulty, _config)),
                new(ApprovalFactorKind.Social, SocialApproval(policy.SocialSpending)),
                new(ApprovalFactorKind.Taxes, -TaxApproval(habitualTax ?? MacroRules.HabitualTax(state, _config))),
                new(ApprovalFactorKind.Growth, GrowthApproval(annualGrowth)),
                new(ApprovalFactorKind.Debt, -_config.DebtApprovalPenaltyPerPoint * Mathf.Max(0f, (float)state.DebtRatio - _config.ToleratedDebt) * Percent),
                new(ApprovalFactorKind.Deficit, -_config.DeficitApprovalPenaltyPerPoint * Mathf.Max(0f, policy.SpendingRate - policy.TaxRate - _config.ToleratedDeficit) * Percent),
                new(ApprovalFactorKind.Security, -_config.InsecurityApprovalPenaltyPerPoint * Mathf.Max(0f, secureLevel - state.Army)),
                new(ApprovalFactorKind.Fatigue, -_config.ApprovalFatiguePerYear * pressure * state.Month / MonthsPerYear),
                new(ApprovalFactorKind.Science, TechRules.Effects(state, _techs).Approval),
                new(ApprovalFactorKind.Laws, LawRules.Effects(state, _laws).Approval),
                new(ApprovalFactorKind.Inflation, MacroRules.InflationApproval(state, _config)),
                new(ApprovalFactorKind.Unemployment, MacroRules.UnemploymentApproval(state, _config)),
                new(ApprovalFactorKind.Society, SocietyRules.Effects(state, _groups, _config).Approval),
                new(ApprovalFactorKind.Reserves, MacroRules.ReserveApproval(state, _config))
            };
        }

        private float GrowthApproval(float annualGrowth)
        {
            var felt = Mathf.Min(annualGrowth, _config.GrowthSoftCap);
            var excess = Mathf.Max(0f, annualGrowth - _config.GrowthSoftCap);
            return (_config.GrowthApprovalPerPoint * felt + _config.GrowthApprovalAboveCap * excess) * Percent;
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
            var bonus = TechRules.Effects(state, _techs).Army + LawRules.Effects(state, _laws).Army + SocietyRules.Effects(state, _groups, _config).Army;
            return Mathf.Clamp(own + allies + bonus, 0f, MaxStat);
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
