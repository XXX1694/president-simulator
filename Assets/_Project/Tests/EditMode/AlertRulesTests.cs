using System.Collections.Generic;
using NUnit.Framework;
using PresidentSimulator.Alerts;
using PresidentSimulator.Diplomacy;
using PresidentSimulator.Promises;
using PresidentSimulator.Simulation;
using PresidentSimulator.Technology;
using UnityEditor;
using UnityEngine;

namespace PresidentSimulator.Tests
{
    public sealed class AlertRulesTests
    {
        private BalanceConfig _config;
        private TechDefinition _tech;
        private PromiseDefinition _promise;
        private GameState _state;

        [SetUp]
        public void SetUp()
        {
            _config = ScriptableObject.CreateInstance<BalanceConfig>();
            _tech = ScriptableObject.CreateInstance<TechDefinition>();
            var tech = new SerializedObject(_tech);
            tech.FindProperty("_id").stringValue = "tech";
            tech.ApplyModifiedPropertiesWithoutUndo();
            _promise = ScriptableObject.CreateInstance<PromiseDefinition>();
            var promise = new SerializedObject(_promise);
            promise.FindProperty("_id").stringValue = "growth";
            promise.FindProperty("_kind").enumValueIndex = (int)PromiseKind.GdpGrowth;
            promise.FindProperty("_target").floatValue = 0.25f;
            promise.ApplyModifiedPropertiesWithoutUndo();
            _state = new GameState { Month = 5, Gdp = 100d, StartGdp = 100d, Treasury = 10d, Approval = 60f, Army = 40f };
            _state.Relations.Add(new RelationState { CountryId = "RUS", Value = 20 });
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_config);
            Object.DestroyImmediate(_tech);
            Object.DestroyImmediate(_promise);
        }

        [Test]
        public void DebtCloseToBankruptcy_IsDanger_AndNamesTheLimit()
        {
            _state.Treasury = -_state.Gdp * (_config.BankruptcyDebtRatio - _config.AlertDebtMargin + 0.05f);

            var alerts = AlertRules.Evaluate(_state, _config, null, null, id => id);

            var debt = alerts.Find(alert => alert.Kind == AlertKind.Debt);
            Assert.That(debt.Severity, Is.EqualTo(AlertSeverity.Danger));
            Assert.That(debt.Text, Does.Contain("банкротство"));
            Assert.That(alerts[0].Severity, Is.EqualTo(AlertSeverity.Danger));
        }

        [Test]
        public void UnpaidLoanAboveTreasury_RaisesDebtAlert()
        {
            _state.LoanDue = _state.Treasury + _state.Gdp * (_config.ToleratedDebt + 0.05f);
            _state.LoanDueMonth = _state.Month + 1;

            var alerts = AlertRules.Evaluate(_state, _config, null, null, id => id);

            Assert.That(alerts.Find(alert => alert.Kind == AlertKind.Debt).Severity, Is.EqualTo(AlertSeverity.Warning));
        }

        [Test]
        public void EveryRelationAlert_NamesItsCountry_SoItCanLeadThere()
        {
            _state.Relations[0].Value = _config.AlertHostileRelation - 5;

            var alerts = AlertRules.Evaluate(_state, _config, null, null, id => id);

            var relation = alerts.Find(alert => alert.Kind == AlertKind.Relation);
            Assert.That(relation.Subject, Is.EqualTo("RUS"));
        }

        [Test]
        public void CalmState_HasNoAlerts()
        {
            Assert.That(Evaluate(), Is.Empty);
            Assert.That(AlertRules.TryWorst(Evaluate(), out _), Is.False);
        }

        [Test]
        public void SmallDebt_IsOnlyInformation()
        {
            _state.Treasury = -0.5d;

            AssertSingle(AlertSeverity.Info);
        }

        [Test]
        public void DebtAboveWhatVotersTolerate_Warns()
        {
            _state.Treasury = -_state.Gdp * (_config.ToleratedDebt + 0.05f);

            AssertSingle(AlertSeverity.Warning);
        }

