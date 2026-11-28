using NUnit.Framework;
using PresidentSimulator.Economy;
using PresidentSimulator.Simulation;
using UnityEngine;

namespace PresidentSimulator.Tests
{
    public sealed class MarketRulesTests
    {
        private const int Seeds = 20;

        private BalanceConfig _config;
        private TurnResolver _resolver;

        [SetUp]
        public void SetUp()
        {
            _config = ScriptableObject.CreateInstance<BalanceConfig>();
            _resolver = new TurnResolver(_config);
        }

        [TearDown]
        public void TearDown() => Object.DestroyImmediate(_config);

        [Test]
        public void Index_IsStableForSeedAndMonth_AndBounded()
        {
            for (var month = 0; month < _config.TermLengthMonths; month++)
            {
                var value = MarketRules.Index(7, month, _config);

                Assert.That(value, Is.EqualTo(MarketRules.Index(7, month, _config)));
                Assert.That(value, Is.InRange(-1f, 1f));
            }
        }

        [Test]
        public void EveryTerm_HasBoomAndSlump()
        {
            for (var seed = 1; seed <= Seeds; seed++)
            {
                var high = float.MinValue;
                var low = float.MaxValue;
                for (var month = 0; month < _config.TermLengthMonths; month++)
                {
                    high = Mathf.Max(high, MarketRules.Index(seed, month, _config));
                    low = Mathf.Min(low, MarketRules.Index(seed, month, _config));
                }

                Assert.That(high, Is.GreaterThan(_config.MarketPhaseThreshold), "seed " + seed);
                Assert.That(low, Is.LessThan(-_config.MarketPhaseThreshold), "seed " + seed);
            }
        }

        [Test]
        public void Phase_FollowsIndex()
        {
            Assert.That(MarketRules.Phase(State(0.8f), _config), Is.EqualTo(MarketPhase.Boom));
            Assert.That(MarketRules.Phase(State(-0.8f), _config), Is.EqualTo(MarketPhase.Slump));
            Assert.That(MarketRules.Phase(State(0.1f), _config), Is.EqualTo(MarketPhase.Calm));
        }

        [Test]
        public void Slump_SlowsGrowth_AndCutsResourceRevenue()
        {
            var calm = State(0f);
            var slump = State(-1f);

            Assert.That(_resolver.Forecast(slump).AnnualGrowth, Is.EqualTo(_resolver.Forecast(calm).AnnualGrowth - _config.MarketGrowthSwing).Within(1e-6f));
            Assert.That(_resolver.Budget(slump).Resources, Is.EqualTo(-slump.ResourceShare * slump.Gdp / 12d).Within(1e-6));
            Assert.That(_resolver.Forecast(slump).MonthlyBalance, Is.EqualTo(_resolver.Forecast(calm).MonthlyBalance + _resolver.Budget(slump).Resources).Within(1e-6));
        }

        [Test]
        public void HardDifficulty_WidensTheSwing()
        {
            var normal = State(1f);
            var hard = State(1f);
            hard.Difficulty = Difficulty.Hard;

            Assert.That(MarketRules.Growth(hard, _config), Is.GreaterThan(MarketRules.Growth(normal, _config)));
        }

        [Test]
        public void Stimulus_WorksBetterInSlump()
        {
            var calm = State(0f);
            var slump = State(-1f);
            calm.Policy.SpendingRate = 0.25f;
            slump.Policy.SpendingRate = 0.25f;

            Assert.That(MacroRules.DemandGrowth(slump, _config, 0f), Is.EqualTo(MacroRules.DemandGrowth(calm, _config, 0f) * (1f + _config.SlumpStimulusBoost)).Within(1e-6f));
        }

        [Test]
        public void Deficit_InflatesMoreInBoom()
        {
            var calm = State(0f);
            var boom = State(1f);
            calm.Policy.SpendingRate = 0.3f;
            boom.Policy.SpendingRate = 0.3f;

            Assert.That(MacroRules.InflationTarget(boom, _config, 0.03f, 0f), Is.GreaterThan(MacroRules.InflationTarget(calm, _config, 0.03f, 0f)));
        }

        [Test]
        public void Advance_MovesMarketAlongItsCycle()
        {
            var state = State(0f);
            state.Seed = 9;

            _resolver.Advance(state);

            Assert.That(state.MarketIndex, Is.EqualTo(MarketRules.Index(9, 1, _config)));
        }

        [Test]
        public void PhaseChange_IsWrittenToJournal()
        {
            var state = State(0f);
            state.Seed = 4;
            var changes = 0;
            for (var month = 0; month < _config.TermLengthMonths - 1; month++)
            {
                var before = MarketRules.Phase(state, _config);
                var entries = state.Journal.Count;
                _resolver.Advance(state);
                if (state.IsOver)
                    break;

                var changed = MarketRules.Phase(state, _config) != before;
                Assert.That(state.Journal.Count - entries, Is.EqualTo(changed ? 1 : 0), "month " + month);
                changes += changed ? 1 : 0;
            }

            Assert.That(changes, Is.GreaterThan(1));
        }

        [Test]
        public void GrowthBreakdown_WithMarket_SumsToForecast()
        {
            var state = State(-0.7f);
            var sum = 0f;
            foreach (var factor in _resolver.GrowthBreakdown(state))
                sum += factor.Value;

            Assert.That(sum, Is.EqualTo(_resolver.Forecast(state).AnnualGrowth).Within(1e-6f));
        }

        private GameState State(float market)
        {
            return new GameState
            {
                Gdp = 240d,
                Treasury = 10d,
                Approval = 50f,
                Army = 40f,
                MarketIndex = market,
                ResourceShare = 0.02f,
                Inflation = _config.BaseInflation,
                Unemployment = _config.NaturalUnemployment,
                Policy = new Policy { TaxRate = 0.2f, SpendingRate = 0.2f }
            };
        }
    }
}
