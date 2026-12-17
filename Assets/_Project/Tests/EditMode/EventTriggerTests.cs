using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using PresidentSimulator.Events;
using PresidentSimulator.Simulation;
using PresidentSimulator.Society;
using UnityEngine;

namespace PresidentSimulator.Tests
{
    public sealed class EventTriggerTests
    {
        private BalanceConfig _config;
        private EventDefinition _regular;
        private EventDefinition _other;
        private EventDefinition _strike;
        private EventDefinition _aftermath;
        private EventDefinition[] _deck;

        [SetUp]
        public void SetUp()
        {
            _config = ScriptableObject.CreateInstance<BalanceConfig>();
            _regular = TestEvents.Create("Regular").WithChoice("ok");
            _other = TestEvents.Create("Other").WithChoice("ok");
            _aftermath = TestEvents.Create("Aftermath", followUpOnly: true).WithChoice("accept", approval: -2f);
            _strike = TestEvents.Create("Strike", trigger: EventTrigger.GroupDiscontent, group: "Workers")
                .WithChoice("pay", group: "Workers", shift: 10f, inflation: 0.5f, unemployment: -1f)
                .WithChoice("ban", followUp: _aftermath, months: 3);
            _deck = new[] { _regular, _other, _strike, _aftermath };
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_config);
            foreach (var item in _deck)
                Object.DestroyImmediate(item);
        }

        [Test]
        public void TriggeredEvent_WithoutItsCause_NeverComes()
        {
            Assert.That(Picks(State(GroupMood.Neutral)), Has.None.EqualTo("Strike"));
        }

        [Test]
        public void TriggeredEvent_WithItsCause_ComesOften_ButNotAlways()
        {
            var picks = Picks(State(GroupMood.Discontent));

            Assert.That(picks.Count(id => id == "Strike"), Is.GreaterThan(picks.Count / 2));
            Assert.That(picks, Has.Some.Not.EqualTo("Strike"));
        }

        [Test]
        public void FollowUpEvent_IsNeverPickedAtRandom()
        {
            Assert.That(Picks(State(GroupMood.Discontent)), Has.None.EqualTo("Aftermath"));
        }

        [Test]
        public void TriggeredEvent_RestsAfterItHappened()
        {
            var state = State(GroupMood.Discontent);
            state.Month = 10;
            state.PendingEventId = "Strike";
            EventRules.Resolve(state, _strike, _strike.Choices[0], _config);
            SocietyRules.Find(state, "Workers").Mood = GroupMood.Discontent;

            for (var month = 11; month < 10 + _config.TriggeredEventCooldownMonths; month++)
            {
                state.Month = month;
                state.LastEventId = string.Empty;
                Assert.That(EventRules.Pick(state, _deck, _config).Id, Is.Not.EqualTo("Strike"), "month " + month);
            }
        }

        [Test]
        public void Choice_ShiftsGroupAndEconomy()
        {
            var state = State(GroupMood.Discontent);
            state.Inflation = 0.08f;
            state.Unemployment = 0.09f;
            SocietyRules.Find(state, "Workers").Offset = -12f;

            EventRules.Apply(state, _strike.Choices[0], _config);

            Assert.That(SocietyRules.Find(state, "Workers").Offset, Is.EqualTo(-2f));
            Assert.That(state.Inflation, Is.EqualTo(0.085f).Within(1e-6f));
            Assert.That(state.Unemployment, Is.EqualTo(0.08f).Within(1e-6f));
        }

        [Test]
        public void Choice_WithFollowUp_BringsItLater_EvenOffSchedule()
        {
            var state = State(GroupMood.Neutral);
            state.Month = 4;
            state.PendingEventId = "Strike";
            EventRules.Resolve(state, _strike, _strike.Choices[1], _config);

            state.Month = 6;
            Assert.That(EventRules.Due(state, _deck, _config).Id, Is.Not.EqualTo("Aftermath"));
            state.Month = 7;
            Assert.That(EventRules.IsEventMonth(state, _config), Is.False);
            Assert.That(EventRules.Due(state, _deck, _config).Id, Is.EqualTo("Aftermath"));
            Assert.That(state.Scheduled, Is.Empty);
        }

