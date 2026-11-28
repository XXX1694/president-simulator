using NUnit.Framework;
using PresidentSimulator.Journal;
using PresidentSimulator.Laws;
using PresidentSimulator.Simulation;
using PresidentSimulator.Technology;
using UnityEngine;

namespace PresidentSimulator.Tests
{
    public sealed class LawRulesTests
    {
        private const double Gdp = 200d;

        private BalanceConfig _config;
        private LawDefinition _paid;
        private LawDefinition _unpopular;
        private GameState _state;

        [SetUp]
        public void SetUp()
        {
            _config = ScriptableObject.CreateInstance<BalanceConfig>();
            _paid = TestLaws.Create("paid", costShare: 0.01f, growth: 0.006f, budget: -0.005f);
            _unpopular = TestLaws.Create("unpopular", approvalCost: 6f, approval: -2f, army: 10f, research: 1.5f, budget: 0.008f);
            _state = new GameState { Gdp = Gdp, Treasury = 20d, Approval = 50f, Army = 40f, Policy = new Policy { TaxRate = 0.2f, SpendingRate = 0.2f } };
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_config);
            Object.DestroyImmediate(_paid);
            Object.DestroyImmediate(_unpopular);
        }

        [Test]
        public void TryEnact_ChargesMoneyAndApproval()
        {
            Assert.That(LawRules.TryEnact(_state, _paid, _config), Is.True);
            Assert.That(_state.Treasury, Is.EqualTo(20d - Gdp * 0.01f).Within(1e-6));

            _state.Month += _config.LawIntervalMonths;

            Assert.That(LawRules.TryEnact(_state, _unpopular, _config), Is.True);
            Assert.That(_state.Approval, Is.EqualTo(44f));
            Assert.That(_state.EnactedLawIds, Is.EquivalentTo(new[] { "paid", "unpopular" }));
        }

        [Test]
        public void TryEnact_Twice_IsRefused()
        {
            LawRules.TryEnact(_state, _paid, _config);
            _state.Month += _config.LawIntervalMonths;

            Assert.That(LawRules.TryEnact(_state, _paid, _config), Is.False);
            Assert.That(_state.EnactedLawIds.Count, Is.EqualTo(1));
        }

        [Test]
        public void TryEnact_RespectsInterval()
        {
            LawRules.TryEnact(_state, _paid, _config);
            _state.Month += _config.LawIntervalMonths - 1;

            Assert.That(LawRules.CanEnact(_state, _unpopular, _config), Is.False);
            Assert.That(LawRules.MonthsUntilNext(_state, _config), Is.EqualTo(1));

            _state.Month++;

            Assert.That(LawRules.CanEnact(_state, _unpopular, _config), Is.True);
            Assert.That(LawRules.MonthsUntilNext(_state, _config), Is.EqualTo(0));
        }

        [Test]
        public void TryEnact_Unaffordable_IsRefused()
        {
            _state.Treasury = 1d;
            Assert.That(LawRules.TryEnact(_state, _paid, _config), Is.False);

            _state.Approval = _config.OustedApproval + 5f;
            Assert.That(LawRules.TryEnact(_state, _unpopular, _config), Is.False);
            Assert.That(_state.EnactedLawIds, Is.Empty);
        }

        [Test]
        public void TryEnact_WritesJournal()
        {
            LawRules.TryEnact(_state, _paid, _config);

            Assert.That(_state.Journal.Count, Is.EqualTo(1));
            Assert.That(_state.Journal[0].Kind, Is.EqualTo(JournalKind.Law));
        }

        [Test]
        public void Effects_SumEnactedLawsOnly()
        {
            var laws = new[] { _paid, _unpopular };
            Assert.That(LawRules.Effects(_state, laws).Growth, Is.EqualTo(0f));

            _state.EnactedLawIds.Add("paid");
            _state.EnactedLawIds.Add("unpopular");
            var effects = LawRules.Effects(_state, laws);

            Assert.That(effects.Growth, Is.EqualTo(0.006f));
            Assert.That(effects.Approval, Is.EqualTo(-2f));
            Assert.That(effects.Army, Is.EqualTo(10f));
            Assert.That(effects.Research, Is.EqualTo(1.5f));
            Assert.That(effects.Budget, Is.EqualTo(0.003f).Within(1e-6f));
        }

        [Test]
        public void Resolver_AppliesLastingEffects()
        {
            var laws = new[] { _paid, _unpopular };
            var resolver = new TurnResolver(_config, null, null, laws);
            var before = resolver.Forecast(_state);
            _state.EnactedLawIds.Add("paid");
            _state.EnactedLawIds.Add("unpopular");
            var after = resolver.Forecast(_state);

            var growth = 0.006f - 0.003f * _config.SurplusDrag;
            Assert.That(after.AnnualGrowth - before.AnnualGrowth, Is.EqualTo(growth).Within(1e-6f));
            Assert.That(after.ArmyTarget - before.ArmyTarget, Is.EqualTo(10f).Within(1e-4f));
            Assert.That(after.MonthlyBalance - before.MonthlyBalance, Is.EqualTo(0.003d * Gdp / 12d).Within(1e-6));
            Assert.That(after.ApprovalTarget - before.ApprovalTarget, Is.EqualTo(-2f + growth * 100f * _config.GrowthApprovalPerPoint).Within(1e-3f));
        }

        [Test]
        public void Resolver_ShowsLawsAsOwnApprovalFactor()
        {
            var resolver = new TurnResolver(_config, null, null, new[] { _unpopular });
            _state.EnactedLawIds.Add("unpopular");

            var factor = resolver.ApprovalBreakdown(_state).Find(item => item.Kind == ApprovalFactorKind.Laws);

            Assert.That(factor.Value, Is.EqualTo(-2f));
        }

        [Test]
        public void Resolver_AddsResearchPoints()
        {
            var tech = ScriptableObject.CreateInstance<TechDefinition>();
            var so = new UnityEditor.SerializedObject(tech);
            so.FindProperty("_id").stringValue = "tech";
            so.FindProperty("_cost").floatValue = 1000f;
            so.ApplyModifiedPropertiesWithoutUndo();
            var techs = new[] { tech };
            var plain = NewResearchState();
            var boosted = NewResearchState();
            boosted.EnactedLawIds.Add("unpopular");

            new TurnResolver(_config, techs).Advance(plain);
            new TurnResolver(_config, techs, null, new[] { _unpopular }).Advance(boosted);

            Assert.That(TechRules.Points(boosted, tech) - TechRules.Points(plain, tech), Is.EqualTo(1.5f).Within(1e-4f));
            Object.DestroyImmediate(tech);
        }

        private static GameState NewResearchState()
        {
            return new GameState { Gdp = Gdp, Treasury = 20d, Approval = 50f, Army = 40f, ActiveTechId = "tech", Policy = new Policy { TaxRate = 0.2f, SpendingRate = 0.2f } };
        }
    }
}
