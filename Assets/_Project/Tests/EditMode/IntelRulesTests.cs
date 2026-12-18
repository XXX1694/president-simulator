using System.Collections.Generic;
using NUnit.Framework;
using PresidentSimulator.Diplomacy;
using PresidentSimulator.Events;
using PresidentSimulator.Intelligence;
using PresidentSimulator.Journal;
using PresidentSimulator.Simulation;
using UnityEngine;

namespace PresidentSimulator.Tests
{
    public sealed class IntelRulesTests
    {
        private const double Gdp = 200d;
        private const int Seeds = 400;

        private BalanceConfig _config;
        private IntelRules _rules;
        private List<EventDefinition> _deck;

        [SetUp]
        public void SetUp()
        {
            _config = ScriptableObject.CreateInstance<BalanceConfig>();
            _rules = new IntelRules(_config);
            _deck = new List<EventDefinition> { TestEvents.Create("a"), TestEvents.Create("b"), TestEvents.Create("c"), TestEvents.Create("late", 8) };
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_config);
            foreach (var item in _deck)
                Object.DestroyImmediate(item);
        }

        [Test]
        public void Forecast_RevealsTheEventThatLaterHappens()
        {
            for (var seed = 1; seed <= 30; seed++)
            {
                var state = NewState(seed);
                state.Month = 1;

                Assert.That(_rules.TryForecast(state, _deck), Is.True);
                Assert.That(state.ForecastEventMonth, Is.EqualTo(_config.EventIntervalMonths));

                state.Month = state.ForecastEventMonth;

                Assert.That(EventRules.Pick(state, _deck, _config).Id, Is.EqualTo(state.ForecastEventId));
            }
        }

        [Test]
        public void Forecast_WithPendingEvent_SkipsIt()
        {
            for (var seed = 1; seed <= 30; seed++)
            {
                var state = NewState(seed);
                state.Month = 8;
                state.PendingEventId = EventRules.Pick(state, _deck, _config).Id;

                Assert.That(_rules.TryForecast(state, _deck), Is.True);
                Assert.That(state.ForecastEventId, Is.Not.EqualTo(state.PendingEventId));

                state.LastEventId = state.PendingEventId;
                state.PendingEventId = string.Empty;
                state.Month = state.ForecastEventMonth;

                Assert.That(EventRules.Pick(state, _deck, _config).Id, Is.EqualTo(state.ForecastEventId));
            }
        }

        [Test]
        public void Forecast_CostsMoneyAndIsNotRepeated()
        {
            var state = NewState(1);
            state.Month = 1;

            _rules.TryForecast(state, _deck);

            Assert.That(state.Treasury, Is.EqualTo(20d - Gdp * _config.ForecastCostShare).Within(1e-6));
            Assert.That(_rules.HasForecast(state), Is.True);

            state.Month = 2;
            state.PendingEventId = state.ForecastEventId;

            Assert.That(_rules.HasForecast(state), Is.False);
            Assert.That(_rules.CanForecast(state, _deck), Is.True);
        }

        [Test]
        public void Forecast_NoEventsLeft_IsRefused()
        {
            var state = NewState(1);
            state.Month = _config.TermLengthMonths - 1;

            Assert.That(_rules.CanForecast(state, _deck), Is.False);
        }

        [Test]
        public void OnlyOneOperationPerMonth()
        {
            var state = NewState(1);
            state.Month = 1;
            _rules.TryForecast(state, _deck);

            Assert.That(_rules.CanCounter(state), Is.False);
            Assert.That(_rules.CanInfluence(state, state.Relations[0]), Is.False);

            state.Month++;

            Assert.That(_rules.CanCounter(state), Is.True);
            Assert.That(_rules.CanInfluence(state, state.Relations[0]), Is.True);
        }

        [Test]
        public void Operations_AreRefusedWhenUnaffordable()
        {
            var state = NewState(1);
            state.Treasury = 0.01d;

            Assert.That(_rules.TryForecast(state, _deck), Is.False);
            Assert.That(_rules.TryCounter(state), Is.False);
            Assert.That(_rules.TryInfluence(state, state.Relations[0], "x"), Is.EqualTo(IntelOutcome.Refused));
        }

