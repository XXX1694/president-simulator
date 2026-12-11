using NUnit.Framework;
using UnityEditor;
using PresidentSimulator.Economy;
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

            Assert.That(ElectionRules.Result(state, _config, 48f, 6f), Is.EqualTo(54f).Within(1e-4f));
        }

        [Test]
        public void Forecast_BlendsThePastWithTheOutlook()
        {
            var state = new GameState { Approval = 60f };

            var expected = Mathf.Lerp(60f, 40f, _config.ElectionOutlookWeight);
            Assert.That(ElectionRules.Forecast(state, _config, 40f), Is.EqualTo(expected).Within(1e-4f));
        }

        [Test]
        public void Outlook_LeavesTheStateUntouched()
        {
            var state = LastMonth(52f);
            var month = state.Month;
            var treasury = state.Treasury;

            _resolver.Outlook(state);

            Assert.That(state.Month, Is.EqualTo(month));
            Assert.That(state.Treasury, Is.EqualTo(treasury));
            Assert.That(state.Approval, Is.EqualTo(52f));
            Assert.That(state.History, Is.Empty);
            Assert.That(state.Policy.TaxRate, Is.EqualTo(0.15f));
            Assert.That(state.Inflation, Is.EqualTo(0f));
            Assert.That(state.Army, Is.EqualTo(40f));
        }

        [Test]
        public void ElectionResult_IncludesTheOutlook()
        {
            var state = LastMonth(60f);
            for (var month = 1; month < _config.TermLengthMonths; month++)
                state.History.Add(new MonthRecord { Month = month, Approval = 60f, TaxRate = state.Policy.TaxRate });

            _resolver.Advance(state);

            Assert.That(state.PromiseEffect, Is.EqualTo(0f));
            var expected = ElectionRules.Result(state, _config, _resolver.Outlook(state), state.PromiseEffect);
            Assert.That(state.ElectionResult, Is.EqualTo(expected).Within(1e-3f));
            Assert.That(Mathf.Abs(state.ElectionResult - ElectionRules.Score(state, _config)), Is.GreaterThan(0.1f));
            Assert.That(_resolver.ElectionForecast(state), Is.EqualTo(state.ElectionResult));
        }

        [Test]
        public void OneMonthOfOutlook_MatchesTheNextMonthWithoutShock()
        {
            var config = ScriptableObject.CreateInstance<BalanceConfig>();
            var serialized = new SerializedObject(config);
            serialized.FindProperty("_shockBaseAmplitude").floatValue = 0f;
            serialized.FindProperty("_shockAmplitudePerYear").floatValue = 0f;
            serialized.FindProperty("_electionOutlookMonths").intValue = 1;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            var resolver = new TurnResolver(config);
            var state = LastMonth(52f);
            state.Month = 10;
            state.Policy.TaxRate = 0.2f;
            state.Policy.SpendingRate = 0.24f;
            var next = JsonUtility.FromJson<GameState>(JsonUtility.ToJson(state));

            resolver.Advance(next);

            Assert.That(resolver.Outlook(state), Is.EqualTo(next.Approval).Within(1e-3f));
            Object.DestroyImmediate(config);
        }

        [Test]
        public void Outlook_HoldsTheTaxHabitOfElectionDay()
        {
            const float oldTax = 0.15f;
            const float newTax = 0.05f;
            const float gap = 0.1f;
            var cut = WithArmyBudget(newTax, newTax + gap);
            for (var month = 1; month <= _config.TaxMemoryMonths; month++)
                cut.History.Add(new MonthRecord { Month = month, Approval = 52f, TaxRate = oldTax, BudgetGap = gap });
            var habit = MacroRules.HabitualTax(cut, _config);
            var settled = WithArmyBudget(habit, habit + gap);
            for (var month = 1; month <= _config.TaxMemoryMonths; month++)
                settled.History.Add(new MonthRecord { Month = month, Approval = 52f, TaxRate = habit, BudgetGap = gap });

            Assert.That(habit, Is.GreaterThan(newTax));
            Assert.That(_resolver.Outlook(cut), Is.EqualTo(_resolver.Outlook(settled)).Within(1e-3f));
        }

        [Test]
        public void Outlook_ReadsTheMarketAsItIsNow()
        {
            var first = LastMonth(52f);
            var second = LastMonth(52f);
            second.Seed = first.Seed + 7;

            Assert.That(_resolver.Outlook(second), Is.EqualTo(_resolver.Outlook(first)).Within(1e-4f));
        }

        [Test]
        public void Outlook_ValuesAFreshTaxCutBelowTheSameRateHeldForAYear()
        {
            var fresh = LastMonth(52f);
            var settled = LastMonth(52f);
            for (var month = 1; month <= _config.TaxMemoryMonths; month++)
            {
                fresh.History.Add(new MonthRecord { Month = month, Approval = 52f, TaxRate = 0.2f });
                settled.History.Add(new MonthRecord { Month = month, Approval = 52f, TaxRate = 0.16f });
            }

            fresh.Policy.TaxRate = settled.Policy.TaxRate = 0.16f;
            fresh.Policy.SpendingRate = settled.Policy.SpendingRate = 0.2f;

            Assert.That(_resolver.Outlook(fresh), Is.LessThan(_resolver.Outlook(settled)));
        }

        [Test]
        public void Outlook_IsLower_WhenTheArmyIsLeftWithoutMoney()
        {
            var funded = LastMonth(52f);
            var starved = LastMonth(52f);
            funded.Army = starved.Army = _config.SecureArmyLevel;
            funded.Policy.DefenseWeight = 1f;
            starved.Policy.DefenseWeight = 0f;
            starved.Policy.SpendingRate = funded.Policy.SpendingRate * (1f - funded.Policy.DefenseShare);

            Assert.That(_resolver.Outlook(starved), Is.LessThan(_resolver.Outlook(funded)));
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
        public void ElectionMonth_BelowOusterLine_EndsWithElection()
        {
            var state = LastMonth(0f);
            for (var month = 1; month < _config.TermLengthMonths; month++)
                state.History.Add(new MonthRecord { Month = month, Approval = 5f });

            _resolver.Advance(state);

            Assert.That(state.Month, Is.EqualTo(_config.TermLengthMonths));
            Assert.That(state.Approval, Is.LessThan(_config.OustedApproval));
            Assert.That(state.Outcome, Is.EqualTo(GameOutcome.LostElection));
        }

        [Test]
        public void MonthBeforeElection_BelowOusterLine_IsOusted()
        {
            var state = LastMonth(0f);
            state.Month = _config.TermLengthMonths - 2;
            for (var month = 1; month < state.Month; month++)
                state.History.Add(new MonthRecord { Month = month, Approval = 5f });

            _resolver.Advance(state);

            Assert.That(state.Month, Is.EqualTo(_config.TermLengthMonths - 1));
            Assert.That(state.Approval, Is.LessThan(_config.OustedApproval));
            Assert.That(state.Outcome, Is.EqualTo(GameOutcome.Ousted));
        }

        [Test]
        public void SteadyTerm_WinsElection()
        {
            var state = LastMonth(56f);
            for (var month = 1; month < _config.TermLengthMonths; month++)
                state.History.Add(new MonthRecord { Month = month, Approval = 56f });

            _resolver.Advance(state);

            Assert.That(state.Outcome, Is.EqualTo(GameOutcome.Reelected));
            Assert.That(state.ElectionResult, Is.GreaterThanOrEqualTo(_config.ReelectionApproval));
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

        private GameState WithArmyBudget(float tax, float spending)
        {
            var state = LastMonth(52f);
            state.Army = 100f;
            state.Treasury = state.Gdp * 0.08d;
            state.Policy = new Policy { TaxRate = tax, SpendingRate = spending, EconomyWeight = 0f, SocialWeight = 0f, DefenseWeight = 1f };
            return state;
        }
    }
}
