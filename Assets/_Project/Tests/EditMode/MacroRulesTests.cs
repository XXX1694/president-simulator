using System.Linq;
using NUnit.Framework;
using PresidentSimulator.Economy;
using PresidentSimulator.Simulation;
using UnityEngine;

namespace PresidentSimulator.Tests
{
    public sealed class MacroRulesTests
    {
        private const float CalmGrowth = 0.03f;

        private BalanceConfig _config;
        private TurnResolver _resolver;
        private GameState _state;

        [SetUp]
        public void SetUp()
        {
            _config = ScriptableObject.CreateInstance<BalanceConfig>();
            _resolver = new TurnResolver(_config);
            _state = new GameState
            {
                Seed = 3,
                Gdp = 260d,
                Treasury = 30d,
                Approval = 55f,
                Army = 40f,
                Inflation = _config.BaseInflation,
                Unemployment = _config.NaturalUnemployment,
                Policy = new Policy { TaxRate = 0.2f, SpendingRate = 0.2f }
            };
        }

        [TearDown]
        public void TearDown() => Object.DestroyImmediate(_config);

        [Test]
        public void InflationTarget_BalancedBudget_IsBase()
        {
            Assert.That(MacroRules.InflationTarget(_state, _config, CalmGrowth, 0f), Is.EqualTo(_config.BaseInflation).Within(1e-5f));
        }

        [Test]
        public void InflationTarget_Deficit_IsAboveBase()
        {
            _state.Policy.SpendingRate = 0.3f;

            Assert.That(MacroRules.InflationTarget(_state, _config, CalmGrowth, 0f), Is.EqualTo(_config.BaseInflation + _config.DeficitInflation * 0.1f).Within(1e-5f));
        }

        [Test]
        public void InflationTarget_Surplus_IsBelowBase()
        {
            _state.Policy.TaxRate = 0.3f;

            Assert.That(MacroRules.InflationTarget(_state, _config, CalmGrowth, 0f), Is.LessThan(_config.BaseInflation));
        }

        [Test]
        public void InflationTarget_Overheating_IsAboveBase()
        {
            Assert.That(MacroRules.InflationTarget(_state, _config, _config.PotentialGrowth + 0.05f, 0f), Is.GreaterThan(_config.BaseInflation));
        }

        [Test]
        public void InflationTarget_CostlyLaw_CountsAsDeficit()
        {
            Assert.That(MacroRules.InflationTarget(_state, _config, CalmGrowth, -0.02f), Is.GreaterThan(_config.BaseInflation));
        }

        [Test]
        public void UnemploymentTarget_HighTaxes_Rises()
        {
            var normal = MacroRules.UnemploymentTarget(_state, _config, CalmGrowth);
            _state.Policy.TaxRate = 0.35f;

            Assert.That(MacroRules.UnemploymentTarget(_state, _config, CalmGrowth), Is.GreaterThan(normal));
        }

        [Test]
        public void UnemploymentTarget_FastGrowth_Falls()
        {
            Assert.That(MacroRules.UnemploymentTarget(_state, _config, 0.08f), Is.LessThan(MacroRules.UnemploymentTarget(_state, _config, CalmGrowth)));
        }

        [Test]
        public void Advance_MovesPartWayToTarget()
        {
            _state.Policy.SpendingRate = 0.4f;
            var target = MacroRules.InflationTarget(_state, _config, CalmGrowth, 0f);

            MacroRules.Advance(_state, _config, CalmGrowth, 0f);

            Assert.That(_state.Inflation, Is.GreaterThan(_config.BaseInflation));
            Assert.That(_state.Inflation, Is.LessThan(target));
        }

        [Test]
        public void Advance_FreshState_StartsFromBaseValues()
        {
            var fresh = new GameState { Gdp = 100d, Approval = 50f, Policy = new Policy { TaxRate = 0.2f, SpendingRate = 0.2f } };

            _resolver.Advance(fresh);

            Assert.That(fresh.Inflation, Is.GreaterThan(0f));
            Assert.That(fresh.Unemployment, Is.GreaterThan(0f));
        }

        [Test]
        public void SuddenLoosening_OverheatsPrices_UnlessInSlump()
        {
            for (var month = 1; month <= _config.ImpulseMemoryMonths; month++)
                _state.History.Add(new MonthRecord { Month = month, BudgetGap = -0.09f });
            _state.Policy.TaxRate = 0.13f;
            _state.Policy.SpendingRate = 0.2f;
            var steady = _config.BaseInflation + _config.DeficitInflation * 0.07f;

            Assert.That(MacroRules.InflationTarget(_state, _config, CalmGrowth, 0f), Is.EqualTo(steady + _config.ImpulseInflation * 0.16f).Within(1e-5f));
            _state.MarketIndex = -1f;
            Assert.That(MacroRules.InflationTarget(_state, _config, CalmGrowth, 0f), Is.EqualTo(steady).Within(1e-5f));
        }

        [Test]
        public void LongStandingDeficit_HasNoImpulse()
        {
            for (var month = 1; month <= _config.ImpulseMemoryMonths; month++)
                _state.History.Add(new MonthRecord { Month = month, BudgetGap = 0.05f });
            _state.Policy.SpendingRate = 0.25f;

            Assert.That(MacroRules.InflationTarget(_state, _config, CalmGrowth, 0f), Is.EqualTo(_config.BaseInflation + _config.DeficitInflation * 0.05f).Within(1e-5f));
        }

