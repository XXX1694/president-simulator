using System.Collections.Generic;
using NUnit.Framework;
using PresidentSimulator.Simulation;
using PresidentSimulator.Technology;
using UnityEditor;
using UnityEngine;

namespace PresidentSimulator.Tests
{
    public sealed class TechOutlookTests
    {
        private BalanceConfig _config;
        private TechDefinition _farm;
        private TechDefinition _factory;
        private TechDefinition _fort;
        private List<TechDefinition> _techs;
        private GameState _state;

        [SetUp]
        public void SetUp()
        {
            _config = ScriptableObject.CreateInstance<BalanceConfig>();
            _farm = Create("farm", 12f, null, TechBranch.Economy);
            _factory = Create("factory", 24f, _farm, TechBranch.Economy);
            _fort = Create("fort", 12f, null, TechBranch.Army);
            _techs = new List<TechDefinition> { _farm, _factory, _fort };
            _state = new GameState { CountryId = "KAZ", Gdp = 260d, Treasury = 30d, Policy = new Policy { TaxRate = 0.2f, SpendingRate = 0.2f } };
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_config);
            foreach (var tech in _techs)
                Object.DestroyImmediate(tech);
        }

        [TestCase(0f, 12f, 3f, 4)]
        [TestCase(1f, 12f, 3f, 4)]
        [TestCase(9f, 12f, 3f, 1)]
        [TestCase(11.9f, 12f, 3f, 1)]
        [TestCase(0f, 12f, 0.1f, 120)]
        [TestCase(12f, 12f, 3f, 0)]
        public void MonthsLeft_RoundsUpToWholeTurns(float points, float cost, float monthly, int expected)
        {
            Assert.That(TechOutlook.MonthsLeft(points, cost, monthly), Is.EqualTo(expected));
        }

        [Test]
        public void MonthsLeft_WithoutPoints_IsNoProgress()
        {
            Assert.That(TechOutlook.MonthsLeft(2f, 12f, 0f), Is.EqualTo(TechOutlook.NoProgress));
        }

        [Test]
        public void MonthsLeft_MatchesTheTurnsAdvanceNeeds()
        {
            TechRules.TrySelect(_state, _farm, _config);
            var predicted = TechOutlook.MonthsLeft(_state, _farm, _config, 0f);
            var turns = 0;
            while (TechRules.Advance(_state, _techs, _config) == null)
                turns++;

            Assert.That(predicted, Is.EqualTo(turns + 1));
        }

        [Test]
        public void MonthlyPoints_CountsBonusAndNeverGoesNegative()
        {
            var plain = TechRules.MonthlyPoints(_state.Policy, TechBranch.Army, _config);

            Assert.That(TechOutlook.MonthlyPoints(_state, TechBranch.Army, _config, 1.5f), Is.EqualTo(plain + 1.5f).Within(1e-5f));
            Assert.That(TechOutlook.MonthlyPoints(_state, TechBranch.Army, _config, -100f), Is.EqualTo(0f));
        }

        [Test]
        public void State_FollowsTheTechLifecycle()
        {
            Assert.That(TechOutlook.State(_state, _farm), Is.EqualTo(TechNodeState.Available));
            Assert.That(TechOutlook.State(_state, _factory), Is.EqualTo(TechNodeState.Locked));

            TechRules.TrySelect(_state, _farm, _config);
            Assert.That(TechOutlook.State(_state, _farm), Is.EqualTo(TechNodeState.Active));

            TechRules.TrySelect(_state, _fort, _config);
            Assert.That(TechOutlook.State(_state, _farm), Is.EqualTo(TechNodeState.Paused));

            _state.ResearchedTechIds.Add(_farm.Id);
            Assert.That(TechOutlook.State(_state, _farm), Is.EqualTo(TechNodeState.Researched));
            Assert.That(TechOutlook.State(_state, _factory), Is.EqualTo(TechNodeState.Available));
        }

