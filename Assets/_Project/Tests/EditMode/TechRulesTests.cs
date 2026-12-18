using NUnit.Framework;
using PresidentSimulator.Simulation;
using PresidentSimulator.Technology;
using UnityEditor;
using UnityEngine;

namespace PresidentSimulator.Tests
{
    public sealed class TechRulesTests
    {
        private BalanceConfig _config;
        private TechDefinition _first;
        private TechDefinition _second;
        private GameState _state;

        [SetUp]
        public void SetUp()
        {
            _config = ScriptableObject.CreateInstance<BalanceConfig>();
            _first = Create("first", 4f, null, 0.01f, 5f);
            _second = Create("second", 4f, _first, 0f, 0f);
            _state = new GameState { CountryId = "KAZ", Gdp = 260d, Treasury = 30d, Approval = 50f, Army = 40f, Policy = new Policy { TaxRate = 0.2f, SpendingRate = 0.2f } };
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_config);
            Object.DestroyImmediate(_first);
            Object.DestroyImmediate(_second);
        }

        [Test]
        public void TrySelect_LockedTech_IsRefused()
        {
            Assert.That(TechRules.TrySelect(_state, _second, _config), Is.False);
            Assert.That(TechRules.TrySelect(_state, _first, _config), Is.True);
        }

        [Test]
        public void TrySelect_ChargesTheTreasuryOnce()
        {
            var state = new GameState { Gdp = 200d, Treasury = 5d };
            var cost = TechRules.Cost(state, _first, _config);

            Assert.That(cost, Is.EqualTo(200d * _config.ResearchCostPerPoint * _first.Cost).Within(1e-9));
            Assert.That(TechRules.TrySelect(state, _first, _config), Is.True);
            Assert.That(state.Treasury, Is.EqualTo(5d - cost).Within(1e-9));
            Assert.That(TechRules.Cost(state, _first, _config), Is.EqualTo(0d));
        }

        [Test]
        public void PaidTech_CanBeResumed_WhenTreasuryIsNegative()
        {
            var state = new GameState { Gdp = 200d, Treasury = 5d };
            TechRules.TrySelect(state, _first, _config);
            state.ActiveTechId = string.Empty;
            state.Treasury = -10d;

            Assert.That(TechRules.CanSelect(state, _first, _config), Is.True);
            Assert.That(TechRules.TrySelect(state, _first, _config), Is.True);
            Assert.That(state.Treasury, Is.EqualTo(-10d));
        }

        [Test]
        public void TrySelect_WithoutMoney_IsRefused()
        {
            var state = new GameState { Gdp = 200d, Treasury = 0d };

            Assert.That(TechRules.CanSelect(state, _first, _config), Is.False);
            Assert.That(TechRules.TrySelect(state, _first, _config), Is.False);
            Assert.That(state.TechProgress, Is.Empty);
        }

        [Test]
        public void Advance_AccumulatesAndCompletes()
        {
            TechRules.TrySelect(_state, _first, _config);
            var perMonth = TechRules.MonthlyPoints(_state.Policy, TechBranch.Economy, _config);
            var months = Mathf.CeilToInt(_first.Cost / perMonth);

            TechDefinition completed = null;
            for (var i = 0; i < months; i++)
                completed = TechRules.Advance(_state, new[] { _first, _second }, _config);

            Assert.That(completed, Is.SameAs(_first));
            Assert.That(TechRules.IsResearched(_state, _first), Is.True);
            Assert.That(_state.ActiveTechId, Is.Empty);
            Assert.That(TechRules.IsAvailable(_state, _second), Is.True);
        }

        [Test]
        public void Advance_WithoutActiveTech_DoesNothing()
        {
            Assert.That(TechRules.Advance(_state, new[] { _first }, _config), Is.Null);
            Assert.That(_state.TechProgress, Is.Empty);
        }

        [Test]
        public void MonthlyPoints_GrowWithSectorSpending()
        {
            var low = new Policy { SpendingRate = 0.2f, EconomyWeight = 0f, SocialWeight = 1f, DefenseWeight = 1f };
            var high = new Policy { SpendingRate = 0.2f, EconomyWeight = 1f, SocialWeight = 0f, DefenseWeight = 0f };

            Assert.That(TechRules.MonthlyPoints(high, TechBranch.Economy, _config), Is.GreaterThan(TechRules.MonthlyPoints(low, TechBranch.Economy, _config)));
        }

        [Test]
        public void MonthlyPoints_SocietyGrowsWithSocialSpending()
        {
            var social = new Policy { SpendingRate = 0.2f, EconomyWeight = 0f, SocialWeight = 1f, DefenseWeight = 0f };
            var defense = new Policy { SpendingRate = 0.2f, EconomyWeight = 0f, SocialWeight = 0f, DefenseWeight = 1f };

            Assert.That(TechRules.MonthlyPoints(social, TechBranch.Society, _config), Is.GreaterThan(TechRules.MonthlyPoints(defense, TechBranch.Society, _config)));
            Assert.That(TechRules.MonthlyPoints(defense, TechBranch.Army, _config), Is.GreaterThan(TechRules.MonthlyPoints(social, TechBranch.Army, _config)));
        }

        [Test]
        public void ResearchedTech_ChangesForecast()
        {
            var techs = new[] { _first, _second };
            var resolver = new TurnResolver(_config, techs);
            var before = resolver.Forecast(_state);

            _state.ResearchedTechIds.Add(_first.Id);
            var after = resolver.Forecast(_state);

            Assert.That(after.AnnualGrowth, Is.EqualTo(before.AnnualGrowth + 0.01f).Within(1e-6f));
            Assert.That(after.ArmyTarget, Is.EqualTo(before.ArmyTarget + 5f).Within(1e-4f));
        }

        private static TechDefinition Create(string id, float cost, TechDefinition prerequisite, float growth, float army)
        {
            var tech = ScriptableObject.CreateInstance<TechDefinition>();
            var so = new SerializedObject(tech);
            so.FindProperty("_id").stringValue = id;
            so.FindProperty("_title").stringValue = id;
            so.FindProperty("_cost").floatValue = cost;
            so.FindProperty("_prerequisite").objectReferenceValue = prerequisite;
            so.FindProperty("_growthBonus").floatValue = growth;
            so.FindProperty("_armyBonus").floatValue = army;
            so.ApplyModifiedPropertiesWithoutUndo();
            return tech;
        }
    }
}