        [Test]
        public void CounterIntel_HelpsArmyChecksForSixMonths()
        {
            var state = NewState(1);
            state.Army = 45f;
            var choice = new EventChoice("force", 0d, 5f, 0f, 0f, string.Empty, 0, 50f, -7f, -4f);
            Assert.That(EventRules.Passes(state, choice, _config), Is.False);

            Assert.That(_rules.TryCounter(state), Is.True);

            Assert.That(state.Treasury, Is.EqualTo(20d - Gdp * _config.CounterIntelCostShare).Within(1e-6));
            Assert.That(EventRules.CheckStrength(state, choice, _config), Is.EqualTo(45f + _config.CounterIntelArmyBonus));
            Assert.That(EventRules.Passes(state, choice, _config), Is.True);

            state.Month += _config.CounterIntelMonths;
            Assert.That(EventRules.Passes(state, choice, _config), Is.True);
            Assert.That(_rules.CanCounter(state), Is.False);

            state.Month++;
            Assert.That(EventRules.Passes(state, choice, _config), Is.False);
            Assert.That(_rules.CanCounter(state), Is.True);
        }

        [Test]
        public void Influence_RaisesRelationWithoutUsingDiplomaticAction()
        {
            var state = FindState(false);
            var relation = state.Relations[0];

            Assert.That(_rules.TryInfluence(state, relation, "x"), Is.EqualTo(IntelOutcome.Done));

            Assert.That(relation.Value, Is.EqualTo(10 + _config.InfluenceRelationGain));
            Assert.That(relation.LastActionMonth, Is.EqualTo(RelationState.NeverActed));
            Assert.That(state.Approval, Is.EqualTo(50f));
            Assert.That(state.Treasury, Is.EqualTo(20d - Gdp * _config.InfluenceCostShare).Within(1e-6));
            Assert.That(new DiplomacyRules(_config).CanDo(state, relation, DiplomaticAction.Aid), Is.True);
            Assert.That(state.Journal[0].Kind, Is.EqualTo(JournalKind.Intelligence));
        }

        [Test]
        public void Influence_Exposed_HurtsRelationAndApproval()
        {
            var state = FindState(true);
            var relation = state.Relations[0];

            Assert.That(_rules.TryInfluence(state, relation, "x"), Is.EqualTo(IntelOutcome.Exposed));

            Assert.That(relation.Value, Is.EqualTo(10 - _config.ExposureRelationLoss));
            Assert.That(state.Approval, Is.EqualTo(50f - _config.ExposureApprovalLoss));
            Assert.That(state.Treasury, Is.EqualTo(20d - Gdp * _config.InfluenceCostShare).Within(1e-6));
        }

        [Test]
        public void Influence_RollIsReproducible()
        {
            for (var seed = 1; seed <= 50; seed++)
            {
                var first = NewState(seed);
                var second = NewState(seed);
                first.Month = seed % 12;
                second.Month = seed % 12;

                Assert.That(_rules.TryInfluence(first, first.Relations[0], "x"), Is.EqualTo(_rules.TryInfluence(second, second.Relations[0], "x")));
                Assert.That(first.Relations[0].Value, Is.EqualTo(second.Relations[0].Value));
            }
        }

        [Test]
        public void Influence_ExposureIsAboutAQuarter()
        {
            var exposed = 0;
            for (var seed = 1; seed <= Seeds; seed++)
            {
                if (_rules.WillBeExposed(NewState(seed)))
                    exposed++;
            }

            Assert.That(exposed, Is.InRange(Seeds * 18 / 100, Seeds * 32 / 100));
        }

        private GameState FindState(bool exposed)
        {
            for (var seed = 1; seed <= Seeds; seed++)
            {
                var state = NewState(seed);
                if (_rules.WillBeExposed(state) == exposed)
                    return state;
            }

            return null;
        }

        private static GameState NewState(int seed)
        {
            var state = new GameState { Seed = seed, Gdp = Gdp, Treasury = 20d, Approval = 50f, Army = 40f };
            state.Relations.Add(new RelationState { CountryId = "UZB", Value = 10 });
            return state;
        }
    }
}
