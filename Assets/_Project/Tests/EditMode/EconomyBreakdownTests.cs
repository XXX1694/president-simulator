using NUnit.Framework;
using PresidentSimulator.Diplomacy;
using PresidentSimulator.Laws;
using PresidentSimulator.Simulation;
using UnityEngine;

namespace PresidentSimulator.Tests
{
    public sealed class EconomyBreakdownTests
    {
        private BalanceConfig _config;
        private LawDefinition _law;
        private TurnResolver _resolver;

        [SetUp]
        public void SetUp()
        {
            _config = ScriptableObject.CreateInstance<BalanceConfig>();
            _law = TestLaws.Create("law", growth: 0.004f, budget: -0.005f);
            _resolver = new TurnResolver(_config, null, null, new[] { _law });
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_config);
            Object.DestroyImmediate(_law);
        }

        [Test]
        public void GrowthBreakdown_SumsExactlyToForecast()
        {
            foreach (var state in States())
            {
                var total = 0f;
                foreach (var factor in _resolver.GrowthBreakdown(state))
                    total += factor.Value;

                Assert.That(total, Is.EqualTo(_resolver.Forecast(state).AnnualGrowth));
            }
        }

        [Test]
        public void GrowthBreakdown_NamesEveryPart()
        {
            var state = States()[1];
            var parts = _resolver.GrowthBreakdown(state);

            Assert.That(parts.Find(item => item.Kind == GrowthFactorKind.Base).Value, Is.EqualTo(_config.BaseAnnualGrowth));
            Assert.That(parts.Find(item => item.Kind == GrowthFactorKind.Trade).Value, Is.EqualTo(_config.TradeGrowthBonus));
            Assert.That(parts.Find(item => item.Kind == GrowthFactorKind.Hostility).Value, Is.EqualTo(-_config.HostileGrowthPenalty));
            Assert.That(parts.Find(item => item.Kind == GrowthFactorKind.Taxes).Value, Is.LessThan(0f));
            Assert.That(parts.Find(item => item.Kind == GrowthFactorKind.Investment).Value, Is.GreaterThan(0f));
            Assert.That(parts.Find(item => item.Kind == GrowthFactorKind.Laws).Value, Is.EqualTo(0.004f));
        }

        [Test]
        public void Budget_BalanceMatchesTreasuryChange()
        {
            foreach (var state in States())
            {
                var budget = _resolver.Budget(state);
                var before = state.Treasury;

                _resolver.Advance(state);

                Assert.That(state.Treasury - before, Is.EqualTo(budget.Balance).Within(1e-5));
            }
        }

        [Test]
        public void Budget_SplitsSpendingByPriorities()
        {
            var state = States()[1];
            var budget = _resolver.Budget(state);

            Assert.That(budget.Taxes, Is.EqualTo(state.Policy.TaxRate * state.Gdp / 12d).Within(1e-6));
            Assert.That(budget.Economy + budget.Social + budget.Defense, Is.EqualTo(state.Policy.SpendingRate * state.Gdp / 12d).Within(1e-5));
            Assert.That(budget.Laws, Is.EqualTo(-0.005f * state.Gdp / 12d).Within(1e-6));
            Assert.That(budget.Interest, Is.LessThan(0d));
        }

        private static GameState[] States()
        {
            var plain = new GameState { Seed = 1, Gdp = 260d, Treasury = 30d, Approval = 55f, Army = 40f, Policy = new Policy { TaxRate = 0.2f, SpendingRate = 0.2f } };
            var busy = new GameState { Seed = 2, Gdp = 180d, Treasury = -12d, Approval = 55f, Army = 40f, Policy = new Policy { TaxRate = 0.27f, SpendingRate = 0.31f, EconomyWeight = 1f, SocialWeight = 0.6f, DefenseWeight = 0.3f } };
            busy.EnactedLawIds.Add("law");
            busy.Relations.Add(new RelationState { CountryId = "A", Value = 40, HasTrade = true });
            busy.Relations.Add(new RelationState { CountryId = "B", Value = -20 });
            return new[] { plain, busy };
        }
    }
}