        [Test]
        public void WarningsComeBeforeInformation()
        {
            _state.Treasury = -0.5d;
            _state.MarketIndex = -1f;
            _state.Inflation = _config.ToleratedInflation + 0.02f;

            var alerts = Evaluate();

            Assert.That(alerts, Has.Count.EqualTo(3));
            Assert.That(alerts[0].Severity, Is.EqualTo(AlertSeverity.Warning));
            Assert.That(alerts[1].Severity, Is.EqualTo(AlertSeverity.Info));
            Assert.That(alerts[2].Severity, Is.EqualTo(AlertSeverity.Info));
        }

        [Test]
        public void MarketSlumpAndBoom_AreInformation()
        {
            _state.MarketIndex = -1f;
            AssertSingle(AlertSeverity.Info);

            _state.MarketIndex = 1f;
            AssertSingle(AlertSeverity.Info);
        }

        [Test]
        public void ApprovalNearOusting_IsDanger()
        {
            _state.Approval = _config.OustedApproval + _config.AlertApprovalMargin - 1f;
            AssertSingle(AlertSeverity.Danger);

            _state.Approval = _config.OustedApproval + _config.AlertApprovalMargin;
            Assert.That(Evaluate(), Is.Empty);
        }

        [Test]
        public void ApprovalBelowReelection_WarnsOnlyInLastYear()
        {
            _state.Approval = _config.ReelectionApproval - 5f;
            Assert.That(Evaluate(), Is.Empty);

            _state.Month = _config.TermLengthMonths - _config.AlertMonthsLeft;
            AssertSingle(AlertSeverity.Warning);

            _state.Approval = _config.ReelectionApproval;
            Assert.That(Evaluate(), Is.Empty);
        }

        [Test]
        public void HostileNeighbour_WarnsFromThreshold()
        {
            _state.Relations[0].Value = _config.AlertHostileRelation + 1;
            Assert.That(Evaluate(), Is.Empty);

            _state.Relations[0].Value = _config.AlertHostileRelation;
            AssertSingle(AlertSeverity.Warning);
            Assert.That(Evaluate()[0].Text, Does.Contain("RUS"));
        }

        [Test]
        public void IdleResearch_IsInfoWhileTechsRemain()
        {
            var techs = new[] { _tech };
            AssertSingle(AlertSeverity.Info, techs);

            _state.ActiveTechId = "tech";
            Assert.That(Evaluate(techs), Is.Empty);

            _state.ActiveTechId = string.Empty;
            _state.ResearchedTechIds.Add("tech");
            Assert.That(Evaluate(techs), Is.Empty);
        }

        [Test]
        public void PromiseOffTrack_WarnsOnlyInLastYear()
        {
            _state.Gdp = 105d;
            Assert.That(Evaluate(null, _promise), Is.Empty);

            _state.Month = _config.TermLengthMonths - 8;
            AssertSingle(AlertSeverity.Warning, null, _promise);

            _state.Gdp = 124d;
            Assert.That(Evaluate(null, _promise), Is.Empty);
        }

        [Test]
        public void TryWorst_ReturnsHighestSeverity()
        {
            _state.Treasury = -1d;
            _state.Approval = 22f;

            var alerts = Evaluate(new[] { _tech });

            Assert.That(alerts.Count, Is.EqualTo(3));
            Assert.That(AlertRules.TryWorst(alerts, out var worst), Is.True);
            Assert.That(worst, Is.EqualTo(AlertSeverity.Danger));
        }

        [Test]
        public void FinishedGame_HasNoAlerts()
        {
            _state.Treasury = -1d;
            _state.Outcome = GameOutcome.LostElection;

            Assert.That(Evaluate(), Is.Empty);
        }

        private void AssertSingle(AlertSeverity severity, IReadOnlyList<TechDefinition> techs = null, PromiseDefinition promise = null)
        {
            var alerts = Evaluate(techs, promise);

            Assert.That(alerts.Count, Is.EqualTo(1));
            Assert.That(alerts[0].Severity, Is.EqualTo(severity));
            Assert.That(alerts[0].Text, Is.Not.Empty);
        }

        private List<Alert> Evaluate(IReadOnlyList<TechDefinition> techs = null, PromiseDefinition promise = null)
        {
            return AlertRules.Evaluate(_state, _config, techs, promise, id => id);
        }
    }
}
