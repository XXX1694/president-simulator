using NUnit.Framework;
using PresidentSimulator.Simulation;
using UnityEngine;

namespace PresidentSimulator.Tests
{
    public sealed class TurnResolverTests
    {
        private const int Seed = 12345;
        private const double StartGdp = 260d;
        private const double StartTreasury = 30d;
        private const float StartApproval = 55f;
        private const float StartArmy = 40f;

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
        public void Advance_IncrementsMonth()
        {
            var state = CreateState();

            _resolver.Advance(state);

            Assert.That(state.Month, Is.EqualTo(1));
        }

        [Test]
        public void DebtWithinWhatVotersTolerate_CostsNoApproval()
        {
            var state = CreateState();
            state.Treasury = -StartGdp * (_config.ToleratedDebt - 0.02f);

            Assert.That(DebtFactor(state), Is.EqualTo(0f));
        }

        [Test]
        public void DebtAboveWhatVotersTolerate_CostsApprovalForTheExcess()
        {
            var state = CreateState();
            state.Treasury = -StartGdp * (_config.ToleratedDebt + 0.05f);

            Assert.That(DebtFactor(state), Is.EqualTo(-_config.DebtApprovalPenaltyPerPoint * 5f).Within(1e-3f));
        }

        [Test]
        public void Advance_BalancedBudgetWithoutDebt_KeepsTreasury()
        {
            var state = CreateState();
            state.Policy.TaxRate = 0.2f;
            state.Policy.SpendingRate = 0.2f;

            _resolver.Advance(state);

            Assert.That(state.Treasury, Is.EqualTo(StartTreasury).Within(1e-6));
        }

        [Test]
        public void Advance_SurplusPolicy_GrowsTreasuryByMonthlyBalance()
        {
            var state = CreateState();
            state.Policy.TaxRate = 0.3f;
            state.Policy.SpendingRate = 0.2f;
            var expected = StartTreasury + (0.3 - 0.2) * StartGdp / 12d;

            _resolver.Advance(state);

            Assert.That(state.Treasury, Is.EqualTo(expected).Within(1e-4));
        }

        [Test]
        public void Advance_SameSeedAndPolicy_IsDeterministic()
        {
            var first = CreateState();
            var second = CreateState();

            for (var i = 0; i < 12; i++)
            {
                _resolver.Advance(first);
                _resolver.Advance(second);
            }

            Assert.That(first.Gdp, Is.EqualTo(second.Gdp));
            Assert.That(first.Approval, Is.EqualTo(second.Approval));
        }

        [Test]
        public void Advance_ApprovalMovesTowardTargetGradually()
        {
            var state = CreateState();
            state.Approval = 90f;
            var target = _resolver.Forecast(state).ApprovalTarget;

            _resolver.Advance(state);

            Assert.That(state.Approval, Is.LessThan(90f));
            Assert.That(state.Approval, Is.GreaterThan(target));
        }

        [Test]
        public void Advance_DefaultPolicy_SurvivesFullTerm()
        {
            var state = CreateState();

            for (var i = 0; i < _config.TermLengthMonths; i++)
                _resolver.Advance(state);

            Assert.That(state.IsOver, Is.True);
            Assert.That(state.Outcome, Is.Not.EqualTo(GameOutcome.Bankrupt));
            Assert.That(state.Outcome, Is.Not.EqualTo(GameOutcome.Ousted));
        }

        [Test]
        public void Advance_HugeDebt_EndsInBankruptcy()
        {
            var state = CreateState();
            state.Treasury = -StartGdp * (_config.BankruptcyDebtRatio + 0.1f);

            _resolver.Advance(state);

            Assert.That(state.Outcome, Is.EqualTo(GameOutcome.Bankrupt));
        }

        [Test]
        public void Advance_ApprovalCollapse_OustsPresident()
        {
            var state = CreateState();
            state.Approval = 0f;
            state.Policy.TaxRate = _config.MaxTaxRate;
            state.Policy.SpendingRate = _config.MinSpendingRate;

            _resolver.Advance(state);

            Assert.That(state.Outcome, Is.EqualTo(GameOutcome.Ousted));
        }

        [Test]
        public void Advance_LastMonthWithHighApproval_Reelects()
        {
            var state = CreateState();
            state.Month = _config.TermLengthMonths - 1;
            state.Approval = 90f;

            _resolver.Advance(state);

            Assert.That(state.Outcome, Is.EqualTo(GameOutcome.Reelected));
        }

        [Test]
        public void Advance_LastMonthWithLowApproval_LosesElection()
        {
            var state = CreateState();
            state.Month = _config.TermLengthMonths - 1;
            state.Approval = 30f;
            state.Policy.SocialWeight = 0f;

            _resolver.Advance(state);

            Assert.That(state.Outcome, Is.EqualTo(GameOutcome.LostElection));
        }

        [Test]
        public void Advance_AfterGameOver_ChangesNothing()
        {
            var state = CreateState();
            state.Outcome = GameOutcome.Reelected;
            var month = state.Month;

            _resolver.Advance(state);

            Assert.That(state.Month, Is.EqualTo(month));
        }

        [Test]
        public void Advance_OutOfRangePolicy_IsClampedToLimits()
        {
            var state = CreateState();
            state.Policy.TaxRate = 5f;
            state.Policy.SpendingRate = -1f;

            _resolver.Advance(state);

            Assert.That(state.Policy.TaxRate, Is.EqualTo(_config.MaxTaxRate));
            Assert.That(state.Policy.SpendingRate, Is.EqualTo(_config.MinSpendingRate));
        }

        [Test]
        public void Forecast_HigherTaxes_LowerApprovalTarget()
        {
            var low = CreateState();
            var high = CreateState();
            high.Policy.TaxRate = _config.MaxTaxRate;

            var lowTarget = _resolver.Forecast(low).ApprovalTarget;
            var highTarget = _resolver.Forecast(high).ApprovalTarget;

            Assert.That(highTarget, Is.LessThan(lowTarget));
        }

        [Test]
        public void Forecast_NoDefenseSpending_LowersArmyTarget()
        {
            var state = CreateState();
            state.Policy.DefenseWeight = 0f;

            Assert.That(_resolver.Forecast(state).ArmyTarget, Is.EqualTo(0f));
        }

        [Test]
        public void ApprovalBreakdown_SumsToForecastTarget()
        {
            var state = CreateState();
            var sum = 0f;
            foreach (var factor in _resolver.ApprovalBreakdown(state))
                sum += factor.Value;

            Assert.That(sum, Is.EqualTo(_resolver.Forecast(state).ApprovalTarget).Within(1e-3f));
        }

        private GameState CreateState()
        {
            return new GameState
            {
                CountryId = "KAZ",
                Seed = Seed,
                Gdp = StartGdp,
                Treasury = StartTreasury,
                Approval = StartApproval,
                Army = StartArmy,
                Policy = new Policy { TaxRate = _config.DefaultTaxRate, SpendingRate = _config.DefaultSpendingRate }
            };
        }

        private float DebtFactor(GameState state)
        {
            foreach (var factor in _resolver.ApprovalBreakdown(state))
            {
                if (factor.Kind == ApprovalFactorKind.Debt)
                    return factor.Value;
            }

            return float.NaN;
        }
    }
}
