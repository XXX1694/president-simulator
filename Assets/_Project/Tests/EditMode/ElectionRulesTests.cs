using NUnit.Framework;
using PresidentSimulator.Events;
using PresidentSimulator.Simulation;
using UnityEngine;

namespace PresidentSimulator.Tests
{
    public sealed class ElectionRulesTests
    {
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
        public void Score_WithoutHistory_IsCurrentApproval()
        {
            var state = new GameState { Approval = 57f };

            Assert.That(ElectionRules.Score(state, _config), Is.EqualTo(57f));
        }

        [Test]
        public void Score_BlendsLastYearWithWholeTerm()
        {
            var state = new GameState { Approval = 90f };
            for (var month = 1; month <= 24; month++)
                state.History.Add(new MonthRecord { Month = month, Approval = month <= 12 ? 30f : 60f });

            var expected = Mathf.Lerp(60f, 45f, _config.ElectionMemoryWeight);
            Assert.That(ElectionRules.Score(state, _config), Is.EqualTo(expected).Within(1e-4f));
        }

        [Test]
        public void LastMonthsBurst_BarelyMovesTheScore()
        {
            var steady = new GameState();
            var burst = new GameState();
            for (var month = 1; month <= 48; month++)
            {
                steady.History.Add(new MonthRecord { Month = month, Approval = 45f });
                burst.History.Add(new MonthRecord { Month = month, Approval = month > 45 ? 60f : 45f });
            }

            Assert.That(ElectionRules.Score(burst, _config) - ElectionRules.Score(steady, _config), Is.LessThan(3f));
        }

        [Test]
        public void Result_AddsPromiseInFull()
        {
            var state = new GameState { Approval = 48f };

            Assert.That(ElectionRules.Result(state, _config, 6f), Is.EqualTo(54f).Within(1e-4f));
        }

        [Test]
        public void LateSurge_AfterWeakTerm_LosesElection()
        {
            var state = LastMonth(60f);
            for (var month = 1; month < _config.TermLengthMonths; month++)
                state.History.Add(new MonthRecord { Month = month, Approval = 25f });

            _resolver.Advance(state);

            Assert.That(state.Approval, Is.GreaterThanOrEqualTo(_config.ReelectionApproval));
            Assert.That(state.Outcome, Is.EqualTo(GameOutcome.LostElection));
        }

        [Test]
        public void SteadyTerm_WinsElection()
        {
            var state = LastMonth(56f);
            for (var month = 1; month < _config.TermLengthMonths; month++)
                state.History.Add(new MonthRecord { Month = month, Approval = 56f });

            _resolver.Advance(state);

            Assert.That(state.Outcome, Is.EqualTo(GameOutcome.Reelected));
            Assert.That(state.ElectionResult, Is.EqualTo(ElectionRules.Score(state, _config)).Within(1e-3f));
        }

        [Test]
        public void GrowthAboveSoftCap_AddsLittleApproval()
        {
            var boom = TestLaws.Create("boom", growth: 0.04f);
            var resolver = new TurnResolver(_config, null, null, new[] { boom });
            var state = new GameState { Gdp = 100d, Approval = 50f, Army = 40f, Policy = new Policy { TaxRate = 0.15f, SpendingRate = 0.15f, EconomyWeight = 1f, SocialWeight = 0f, DefenseWeight = 0f } };
            var before = resolver.Forecast(state);
            state.EnactedLawIds.Add("boom");
            var after = resolver.Forecast(state);

            Assert.That(before.AnnualGrowth, Is.GreaterThan(_config.GrowthSoftCap));
            Assert.That(after.ApprovalTarget - before.ApprovalTarget, Is.EqualTo(4f * _config.GrowthApprovalAboveCap).Within(1e-3f));
            Object.DestroyImmediate(boom);
        }

        [Test]
        public void Surplus_DragsGrowth_AndDeficitStimulusIsCapped()
        {
            var balanced = new GameState { Gdp = 100d, Approval = 50f, Policy = new Policy { TaxRate = 0.2f, SpendingRate = 0.2f } };
            var surplus = new GameState { Gdp = 100d, Approval = 50f, Policy = new Policy { TaxRate = 0.2f, SpendingRate = 0.1f, EconomyWeight = 1f, SocialWeight = 0f, DefenseWeight = 0f } };
            var deficit = new GameState { Gdp = 100d, Approval = 50f, Policy = new Policy { TaxRate = 0.2f, SpendingRate = 0.4f } };

            Assert.That(Demand(balanced), Is.EqualTo(0f));
            Assert.That(Demand(surplus), Is.EqualTo(-0.1f * _config.SurplusDrag).Within(1e-6f));
            Assert.That(Demand(deficit), Is.EqualTo(_config.StimulusCap).Within(1e-6f));
        }

        [Test]
        public void ClearUnknownPending_DropsMissingEvent_AndKeepsKnownOne()
        {
            var known = TestEvents.Create("Drought");
            var deck = new[] { known };
            var state = new GameState { PendingEventId = "Removed" };

            Assert.That(EventRules.ClearUnknownPending(state, deck), Is.True);
            Assert.That(state.PendingEventId, Is.Empty);

            state.PendingEventId = "Drought";
            Assert.That(EventRules.ClearUnknownPending(state, deck), Is.False);
            Assert.That(state.PendingEventId, Is.EqualTo("Drought"));
            Object.DestroyImmediate(known);
        }

        private float Demand(GameState state)
        {
            foreach (var factor in _resolver.GrowthBreakdown(state))
            {
                if (factor.Kind == GrowthFactorKind.Demand)
                    return factor.Value;
            }

            return float.NaN;
        }

        private GameState LastMonth(float approval)
        {
            return new GameState
            {
                Seed = 5,
                Month = _config.TermLengthMonths - 1,
                Gdp = 300d,
                Treasury = 20d,
                Approval = approval,
                Army = 40f,
                Policy = new Policy { TaxRate = 0.15f, SpendingRate = 0.15f, EconomyWeight = 1f, SocialWeight = 1f, DefenseWeight = 1f }
            };
        }
    }
}
