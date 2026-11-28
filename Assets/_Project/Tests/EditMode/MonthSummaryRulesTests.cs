using System.Collections.Generic;
using NUnit.Framework;
using PresidentSimulator.Alerts;
using PresidentSimulator.Journal;
using PresidentSimulator.Reports;
using PresidentSimulator.Simulation;
using UnityEngine;

namespace PresidentSimulator.Tests
{
    public sealed class MonthSummaryRulesTests
    {
        private BalanceConfig _config;
        private TurnResolver _resolver;
        private GameState _state;

        [SetUp]
        public void SetUp()
        {
            _config = ScriptableObject.CreateInstance<BalanceConfig>();
            _resolver = new TurnResolver(_config);
            _state = new GameState
            {
                CountryId = "KAZ",
                Seed = 7,
                Gdp = 260d,
                Treasury = 30d,
                Approval = 55f,
                Army = 40f,
                Policy = new Policy { TaxRate = _config.DefaultTaxRate, SpendingRate = _config.DefaultSpendingRate }
            };
        }

        [TearDown]
        public void TearDown() => Object.DestroyImmediate(_config);

        [Test]
        public void ApprovalReasons_ListWhatMoved_BiggestFirst_AndSkipWhatStayed()
        {
            var before = new List<ApprovalFactor>
            {
                new(ApprovalFactorKind.Base, 38f),
                new(ApprovalFactorKind.Taxes, -4f),
                new(ApprovalFactorKind.Growth, 6f),
                new(ApprovalFactorKind.Inflation, -1f)
            };
            var after = new List<ApprovalFactor>
            {
                new(ApprovalFactorKind.Base, 38f),
                new(ApprovalFactorKind.Taxes, -4.5f),
                new(ApprovalFactorKind.Growth, 8f),
                new(ApprovalFactorKind.Inflation, -1.02f)
            };

            var reasons = MonthSummaryRules.ApprovalReasons(before, after);

            Assert.That(reasons, Has.Count.EqualTo(2));
            Assert.That(reasons[0].Kind, Is.EqualTo(ApprovalFactorKind.Growth));
            Assert.That(reasons[0].Value, Is.EqualTo(2f).Within(1e-5f));
            Assert.That(reasons[1].Kind, Is.EqualTo(ApprovalFactorKind.Taxes));
            Assert.That(reasons[1].Value, Is.EqualTo(-0.5f).Within(1e-5f));
        }

        [Test]
        public void ApprovalReasons_TreatAFactorThatAppeared_AsItsWholeValue()
        {
            var before = new List<ApprovalFactor>();
            var after = new List<ApprovalFactor> { new(ApprovalFactorKind.Laws, 1.5f) };

            var reasons = MonthSummaryRules.ApprovalReasons(before, after);

            Assert.That(reasons, Has.Count.EqualTo(1));
            Assert.That(reasons[0].Value, Is.EqualTo(1.5f));
        }

        [Test]
        public void BudgetLines_AddUpToTheTreasuryChange()
        {
            var budget = new BudgetBreakdown(4.5d, 1.7d, 1.6d, 1.5d, -0.2d, -0.1d, 0.07d);

            var lines = MonthSummaryRules.BudgetLines(budget, 5d);

            var sum = 0d;
            foreach (var line in lines)
                sum += line.Amount;
            Assert.That(sum, Is.EqualTo(budget.Balance - 5d).Within(1e-9d));
            Assert.That(lines[0].Kind, Is.EqualTo(BudgetLineKind.Taxes));
            Assert.That(lines[0].Amount, Is.EqualTo(4.5d));
            Assert.That(lines.Exists(line => line.Kind == BudgetLineKind.Economy && line.Amount < 0d), Is.True);
            Assert.That(lines.Exists(line => line.Kind == BudgetLineKind.LoanRepaid && line.Amount == -5d), Is.True);
        }

        [Test]
        public void BudgetLines_SkipEmptyItems()
        {
            var budget = new BudgetBreakdown(4d, 1d, 1d, 1d, 0d, 0d, 0d);

            var lines = MonthSummaryRules.BudgetLines(budget, 0d);

            Assert.That(lines, Has.Count.EqualTo(4));
        }

