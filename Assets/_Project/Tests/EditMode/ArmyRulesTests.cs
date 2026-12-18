using NUnit.Framework;
using PresidentSimulator.Diplomacy;
using PresidentSimulator.Journal;
using PresidentSimulator.Military;
using PresidentSimulator.Simulation;
using UnityEngine;

namespace PresidentSimulator.Tests
{
    public sealed class ArmyRulesTests
    {
        private const double Gdp = 200d;
        private const string Neighbor = "KGZ";
        private const string Ally = "UZB";

        private BalanceConfig _config;
        private ArmyRules _rules;
        private GameState _state;

        [SetUp]
        public void SetUp()
        {
            _config = ScriptableObject.CreateInstance<BalanceConfig>();
            _rules = new ArmyRules(_config);
            _state = new GameState { Gdp = Gdp, Treasury = 20d, Approval = 50f, Army = 40f, Readiness = 50f };
            _state.Relations.Add(new RelationState { CountryId = Neighbor, Value = 10 });
            _state.Relations.Add(new RelationState { CountryId = Ally, Value = 60, HasSecurity = true });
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
            Assert.That(_rules.CanOrder(_state, ArmyOrder.Drills), Is.True);

            _state.Readiness = 100f;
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

        [Test]
        public void Drills_RaiseReadiness()
        {
            _rules.TryOrder(_state, ArmyOrder.Drills);

            Assert.That(_state.Readiness, Is.EqualTo(50f + _config.DrillsReadinessGain));
        }

        [Test]
        public void Readiness_DriftsBackToBase()
        {
            _state.Readiness = 90f;

            _rules.Advance(_state);

            Assert.That(_state.Readiness, Is.EqualTo(90f + (_config.BaseReadiness - 90f) * _config.ReadinessInertia).Within(1e-4f));
        }

        [Test]
        public void Readiness_AtBase_LeavesCrisisStrengthEqualToArmy()
        {
            Assert.That(_rules.CrisisStrength(_state, Neighbor, 0f), Is.EqualTo(_state.Army));

            _state.Readiness = 100f;
            Assert.That(_rules.CrisisStrength(_state, Neighbor, 0f), Is.EqualTo(40f * (1f + _config.ReadinessSwing * 0.5f)).Within(1e-4f));

            _state.Readiness = 0f;
            Assert.That(_rules.CrisisStrength(_state, Neighbor, 0f), Is.EqualTo(40f * (1f - _config.ReadinessSwing * 0.5f)).Within(1e-4f));
        }

        [Test]
        public void Deployment_HelpsOnlyCrisesWithThatNeighbor()
        {
            Assert.That(_rules.TryDeploy(_state, Neighbor, "Кыргызстан"), Is.True);

            Assert.That(_state.Treasury, Is.EqualTo(20d - Gdp * _config.DeployCostShare).Within(1e-6));
            Assert.That(_rules.CrisisStrength(_state, Neighbor, 0f), Is.EqualTo(40f + _config.DeployCrisisBonus));
            Assert.That(_rules.CrisisStrength(_state, "TJK", 0f), Is.EqualTo(40f));
            Assert.That(_state.Journal[0].Kind, Is.EqualTo(JournalKind.Army));
        }

        [Test]
        public void Deployment_StrainsRelationsEveryMonth()
        {
            _rules.TryDeploy(_state, Neighbor, "Кыргызстан");

            _rules.Advance(_state);
            _rules.Advance(_state);

            Assert.That(DiplomacyRules.Find(_state, Neighbor).Value, Is.EqualTo(10 - 2 * _config.DeployRelationLoss));
        }

        [Test]
        public void Deployment_ChangesOncePerMonthAndNotTowardAllies()
        {
            Assert.That(_rules.CanDeploy(_state, Ally), Is.False);
            Assert.That(_rules.CanDeploy(_state, "XXX"), Is.False);
            Assert.That(_rules.TryDeploy(_state, Neighbor, "Кыргызстан"), Is.True);
            Assert.That(_rules.CanRecall(_state), Is.False);
            Assert.That(_rules.CanDeploy(_state, Neighbor), Is.False);

            _state.Month++;

            Assert.That(_rules.CanDeploy(_state, Neighbor), Is.False);
            Assert.That(_rules.TryRecall(_state), Is.True);
            Assert.That(_state.IsDeployed, Is.False);
            Assert.That(_rules.CanDeploy(_state, Neighbor), Is.False);
        }

        [Test]
        public void Deployment_DoesNotSpendTheMonthlyOrder()
        {
            _rules.TryDeploy(_state, Neighbor, "Кыргызстан");

            Assert.That(_rules.CanOrder(_state, ArmyOrder.Drills), Is.True);
        }

        [Test]
        public void Deployment_EndsWhenNeighborBecomesAlly()
        {
            _rules.TryDeploy(_state, Neighbor, "Кыргызстан");
            DiplomacyRules.Find(_state, Neighbor).HasSecurity = true;

            _rules.Advance(_state);

            Assert.That(_state.IsDeployed, Is.False);
            Assert.That(DiplomacyRules.Find(_state, Neighbor).Value, Is.EqualTo(10));
        }

        [Test]
        public void Deployment_AgainstHostileNeighbor_HalvesItsSecurityDemand()
        {
            DiplomacyRules.Find(_state, Neighbor).Value = -20;
            var before = IndicatorRules.SecureArmyLevel(_state, _config);

            _rules.TryDeploy(_state, Neighbor, "Кыргызстан");

            Assert.That(before, Is.EqualTo(_config.SecureArmyLevel + _config.HostileSecurityDemand));
            Assert.That(IndicatorRules.SecureArmyLevel(_state, _config), Is.EqualTo(before - _config.HostileSecurityDemand * _config.DeployedHostileDemandShare));
        }

        [Test]
        public void Parade_RaisesApprovalCostsReadinessAndWaitsAYear()
        {
            Assert.That(_rules.TryOrder(_state, ArmyOrder.Parade), Is.True);

            Assert.That(_state.Approval, Is.EqualTo(50f + _config.ParadeApprovalGain));
            Assert.That(_state.Readiness, Is.EqualTo(50f - _config.ParadeReadinessLoss));
            Assert.That(_state.Treasury, Is.EqualTo(20d - Gdp * _config.ParadeCostShare).Within(1e-6));

            _state.Month += _config.ParadeCooldownMonths - 1;
            Assert.That(_rules.CanOrder(_state, ArmyOrder.Parade), Is.False);
            Assert.That(_rules.ParadeMonthsLeft(_state), Is.EqualTo(1));

            _state.Month++;
            Assert.That(_rules.CanOrder(_state, ArmyOrder.Parade), Is.True);
        }

        [Test]
        public void Parade_NeedsAnArmyToShow()
        {
            _state.Army = _config.ParadeMinArmy - 1f;

            Assert.That(_rules.CanOrder(_state, ArmyOrder.Parade), Is.False);
        }

        [Test]
        public void TurnResolver_AdvancesReadiness()
        {
            var resolver = new TurnResolver(_config);
            _state.Policy = new Policy { TaxRate = 0.2f, SpendingRate = 0.2f };
            _state.Readiness = 80f;

            resolver.Advance(_state);

            Assert.That(_state.Readiness, Is.LessThan(80f));
        }
    }
}