        [Test]
        public void FollowUp_LandingOnEventMonth_MovesToNextMonth_AndKeepsRegularEvent()
        {
            var state = State(GroupMood.Neutral);
            state.Month = 5;
            state.PendingEventId = "Strike";
            EventRules.Resolve(state, _strike, _strike.Choices[1], _config);

            Assert.That(state.Scheduled[0].Month, Is.EqualTo(9));
            state.Month = 8;
            Assert.That(EventRules.Due(state, _deck, _config).Id, Is.Not.EqualTo("Aftermath"));
            state.Month = 9;
            Assert.That(EventRules.Due(state, _deck, _config).Id, Is.EqualTo("Aftermath"));
        }

        [TestCase(4, 3, 7)]
        [TestCase(10, 4, 15)]
        [TestCase(10, 6, 17)]
        [TestCase(3, 3, 7)]
        public void FollowUpMonth_NeverFallsOnEventMonth(int month, int delay, int expected)
        {
            Assert.That(EventRules.FollowUpMonth(month, delay, _config), Is.EqualTo(expected));
        }

        [Test]
        public void NextEventMonth_CountsScheduledFollowUp()
        {
            var state = State(GroupMood.Neutral);
            state.Month = 4;
            state.Scheduled.Add(new ScheduledEvent { EventId = "Aftermath", Month = 5 });

            Assert.That(EventRules.NextEventMonth(state, _config), Is.EqualTo(5));
            Assert.That(EventRules.Upcoming(state, _deck, _config).Id, Is.EqualTo("Aftermath"));
        }

        [Test]
        public void TwoFollowUps_OnOneMonth_ComeOneAfterAnother()
        {
            var state = State(GroupMood.Neutral);
            state.Month = 7;
            state.Scheduled.Add(new ScheduledEvent { EventId = "Aftermath", Month = 7 });
            state.Scheduled.Add(new ScheduledEvent { EventId = "Regular", Month = 7 });

            Assert.That(EventRules.Due(state, _deck, _config), Is.Not.Null);
            Assert.That(state.Scheduled.Count, Is.EqualTo(1));
            Assert.That(EventRules.NextEventMonth(state, _config), Is.EqualTo(8));
            Assert.That(EventRules.Upcoming(state, _deck, _config).Id, Is.EqualTo(state.Scheduled[0].EventId));

            state.Month = 8;
            Assert.That(EventRules.Due(state, _deck, _config), Is.Not.Null);
            Assert.That(state.Scheduled, Is.Empty);
        }

        [Test]
        public void ForeseenEvent_StillComes_WhenItsCauseIsGone()
        {
            var state = State(GroupMood.Neutral);
            state.Month = 6;
            state.ForecastEventId = "Strike";
            state.ForecastEventMonth = 6;

            Assert.That(EventRules.Pick(state, _deck, _config).Id, Is.EqualTo("Strike"));
        }

        [Test]
        public void Triggers_ReadTheStateOfTheCountry()
        {
            var inflation = TestEvents.Create("Prices", trigger: EventTrigger.InflationAbove, threshold: 0.09f);
            var slump = TestEvents.Create("Collapse", trigger: EventTrigger.MarketSlump, threshold: 0.6f);
            var debt = TestEvents.Create("Creditors", trigger: EventTrigger.DebtAbove, threshold: 0.25f);
            var state = State(GroupMood.Neutral);

            Assert.That(EventRules.IsTriggerMet(state, inflation), Is.False);
            Assert.That(EventRules.IsTriggerMet(state, slump), Is.False);
            Assert.That(EventRules.IsTriggerMet(state, debt), Is.False);
            state.Inflation = 0.12f;
            state.MarketIndex = -0.8f;
            state.Treasury = -state.Gdp * 0.3d;

            Assert.That(EventRules.IsTriggerMet(state, inflation), Is.True);
            Assert.That(EventRules.IsTriggerMet(state, slump), Is.True);
            Assert.That(EventRules.IsTriggerMet(state, debt), Is.True);
            Object.DestroyImmediate(inflation);
            Object.DestroyImmediate(slump);
            Object.DestroyImmediate(debt);
        }

        private List<string> Picks(GameState state)
        {
            var picks = new List<string>();
            for (var seed = 1; seed <= 40; seed++)
            {
                state.Seed = seed;
                state.Month = 2 * seed;
                picks.Add(EventRules.Pick(state, _deck, _config).Id);
            }

            return picks;
        }

        private static GameState State(GroupMood workers)
        {
            var state = new GameState { Gdp = 200d, Treasury = 10d, Approval = 50f, Inflation = 0.045f, Unemployment = 0.06f };
            state.Groups.Add(new GroupState { GroupId = "Workers", Mood = workers });
            return state;
        }
    }
}