        [Test]
        public void NewEntries_AreThoseWrittenAfterTheLastSeenOne()
        {
            JournalRules.Add(_state, JournalKind.Law, "старое");
            var seen = _state.Journal[0];
            JournalRules.Add(_state, JournalKind.Event, "событие");
            JournalRules.Add(_state, JournalKind.Technology, "наука");

            var entries = MonthSummaryRules.NewEntries(_state, seen);

            Assert.That(entries, Has.Count.EqualTo(2));
            Assert.That(entries[0].Text, Is.EqualTo("наука"));
            Assert.That(entries[1].Text, Is.EqualTo("событие"));
        }

        [Test]
        public void NewEntries_WithNothingSeen_AreAllOfThem()
        {
            JournalRules.Add(_state, JournalKind.Event, "событие");

            Assert.That(MonthSummaryRules.NewEntries(_state, null), Has.Count.EqualTo(1));
        }

        [Test]
        public void NewAlerts_SkipWhatThePlayerAlreadyKnew_EvenIfTheNumberChanged()
        {
            var before = new List<Alert> { new(AlertSeverity.Warning, "Инфляция 7,6%", AlertKind.Inflation) };
            var after = new List<Alert> { new(AlertSeverity.Warning, "Инфляция 7,9%", AlertKind.Inflation) };

            Assert.That(MonthSummaryRules.NewAlerts(before, after), Is.Empty);
        }

        [Test]
        public void NewAlerts_ReportANewKind_ANewSubject_AndAWorseSeverity()
        {
            var before = new List<Alert>
            {
                new(AlertSeverity.Info, "Долг 5% ВВП", AlertKind.Debt),
                new(AlertSeverity.Warning, "Россия: отношения -40", AlertKind.Relation, "RUS"),
                new(AlertSeverity.Info, "Спад", AlertKind.Market, "Slump")
            };
            var after = new List<Alert>
            {
                new(AlertSeverity.Warning, "Долг 12% ВВП", AlertKind.Debt),
                new(AlertSeverity.Warning, "Россия: отношения -45", AlertKind.Relation, "RUS"),
                new(AlertSeverity.Warning, "Китай: отношения -30", AlertKind.Relation, "CHN"),
                new(AlertSeverity.Info, "Подъём", AlertKind.Market, "Boom"),
                new(AlertSeverity.Warning, "Безработица 8%", AlertKind.Unemployment)
            };

            var alerts = MonthSummaryRules.NewAlerts(before, after);

            Assert.That(alerts, Has.Count.EqualTo(4));
            Assert.That(alerts.Exists(alert => alert.Kind == AlertKind.Debt), Is.True);
            Assert.That(alerts.Exists(alert => alert.Subject == "CHN"), Is.True);
            Assert.That(alerts.Exists(alert => alert.Subject == "RUS"), Is.False);
            Assert.That(alerts.Exists(alert => alert.Subject == "Boom"), Is.True);
            Assert.That(alerts.Exists(alert => alert.Kind == AlertKind.Unemployment), Is.True);
        }

        [Test]
        public void NewAlerts_DoNotRepeatAnAlertThatGotMilder()
        {
            var before = new List<Alert> { new(AlertSeverity.Warning, "Долг 12% ВВП", AlertKind.Debt) };
            var after = new List<Alert> { new(AlertSeverity.Info, "Долг 8% ВВП", AlertKind.Debt) };

            Assert.That(MonthSummaryRules.NewAlerts(before, after), Is.Empty);
        }

        [Test]
        public void QuietMonth_IsNotSignificant()
        {
            var change = new MonthChange(-0.5d, 1.6d, 0f, 0f, 0f, 0.2f, 0f);

            Assert.That(Significant(change), Is.False);
        }

        [Test]
        public void MonthIsSignificant_WhenTheRatingMovedByAPoint()
        {
            Assert.That(Significant(new MonthChange(0d, 0d, 0f, 0f, 0f, -MonthSummaryRules.SignificantApprovalChange, 0f)), Is.True);
            Assert.That(Significant(new MonthChange(0d, 0d, 0f, 0f, 0f, MonthSummaryRules.SignificantApprovalChange - 0.01f, 0f)), Is.False);
        }

        [Test]
        public void MonthIsSignificant_WhenAnEventWaits()
        {
            _state.PendingEventId = "Strike";

            Assert.That(Significant(default), Is.True);
        }

