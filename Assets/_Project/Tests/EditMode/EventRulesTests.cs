using NUnit.Framework;
using PresidentSimulator.Diplomacy;
using PresidentSimulator.Events;
using PresidentSimulator.Simulation;
using UnityEngine;

namespace PresidentSimulator.Tests
{
    public sealed class EventRulesTests
    {
        private BalanceConfig _config;

        [SetUp]
        public void SetUp() => _config = ScriptableObject.CreateInstance<BalanceConfig>();

        [TearDown]
        public void TearDown() => Object.DestroyImmediate(_config);

        [Test]
        public void IsEventMonth_OnlyOnInterval()
        {
            var state = new GameState { Month = _config.EventIntervalMonths };

            Assert.That(EventRules.IsEventMonth(state, _config), Is.True);

            state.Month++;

            Assert.That(EventRules.IsEventMonth(state, _config), Is.False);
        }

        [Test]
        public void EventForSomeCountries_SkipsOtherPlayers()
        {
            var definition = TestEvents.Create("Caspian");
            var so = new UnityEditor.SerializedObject(definition);
            var ids = so.FindProperty("_playerCountryIds");
            ids.arraySize = 1;
            ids.GetArrayElementAtIndex(0).stringValue = "AZE";
            so.ApplyModifiedPropertiesWithoutUndo();

            Assert.That(EventRules.IsEligible(new GameState { CountryId = "AZE" }, definition), Is.True);
            Assert.That(EventRules.IsEligible(new GameState { CountryId = "ARM" }, definition), Is.False);
            var open = TestEvents.Create("Any");
            Assert.That(EventRules.IsEligible(new GameState { CountryId = "ARM" }, open), Is.True);
            Object.DestroyImmediate(definition);
            Object.DestroyImmediate(open);
        }

        [Test]
        public void IsEventMonth_AtStart_IsFalse()
        {
            Assert.That(EventRules.IsEventMonth(new GameState { Month = 0 }, _config), Is.False);
        }

        [Test]
        public void Apply_ChangesStatsRelationAndClearsPending()
        {
            var state = new GameState { Gdp = 200d, Treasury = 10d, Approval = 98f, Army = 40f, PendingEventId = "x" };
            state.Relations.Add(new RelationState { CountryId = "CHN", Value = 10 });
            var choice = new EventChoice("a", -3d, 5f, 2f, 1f, "CHN", -4);

            EventRules.Apply(state, choice, _config);

            Assert.That(state.Treasury, Is.EqualTo(10d - 3d * 200d / _config.ReferenceGdpBillions).Within(1e-6));
            Assert.That(state.Approval, Is.EqualTo(100f));
            Assert.That(state.Army, Is.EqualTo(42f));
            Assert.That(state.Gdp, Is.EqualTo(202d).Within(1e-6));
            Assert.That(DiplomacyRules.Find(state, "CHN").Value, Is.EqualTo(6));
            Assert.That(state.PendingEventId, Is.Empty);
            Assert.That(state.LastEventId, Is.EqualTo("x"));
        }

        [Test]
        public void ArmyCheck_StrongArmy_GetsSuccessEffect()
        {
            var choice = new EventChoice("force", 0d, 5f, 0f, 0f, string.Empty, 0, 50f, -7f, -4f);
            var strong = new GameState { Gdp = 260d, Approval = 50f, Army = 55f };
            var weak = new GameState { Gdp = 260d, Approval = 50f, Army = 40f };

            EventRules.Apply(strong, choice, _config);
            EventRules.Apply(weak, choice, _config);

            Assert.That(strong.Approval, Is.EqualTo(55f));
            Assert.That(weak.Approval, Is.EqualTo(43f));
            Assert.That(weak.Army, Is.EqualTo(36f));
        }

        [Test]
        public void Pick_EmptyDeck_ReturnsNull()
        {
            Assert.That(EventRules.Pick(new GameState(), new EventDefinition[0], _config), Is.Null);
        }
    }
}
