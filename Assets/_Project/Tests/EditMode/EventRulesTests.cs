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
        public void Pick_EmptyDeck_ReturnsNull()
        {
            Assert.That(EventRules.Pick(new GameState(), new EventDefinition[0]), Is.Null);
        }
    }
}
