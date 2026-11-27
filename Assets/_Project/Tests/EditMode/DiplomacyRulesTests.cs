using NUnit.Framework;
using PresidentSimulator.Diplomacy;
using PresidentSimulator.Simulation;
using UnityEngine;

namespace PresidentSimulator.Tests
{
    public sealed class DiplomacyRulesTests
    {
        private BalanceConfig _config;
        private DiplomacyRules _rules;
        private GameState _state;
        private RelationState _relation;

        [SetUp]
        public void SetUp()
        {
            _config = ScriptableObject.CreateInstance<BalanceConfig>();
            _rules = new DiplomacyRules(_config);
            _relation = new RelationState { CountryId = "RUS", Value = 20 };
            _state = new GameState { CountryId = "KAZ", Gdp = 260d, Treasury = 30d, Approval = 50f, Policy = new Policy { TaxRate = 0.2f, SpendingRate = 0.2f } };
            _state.Relations.Add(_relation);
        }

        [TearDown]
        public void TearDown() => Object.DestroyImmediate(_config);

        [Test]
        public void Aid_CostsTreasuryAndImprovesRelation()
        {
            Assert.That(_rules.TryDo(_state, _relation, DiplomaticAction.Aid), Is.True);

            Assert.That(_state.Treasury, Is.EqualTo(30d - 260d * _config.AidCostShare).Within(1e-6));
            Assert.That(_relation.Value, Is.EqualTo(20 + _config.AidRelationGain));
        }

        [Test]
        public void SecondActionInSameMonth_IsRefused()
        {
            _rules.TryDo(_state, _relation, DiplomaticAction.Aid);

            Assert.That(_rules.TryDo(_state, _relation, DiplomaticAction.Aid), Is.False);
        }

        [Test]
        public void Trade_NeedsEnoughRelation()
        {
            Assert.That(_rules.CanDo(_state, _relation, DiplomaticAction.Trade), Is.False);

            _relation.Value = _config.TradeRelationRequired;

            Assert.That(_rules.TryDo(_state, _relation, DiplomaticAction.Trade), Is.True);
            Assert.That(_relation.HasTrade, Is.True);
        }

        [Test]
        public void Aid_WithEmptyTreasury_IsRefused()
        {
            _state.Treasury = 0d;

            Assert.That(_rules.CanDo(_state, _relation, DiplomaticAction.Aid), Is.False);
        }

        [Test]
        public void Pressure_BelowZero_BreaksTreaties()
        {
            _relation.Value = 5;
            _relation.HasTrade = true;

            _rules.TryDo(_state, _relation, DiplomaticAction.Pressure);

            Assert.That(_relation.Value, Is.LessThan(0));
            Assert.That(_relation.HasTrade, Is.False);
            Assert.That(_state.Approval, Is.EqualTo(50f + _config.PressureApprovalGain));
        }

        [Test]
        public void ProudLeader_ReactsHarderToPressureAndLessToAid()
        {
            var proud = new LeaderTemperament(0.6f, 2f, 5, -10);
            var other = new RelationState { CountryId = "CHN", Value = 20 };
            _state.Relations.Add(other);

            _rules.TryDo(_state, _relation, DiplomaticAction.Aid, proud);
            _rules.TryDo(_state, other, DiplomaticAction.Aid, LeaderTemperament.Neutral);

            Assert.That(_relation.Value, Is.LessThan(other.Value));
            Assert.That(_rules.PressureLoss(proud), Is.EqualTo(_config.PressureRelationLoss * 2));
        }

        [Test]
        public void Temperament_ShiftsTreatyRequirement()
        {
            var pragmatic = new LeaderTemperament(1f, 1f, -10, 10);
            _relation.Value = _config.TradeRelationRequired - 10;

            Assert.That(_rules.CanDo(_state, _relation, DiplomaticAction.Trade), Is.False);
            Assert.That(_rules.CanDo(_state, _relation, DiplomaticAction.Trade, pragmatic), Is.True);
        }

        [Test]
        public void TradeTreaty_RaisesGrowthForecast()
        {
            var resolver = new TurnResolver(_config);
            var before = resolver.Forecast(_state).AnnualGrowth;

            _relation.HasTrade = true;

            Assert.That(resolver.Forecast(_state).AnnualGrowth, Is.EqualTo(before + _config.TradeGrowthBonus).Within(1e-6f));
        }

        [Test]
        public void SecurityPact_RaisesArmyForecast()
        {
            var resolver = new TurnResolver(_config);
            var before = resolver.Forecast(_state).ArmyTarget;

            _relation.HasSecurity = true;

            Assert.That(resolver.Forecast(_state).ArmyTarget, Is.EqualTo(before + _config.SecurityArmyBonus).Within(1e-4f));
        }
    }
}