        [Test]
        public void Inflation_FallsSlowerThanItRises()
        {
            _state.Inflation = 0.2f;
            var target = MacroRules.InflationTarget(_state, _config, CalmGrowth, 0f);

            MacroRules.Advance(_state, _config, CalmGrowth, 0f);

            Assert.That(_state.Inflation, Is.EqualTo(Mathf.Lerp(0.2f, target, _config.InflationInertiaDown)).Within(1e-6f));
            Assert.That(_config.InflationInertiaDown, Is.LessThan(_config.InflationInertia));
        }

        [Test]
        public void TaxCut_IsCreditedGraduallyOverAYear()
        {
            RememberTax(0.25f, _config.TaxMemoryMonths);
            _state.Policy.TaxRate = 0.19f;

            var expected = (0.25f * (_config.TaxMemoryMonths - 1) + 0.19f) / _config.TaxMemoryMonths;
            Assert.That(MacroRules.HabitualTax(_state, _config), Is.EqualTo(expected).Within(1e-5f));

            _state.History.Clear();
            RememberTax(0.19f, _config.TaxMemoryMonths);
            Assert.That(MacroRules.HabitualTax(_state, _config), Is.EqualTo(0.19f).Within(1e-5f));
        }

        [Test]
        public void TaxHike_HurtsAtOnce()
        {
            RememberTax(0.2f, _config.TaxMemoryMonths);
            _state.Policy.TaxRate = 0.26f;

            Assert.That(MacroRules.HabitualTax(_state, _config), Is.EqualTo(0.26f));
        }

        [Test]
        public void FirstMonth_TaxIsTakenAsSet()
        {
            _state.Policy.TaxRate = 0.12f;

            Assert.That(MacroRules.HabitualTax(_state, _config), Is.EqualTo(0.12f));
        }

        [Test]
        public void FreshTaxCut_IsCreditedOneMonthAtATime()
        {
            RememberTax(0.25f, _config.TaxMemoryMonths);
            _state.Policy.TaxRate = 0.25f;
            var before = TaxFactor();

            _state.Policy.TaxRate = 0.19f;
            var fresh = TaxFactor();

            _state.History.Clear();
            RememberTax(0.19f, _config.TaxMemoryMonths);
            var settled = TaxFactor();

            Assert.That(settled, Is.GreaterThan(before));
            Assert.That(fresh - before, Is.EqualTo((settled - before) / _config.TaxMemoryMonths).Within(1e-3f));
        }

        [Test]
        public void HoardedTreasury_CostsApproval()
        {
            _state.Treasury = _state.Gdp * 0.1d;
            var modest = _resolver.Forecast(_state).ApprovalTarget;
            _state.Treasury = _state.Gdp * (_config.ToleratedReserve + 0.1d);

            Assert.That(_resolver.Forecast(_state).ApprovalTarget, Is.EqualTo(modest - 10f * _config.ReserveApprovalPenaltyPerPoint).Within(1e-3f));
        }

        [Test]
        public void HighInflation_LowersApprovalTarget()
        {
            var calm = _resolver.Forecast(_state).ApprovalTarget;
            _state.Inflation = _config.ToleratedInflation + 0.03f;

            Assert.That(_resolver.Forecast(_state).ApprovalTarget, Is.EqualTo(calm - 3f * _config.InflationApprovalPenaltyPerPoint).Within(1e-3f));
        }

        [Test]
        public void HighUnemployment_LowersApprovalTarget()
        {
            var calm = _resolver.Forecast(_state).ApprovalTarget;
            _state.Unemployment = _config.ToleratedUnemployment + 0.05f;

            Assert.That(_resolver.Forecast(_state).ApprovalTarget, Is.LessThan(calm));
        }

        [Test]
        public void HighInflation_MakesDebtCostlier()
        {
            _state.Treasury = -50d;
            var calm = _resolver.Budget(_state).Interest;
            _state.Inflation = _config.ToleratedInflation + 0.1f;

            Assert.That(_resolver.Budget(_state).Interest, Is.LessThan(calm));
        }

        [Test]
        public void VeryHighInflation_SlowsGrowth()
        {
            var calm = _resolver.Forecast(_state).AnnualGrowth;
            _state.Inflation = _config.HighInflation + 0.1f;

            Assert.That(_resolver.Forecast(_state).AnnualGrowth, Is.EqualTo(calm - 0.1f * _config.InflationGrowthDrag).Within(1e-5f));
        }

        [Test]
        public void GrowthBreakdown_WithInflation_SumsToForecast()
        {
            _state.Inflation = 0.3f;
            var sum = 0f;
            foreach (var factor in _resolver.GrowthBreakdown(_state))
                sum += factor.Value;

            Assert.That(sum, Is.EqualTo(_resolver.Forecast(_state).AnnualGrowth).Within(1e-6f));
        }

        [Test]
        public void Advance_RecordsHistory()
        {
            _resolver.Advance(_state);
            _resolver.Advance(_state);

            Assert.That(_state.History.Count, Is.EqualTo(2));
            Assert.That(_state.History[1].Month, Is.EqualTo(2));
            Assert.That(_state.History[1].Approval, Is.EqualTo(_state.Approval));
        }

        private void RememberTax(float rate, int months)
        {
            for (var month = 1; month <= months; month++)
                _state.History.Add(new MonthRecord { Month = month, TaxRate = rate });
        }

        private float TaxFactor() => _resolver.ApprovalBreakdown(_state).First(factor => factor.Kind == ApprovalFactorKind.Taxes).Value;
    }
}
