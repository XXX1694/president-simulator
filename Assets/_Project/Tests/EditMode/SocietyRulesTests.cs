using System.Linq;
using NUnit.Framework;
using PresidentSimulator.Alerts;
using PresidentSimulator.Journal;
using PresidentSimulator.Simulation;
using PresidentSimulator.Society;
using UnityEngine;

namespace PresidentSimulator.Tests
{
    public sealed class SocietyRulesTests
    {
        private const string Support = "_support";
        private const string Discontent = "_discontent";

        private BalanceConfig _config;
        private SocialGroupDefinition _business;
        private SocialGroupDefinition _pensioners;
        private SocialGroupDefinition _security;
        private SocialGroupDefinition[] _groups;
        private TurnResolver _resolver;
        private GameState _state;

        [SetUp]
        public void SetUp()
        {
            _config = ScriptableObject.CreateInstance<BalanceConfig>();
            _business = TestGroups.Create("Business", 0.3f, social: -0.3f, taxes: -1.8f, growth: 2f).WithInfluence(Support, growth: 0.004f).WithInfluence(Discontent, growth: -0.008f);
            _pensioners = TestGroups.Create("Pensioners", 0.4f, social: 2f, inflation: -2f).WithInfluence(Support, approval: 1f).WithInfluence(Discontent, approval: -2f);
            _security = TestGroups.Create("Security", 0.3f, defense: 2.5f).WithInfluence(Support, army: 5f).WithInfluence(Discontent, army: -8f, research: -0.5f);
            _groups = new[] { _business, _pensioners, _security };
            _resolver = new TurnResolver(_config, null, null, null, _groups);
            _state = CreateState();
            SocietyRules.EnsureGroups(_state, _groups);
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_config);
            foreach (var group in _groups)
                Object.DestroyImmediate(group);
        }

        [Test]
        public void EnsureGroups_AddsEachGroupOnce()
        {
            SocietyRules.EnsureGroups(_state, _groups);

            Assert.That(_state.Groups.Select(item => item.GroupId), Is.EquivalentTo(new[] { "Business", "Pensioners", "Security" }));
        }

        [Test]
        public void EnsureGroups_RepairsMissingList()
        {
            _state.Groups = null;

            SocietyRules.EnsureGroups(_state, _groups);

            Assert.That(_state.Groups.Count, Is.EqualTo(3));
        }

        [Test]
        public void Advance_AnyPolicy_KeepsWeightedOffsetAtZero()
        {
            _state.Policy.TaxRate = 0.32f;
            _state.Policy.SpendingRate = 0.28f;
            _state.Policy.DefenseWeight = 0.2f;
            _state.Inflation = 0.09f;

            for (var i = 0; i < 6; i++)
                SocietyRules.Advance(_state, _groups, _config, 0.05f);

            var mean = _groups.Sum(group => group.Share * SocietyRules.Find(_state, group.Id).Offset);
            Assert.That(mean, Is.EqualTo(0f).Within(1e-3f));
            Assert.That(_groups.Any(group => Mathf.Abs(SocietyRules.Find(_state, group.Id).Offset) > 1f), Is.True);
        }

        [Test]
        public void Advance_LowTaxes_BusinessLeadsPensioners()
        {
            _state.Policy.TaxRate = 0.1f;

            for (var i = 0; i < 12; i++)
                SocietyRules.Advance(_state, _groups, _config, _config.TrendGrowth);

            Assert.That(SocietyRules.Approval(_state, _business), Is.GreaterThan(SocietyRules.Approval(_state, _pensioners)));
        }

        [Test]
        public void Advance_NoDefense_SecurityFallsBehind()
        {
            _state.Policy.DefenseWeight = 0f;

            for (var i = 0; i < 12; i++)
                SocietyRules.Advance(_state, _groups, _config, _config.TrendGrowth);

            Assert.That(SocietyRules.Approval(_state, _security), Is.LessThan(_state.Approval));
        }

        [Test]
        public void TargetOffset_IsLimited()
        {
            var levers = new SocietyLevers(0f, 0f, 100f, 0f, 0f, 0f, 0f);

            Assert.That(SocietyRules.TargetOffset(_security, _groups, levers, _config), Is.EqualTo(_config.MaxGroupOffset).Within(1e-3f));
        }

        [Test]
        public void TargetOffsets_AtTheLimit_StillSumToZero()
        {
            var levers = new SocietyLevers(30f, -10f, 100f, 0f, 5f, 12f, 0f);

            var sum = _groups.Sum(group => group.Share * SocietyRules.TargetOffset(group, _groups, levers, _config));
            var widest = _groups.Max(group => Mathf.Abs(SocietyRules.TargetOffset(group, _groups, levers, _config)));

            Assert.That(sum, Is.EqualTo(0f).Within(1e-3f));
            Assert.That(widest, Is.EqualTo(_config.MaxGroupOffset).Within(1e-3f));
        }

        [Test]
        public void IndifferentGroup_AheadOfOthers_IsNotSupport()
        {
            _state.Inflation = 0.25f;

            for (var i = 0; i < 12; i++)
                SocietyRules.Advance(_state, _groups, _config, _config.TrendGrowth);

            Assert.That(SocietyRules.Find(_state, "Security").Offset, Is.GreaterThan(_config.GroupMoodMargin));
            Assert.That(SocietyRules.Mood(_state, _security, _config), Is.EqualTo(GroupMood.Neutral));
            Assert.That(SocietyRules.Mood(_state, _pensioners, _config), Is.EqualTo(GroupMood.Discontent));
        }