        [Test]
        public void Fraction_IsPointsOverCost_AndFullWhenResearched()
        {
            _state.TechProgress.Add(new TechProgress { TechId = _factory.Id, Points = 6f });

            Assert.That(TechOutlook.Fraction(_state, _factory), Is.EqualTo(0.25f).Within(1e-5f));
            Assert.That(TechOutlook.Fraction(_state, _farm), Is.EqualTo(0f));

            _state.ResearchedTechIds.Add(_farm.Id);
            Assert.That(TechOutlook.Fraction(_state, _farm), Is.EqualTo(1f));
        }

        [Test]
        public void Progress_CountsResearchedInBranch()
        {
            _state.ResearchedTechIds.Add(_farm.Id);

            var economy = TechOutlook.Progress(_state, _techs, TechBranch.Economy);
            var army = TechOutlook.Progress(_state, _techs, TechBranch.Army);

            Assert.That(economy.Researched, Is.EqualTo(1));
            Assert.That(economy.Total, Is.EqualTo(2));
            Assert.That(economy.Fraction, Is.EqualTo(0.5f));
            Assert.That(army.Researched, Is.EqualTo(0));
            Assert.That(army.IsComplete, Is.False);
        }

        [Test]
        public void Focus_ShowsActiveTechWithMonthsLeft()
        {
            TechRules.TrySelect(_state, _farm, _config);

            var economy = TechOutlook.Focus(_state, _techs, TechBranch.Economy, _config, 0f);
            var army = TechOutlook.Focus(_state, _techs, TechBranch.Army, _config, 0f);

            Assert.That(economy.Kind, Is.EqualTo(BranchFocusKind.Active));
            Assert.That(economy.Tech, Is.SameAs(_farm));
            Assert.That(economy.MonthsLeft, Is.EqualTo(TechOutlook.MonthsLeft(_state, _farm, _config, 0f)));
            Assert.That(army.Kind, Is.EqualTo(BranchFocusKind.Idle));
            Assert.That(army.Tech, Is.Null);
            Assert.That(TechOutlook.HasActive(_state, _techs), Is.True);
        }

        [Test]
        public void Focus_KeepsSwitchedAwayTechAsPaused()
        {
            TechRules.TrySelect(_state, _farm, _config);
            TechRules.Advance(_state, _techs, _config);
            TechRules.TrySelect(_state, _fort, _config);

            var economy = TechOutlook.Focus(_state, _techs, TechBranch.Economy, _config, 0f);

            Assert.That(economy.Kind, Is.EqualTo(BranchFocusKind.Paused));
            Assert.That(economy.Tech, Is.SameAs(_farm));
            Assert.That(economy.Fraction, Is.GreaterThan(0f));
            Assert.That(economy.MonthsLeft, Is.EqualTo(TechOutlook.NoProgress));
        }

        [Test]
        public void Focus_CompleteBranch_IsFull()
        {
            _state.ResearchedTechIds.Add(_fort.Id);

            var army = TechOutlook.Focus(_state, _techs, TechBranch.Army, _config, 0f);

            Assert.That(army.Kind, Is.EqualTo(BranchFocusKind.Complete));
            Assert.That(army.Fraction, Is.EqualTo(1f));
            Assert.That(TechOutlook.HasActive(_state, _techs), Is.False);
        }

        private static TechDefinition Create(string id, float cost, TechDefinition prerequisite, TechBranch branch)
        {
            var tech = ScriptableObject.CreateInstance<TechDefinition>();
            var so = new SerializedObject(tech);
            so.FindProperty("_id").stringValue = id;
            so.FindProperty("_title").stringValue = id;
            so.FindProperty("_cost").floatValue = cost;
            so.FindProperty("_branch").enumValueIndex = (int)branch;
            so.FindProperty("_prerequisite").objectReferenceValue = prerequisite;
            so.ApplyModifiedPropertiesWithoutUndo();
            return tech;
        }
    }
}
