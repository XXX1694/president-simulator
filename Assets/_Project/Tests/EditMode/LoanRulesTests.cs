using NUnit.Framework;
using PresidentSimulator.Economy;
using PresidentSimulator.Journal;
using PresidentSimulator.Simulation;
using UnityEngine;

namespace PresidentSimulator.Tests
{
    public sealed class LoanRulesTests
    {
        private const double Gdp = 260d;
        private const double StartTreasury = 30d;
        private const double DeepDebt = 0.3d;
        private const double BankruptcyMargin = 0.005d;

        private BalanceConfig _config;
        private LoanRules _rules;
        private TurnResolver _resolver;
        private GameState _state;

        [SetUp]
        public void SetUp()
        {
            _config = ScriptableObject.CreateInstance<BalanceConfig>();
            _rules = new LoanRules(_config);
            _resolver = new TurnResolver(_config);
            _state = new GameState { Seed = 3, Gdp = Gdp, Treasury = StartTreasury, Approval = 55f, Army = 40f, Policy = new Policy { TaxRate = 0.2f, SpendingRate = 0.2f } };
        }

        [TearDown]
        public void TearDown() => Object.DestroyImmediate(_config);

        [Test]
        public void TryTake_AddsShareOfGdpAndSetsDebt()
        {
            Assert.That(_rules.TryTake(_state), Is.True);

            Assert.That(_state.Treasury, Is.EqualTo(StartTreasury + Gdp * _config.LoanShare).Within(1e-6));
            Assert.That(_state.LoanDue, Is.EqualTo(Gdp * _config.LoanShare * (1d + _config.LoanPremium)).Within(1e-6));
            Assert.That(_state.LoanDueMonth, Is.EqualTo(_config.LoanTermMonths));
            Assert.That(_state.HasLoan, Is.True);
        }

        [Test]
        public void TryTake_RaisesDebtByPremium()
        {
            _state.Treasury = -Gdp * DeepDebt;
            var before = _state.DebtRatio;

            _rules.TryTake(_state);

            Assert.That(_state.DebtRatio, Is.EqualTo(before + _config.LoanShare * _config.LoanPremium).Within(1e-9));
        }

        [Test]
        public void TryTake_CountsAsDebtWhileTreasuryCoversLess()
        {
            _state.Treasury = 0d;

            _rules.TryTake(_state);

            Assert.That(_state.Treasury, Is.GreaterThan(0d));
            Assert.That(_state.DebtRatio, Is.EqualTo(_config.LoanShare * _config.LoanPremium).Within(1e-9));
        }

        [Test]
        public void TryTake_NearBankruptcy_DoesNotSaveFromIt()
        {
            _state.Treasury = -Gdp * (_config.BankruptcyDebtRatio + BankruptcyMargin);

            _rules.TryTake(_state);
            _resolver.Advance(_state);

            Assert.That(_state.Outcome, Is.EqualTo(GameOutcome.Bankrupt));
        }

        [Test]
        public void TryTake_OnlyOneLoanAtATime()
        {
            _rules.TryTake(_state);

            Assert.That(_rules.CanTake(_state), Is.False);
            Assert.That(_rules.TryTake(_state), Is.False);
        }

        [Test]
        public void Loan_IsRepaidAutomaticallyWithPremium()
        {
            _rules.TryTake(_state);
            var due = _state.LoanDue;

            for (var i = 0; i < _config.LoanTermMonths - 1; i++)
                _resolver.Advance(_state);

            Assert.That(_state.HasLoan, Is.True);
            Assert.That(_state.Treasury, Is.EqualTo(StartTreasury + Gdp * _config.LoanShare).Within(1e-4));

            var report = _resolver.Advance(_state);

            Assert.That(_state.HasLoan, Is.False);
            Assert.That(_state.LoanDue, Is.EqualTo(0d));
            Assert.That(_state.Treasury, Is.EqualTo(StartTreasury + Gdp * _config.LoanShare - due).Within(1e-4));
            Assert.That(report.TreasuryDelta, Is.EqualTo(-due).Within(1e-4));
            Assert.That(_rules.CanTake(_state), Is.True);
        }

        [Test]
        public void Loan_WritesJournalOnTakeAndRepay()
        {
            _rules.TryTake(_state);
            for (var i = 0; i < _config.LoanTermMonths; i++)
                _resolver.Advance(_state);

            var loan = _state.Journal.FindAll(entry => entry.Text == JournalTexts.LoanRepaid || entry.Text == JournalTexts.LoanTaken);
            Assert.That(loan.Count, Is.EqualTo(2));
            Assert.That(loan[0].Text, Is.EqualTo(JournalTexts.LoanRepaid));
            Assert.That(loan[1].Text, Is.EqualTo(JournalTexts.LoanTaken));
            Assert.That(loan[0].Kind, Is.EqualTo(JournalKind.Economy));
        }

        [Test]
        public void TryTake_NotInTheLastYear()
        {
            _state.Month = _config.TermLengthMonths - _config.LoanTermMonths;
            Assert.That(_rules.CanTake(_state), Is.False);

            _state.Month--;
            Assert.That(_rules.CanTake(_state), Is.True);
        }
    }
}