        [Test]
        public void MonthIsSignificant_WhenSomethingHappened_OrNeedsAttention()
        {
            var entry = new List<JournalEntry> { new() { Text = "Изучено" } };
            var alert = new List<Alert> { new(AlertSeverity.Info, "Наука простаивает", AlertKind.Research) };

            Assert.That(MonthSummaryRules.IsSignificant(_state, default, new List<BudgetLine>(), entry, new List<Alert>()), Is.True);
            Assert.That(MonthSummaryRules.IsSignificant(_state, default, new List<BudgetLine>(), new List<JournalEntry>(), alert), Is.True);
        }

        [Test]
        public void MonthIsSignificant_WhenTheTreasuryCrossedZero()
        {
            _state.Treasury = -0.2d;

            Assert.That(Significant(new MonthChange(-0.5d, 0d, 0f, 0f, 0f, 0f, 0f)), Is.True);
            Assert.That(Significant(new MonthChange(0.1d, 0d, 0f, 0f, 0f, 0f, 0f)), Is.False);
        }

        [Test]
        public void Tracker_ExplainsARealTurn()
        {
            var tracker = new MonthTracker();
            tracker.Start(_state, _resolver.ApprovalBreakdown(_state), Alerts());
            _state.Policy.TaxRate += 0.05f;
            var treasury = _state.Treasury;

            tracker.BeforeTurn(_state, _resolver.Budget(_state));
            _resolver.Advance(_state);
            var summary = tracker.AfterTurn(_state, _resolver.ApprovalBreakdown(_state), Alerts(), _resolver.Forecast(_state).ApprovalTarget);

            Assert.That(summary.Month, Is.EqualTo(1));
            Assert.That(summary.Treasury, Is.EqualTo(_state.Treasury));
            Assert.That(summary.Change.Treasury, Is.EqualTo(_state.Treasury - treasury).Within(1e-9d));
            var budget = 0d;
            foreach (var line in summary.Budget)
                budget += line.Amount;
            Assert.That(budget, Is.EqualTo(summary.Change.Treasury).Within(1e-6d));
            Assert.That(new List<ApprovalFactor>(summary.ApprovalReasons).Exists(reason => reason.Kind == ApprovalFactorKind.Taxes && reason.Value < 0f), Is.True);
        }

        [Test]
        public void Tracker_KeepsTheChangeOfTheTurn_WhenTheStateMovesOn()
        {
            var tracker = new MonthTracker();
            tracker.Start(_state, _resolver.ApprovalBreakdown(_state), Alerts());
            tracker.BeforeTurn(_state, _resolver.Budget(_state));
            _resolver.Advance(_state);
            var summary = tracker.AfterTurn(_state, _resolver.ApprovalBreakdown(_state), Alerts(), 50f);
            var change = summary.Change.Treasury;

            _state.Treasury -= 10d;

            Assert.That(summary.Change.Treasury, Is.EqualTo(change));
        }

        [Test]
        public void Tracker_ReportsALoanRepaidThisTurn_AndOnlyOnce()
        {
            var tracker = new MonthTracker();
            _state.LoanDue = 5d;
            _state.LoanDueMonth = 1;
            tracker.Start(_state, _resolver.ApprovalBreakdown(_state), Alerts());

            tracker.BeforeTurn(_state, _resolver.Budget(_state));
            _resolver.Advance(_state);
            var first = tracker.AfterTurn(_state, _resolver.ApprovalBreakdown(_state), Alerts(), 50f);
            tracker.BeforeTurn(_state, _resolver.Budget(_state));
            _resolver.Advance(_state);
            var second = tracker.AfterTurn(_state, _resolver.ApprovalBreakdown(_state), Alerts(), 50f);

            Assert.That(new List<BudgetLine>(first.Budget).Exists(line => line.Kind == BudgetLineKind.LoanRepaid && line.Amount == -5d), Is.True);
            Assert.That(first.IsSignificant, Is.True);
            Assert.That(new List<BudgetLine>(second.Budget).Exists(line => line.Kind == BudgetLineKind.LoanRepaid), Is.False);
            Assert.That(new List<JournalEntry>(second.Happened).Exists(entry => entry.Text == JournalTexts.LoanRepaid), Is.False);
        }

        private bool Significant(MonthChange change)
        {
            return MonthSummaryRules.IsSignificant(_state, change, new List<BudgetLine>(), new List<JournalEntry>(), new List<Alert>());
        }

        private List<Alert> Alerts() => AlertRules.Evaluate(_state, _config, null, null, id => id);
    }
}