        [Test]
        public void PastFavour_DoesNotKeepIndifferentGroupInSupport()
        {
            _state.Policy.EconomyWeight = 0.7f;
            _state.Policy.SocialWeight = 0.7f;
            for (var i = 0; i < 6; i++)
                SocietyRules.Advance(_state, _groups, _config, _config.TrendGrowth);
            Assert.That(SocietyRules.Find(_state, "Security").Lean, Is.GreaterThan(_config.GroupStakeMargin));

            _state.Policy.EconomyWeight = 1f;
            _state.Policy.SocialWeight = 1f;
            _state.Inflation = 0.25f;
            for (var i = 0; i < 12; i++)
                SocietyRules.Advance(_state, _groups, _config, _config.TrendGrowth);

            Assert.That(SocietyRules.Find(_state, "Security").Offset, Is.GreaterThan(_config.GroupMoodMargin));
            Assert.That(SocietyRules.Mood(_state, _security, _config), Is.EqualTo(GroupMood.Neutral));
        }

        [Test]
        public void GroupBehindOthers_ButNotHurt_IsNotDiscontent()
        {
            var entry = SocietyRules.Find(_state, "Business");
            entry.Offset = -_config.MaxGroupOffset;
            entry.Lean = 1f;

            Assert.That(SocietyRules.Mood(_state, _business, _config), Is.EqualTo(GroupMood.Neutral));
        }

        [Test]
        public void NeutralGroups_DoNotChangeTheCountry()
        {
            var plain = CreateState();
            var without = new TurnResolver(_config);

            for (var i = 0; i < 12; i++)
            {
                without.Advance(plain);
                _resolver.Advance(_state);
            }

            Assert.That(_groups.All(group => SocietyRules.Mood(_state, group, _config) == GroupMood.Neutral), Is.True);
            Assert.That(_state.Approval, Is.EqualTo(plain.Approval).Within(1e-3f));
            Assert.That(_state.Gdp, Is.EqualTo(plain.Gdp).Within(1e-6));
        }

        [Test]
        public void DiscontentGroup_AppliesItsPenalty()
        {
            var calm = _resolver.Forecast(_state).AnnualGrowth;
            Shift("Business", -_config.GroupMoodMargin - 1f);

            Assert.That(SocietyRules.Mood(_state, _business, _config), Is.EqualTo(GroupMood.Discontent));
            Assert.That(_resolver.Forecast(_state).AnnualGrowth, Is.EqualTo(calm - 0.008f).Within(1e-6f));
        }

        [Test]
        public void SupportingGroup_AppliesItsBonus()
        {
            var calm = _resolver.Forecast(_state).ArmyTarget;
            Shift("Security", _config.GroupMoodMargin + 1f);

            Assert.That(SocietyRules.Mood(_state, _security, _config), Is.EqualTo(GroupMood.Support));
            Assert.That(_resolver.Forecast(_state).ArmyTarget, Is.EqualTo(calm + 5f).Within(1e-4f));
        }

        [Test]
        public void DiscontentGroup_ReducesResearch()
        {
            Shift("Security", -_config.MaxGroupOffset);

            Assert.That(_resolver.ResearchBonus(_state), Is.EqualTo(-0.5f).Within(1e-6f));
        }

        [Test]
        public void GroupsMissingFromState_HaveNoEffect()
        {
            _state.Groups.Clear();
            _state.Approval = 10f;

            Assert.That(SocietyRules.Effects(_state, _groups, _config).Growth, Is.EqualTo(0f));
        }

        [Test]
        public void Advance_MoodChange_IsWrittenToJournalOnce()
        {
            SocietyRules.Find(_state, "Pensioners").Offset = -_config.MaxGroupOffset;
            _state.Policy.SocialWeight = 0f;

            _resolver.Advance(_state);
            var afterFirst = _state.Journal.Count(entry => entry.Kind == JournalKind.Society);
            _resolver.Advance(_state);

            Assert.That(afterFirst, Is.EqualTo(1));
            Assert.That(_state.Journal.Count(entry => entry.Kind == JournalKind.Society), Is.EqualTo(1));
            Assert.That(_state.Journal.First(entry => entry.Kind == JournalKind.Society).Text, Is.EqualTo("Pensioners: недовольство"));
        }

        [Test]
        public void Alerts_ListDiscontentGroup()
        {
            Shift("Business", -_config.MaxGroupOffset);

            var alerts = AlertRules.Evaluate(_state, _config, null, null, id => id, _groups);

            Assert.That(alerts.Any(alert => alert.Severity == AlertSeverity.Warning && alert.Text == "Business: недовольство"), Is.True);
        }

        [Test]
        public void Alerts_ListHighInflationAndUnemployment()
        {
            _state.Inflation = _config.ToleratedInflation + 0.021f;
            _state.Unemployment = _config.ToleratedUnemployment + 0.02f;

            var alerts = AlertRules.Evaluate(_state, _config, null, null, id => id, _groups);

            Assert.That(alerts.Any(alert => alert.Text == "Инфляция 8,1%"), Is.True);
            Assert.That(alerts.Any(alert => alert.Text == "Безработица 9,5%"), Is.True);
        }

        private void Shift(string groupId, float offset)
        {
            var entry = SocietyRules.Find(_state, groupId);
            entry.Offset = offset;
            entry.Lean = offset;
        }

        private GameState CreateState()
        {
            return new GameState
            {
                Seed = 11,
                Gdp = 260d,
                Treasury = 30d,
                Approval = 50f,
                Army = 40f,
                Inflation = _config.BaseInflation,
                Unemployment = _config.NaturalUnemployment,
                Policy = new Policy { TaxRate = _config.DefaultTaxRate, SpendingRate = _config.DefaultSpendingRate }
            };
        }
    }
}
