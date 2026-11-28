using NUnit.Framework;
using PresidentSimulator.Journal;
using PresidentSimulator.Military;
using PresidentSimulator.Simulation;
using UnityEngine;

namespace PresidentSimulator.Tests
{
    public sealed class ArmyRulesTests
    {
        private const double Gdp = 200d;

        private BalanceConfig _config;
        private ArmyRules _rules;
        private GameState _state;

        [SetUp]
        public void SetUp()
        {
            _config = ScriptableObject.CreateInstance<BalanceConfig>();
            _rules = new ArmyRules(_config);
            _state = new GameState { Gdp = Gdp, Treasury = 20d, Approval = 50f, Army = 40f };
        }

        [TearDown]
        public void TearDown() => Object.DestroyImmediate(_config);

        [Test]
        public void Drills_CostMoneyAndRaiseStrength()
        {
            Assert.That(_rules.TryOrder(_state, ArmyOrder.Drills), Is.True);

            Assert.That(_state.Army, Is.EqualTo(40f + _config.DrillsArmyGain));
            Assert.That(_state.Treasury, Is.EqualTo(20d - Gdp * _config.DrillsCostShare).Within(1e-6));
        }

        [Test]
        public void OnlyOneOrderPerMonth()
        {
            _rules.TryOrder(_state, ArmyOrder.Drills);

            Assert.That(_rules.CanOrder(_state, ArmyOrder.Drills), Is.False);
            Assert.That(_rules.CanOrder(_state, ArmyOrder.Rearm), Is.False);
            Assert.That(_rules.CanOrder(_state, ArmyOrder.Downsize), Is.False);

            _state.Month++;

            Assert.That(_rules.CanOrder(_state, ArmyOrder.Drills), Is.True);
        }

        [Test]
        public void Rearm_HasOwnCooldown()
        {
            Assert.That(_rules.TryOrder(_state, ArmyOrder.Rearm), Is.True);
            Assert.That(_state.Army, Is.EqualTo(40f + _config.RearmArmyGain));
            Assert.That(_state.Treasury, Is.EqualTo(20d - Gdp * _config.RearmCostShare).Within(1e-6));

            _state.Month += _config.RearmCooldownMonths - 1;

            Assert.That(_rules.CanOrder(_state, ArmyOrder.Rearm), Is.False);
            Assert.That(_rules.RearmMonthsLeft(_state), Is.EqualTo(1));
            Assert.That(_rules.CanOrder(_state, ArmyOrder.Drills), Is.True);

            _state.Month++;

            Assert.That(_rules.CanOrder(_state, ArmyOrder.Rearm), Is.True);
        }

        [Test]
        public void Downsize_ReturnsMoneyAndCostsApproval()
        {
            Assert.That(_rules.TryOrder(_state, ArmyOrder.Downsize), Is.True);

            Assert.That(_state.Army, Is.EqualTo(40f - _config.DownsizeArmyLoss));
            Assert.That(_state.Treasury, Is.EqualTo(20d + Gdp * _config.DownsizeRefundShare).Within(1e-6));
            Assert.That(_state.Approval, Is.EqualTo(50f - _config.DownsizeApprovalLoss));
        }

        [Test]
        public void Orders_AreRefusedWhenUnaffordable()
        {
            _state.Treasury = 0.1d;

            Assert.That(_rules.TryOrder(_state, ArmyOrder.Drills), Is.False);
            Assert.That(_rules.TryOrder(_state, ArmyOrder.Rearm), Is.False);
            Assert.That(_state.Army, Is.EqualTo(40f));
        }

        [Test]
        public void Strength_StaysWithinLimits()
        {
            _state.Army = 97f;
            _rules.TryOrder(_state, ArmyOrder.Rearm);
            Assert.That(_state.Army, Is.EqualTo(100f));

            _state.Month++;
            Assert.That(_rules.CanOrder(_state, ArmyOrder.Drills), Is.False);

            _state.Army = _config.DownsizeArmyLoss - 1f;
            Assert.That(_rules.CanOrder(_state, ArmyOrder.Downsize), Is.False);
        }

        [Test]
        public void Order_WritesJournal()
        {
            _rules.TryOrder(_state, ArmyOrder.Drills);

            Assert.That(_state.Journal.Count, Is.EqualTo(1));
            Assert.That(_state.Journal[0].Kind, Is.EqualTo(JournalKind.Army));
        }

        [Test]
        public void Strength_StillDriftsToTarget()
        {
            var resolver = new TurnResolver(_config);
            _state.Policy = new Policy { TaxRate = 0.2f, SpendingRate = 0.2f };
            _rules.TryOrder(_state, ArmyOrder.Rearm);
            var boosted = _state.Army;
            var target = resolver.Forecast(_state).ArmyTarget;

            resolver.Advance(_state);

            Assert.That(_state.Army, Is.EqualTo(boosted + (target - boosted) * _config.ArmyInertia).Within(1e-3f));
            Assert.That(resolver.NextArmy(_state), Is.EqualTo(_state.Army + (target - _state.Army) * _config.ArmyInertia).Within(1e-3f));
        }
    }
}
