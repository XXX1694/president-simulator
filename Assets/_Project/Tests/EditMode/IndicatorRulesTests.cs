using NUnit.Framework;
using PresidentSimulator.Alerts;
using PresidentSimulator.Diplomacy;
using PresidentSimulator.Simulation;
using UnityEngine;

namespace PresidentSimulator.Tests
{
    public sealed class IndicatorRulesTests
    {
        private const double Gdp = 256d;

        private BalanceConfig _config;
        private GameState _state;

        [SetUp]
        public void SetUp()
        {
            _config = ScriptableObject.CreateInstance<BalanceConfig>();
            _state = new GameState
            {
                Gdp = Gdp,
                Treasury = 10d,
                Approval = _config.ReelectionApproval + 5f,
                Army = _config.SecureArmyLevel + 5f,
                Inflation = _config.ToleratedInflation - 0.01f,
                Unemployment = _config.ToleratedUnemployment - 0.01f
            };
        }

        [TearDown]
        public void TearDown() => Object.DestroyImmediate(_config);

        [Test]
        public void CalmCountry_ShowsNothing()
        {
            Assert.That(IndicatorRules.Approval(_state, _config), Is.EqualTo(IndicatorLevel.Normal));
            Assert.That(IndicatorRules.Treasury(_state, _config), Is.EqualTo(IndicatorLevel.Normal));
            Assert.That(IndicatorRules.Inflation(_state, _config), Is.EqualTo(IndicatorLevel.Normal));
            Assert.That(IndicatorRules.Unemployment(_state, _config), Is.EqualTo(IndicatorLevel.Normal));
            Assert.That(IndicatorRules.Army(_state, _config), Is.EqualTo(IndicatorLevel.Normal));
        }

        [Test]
        public void Approval_BelowTheElectionBar_AsksForAttention()
        {
            _state.Approval = _config.ReelectionApproval - 1f;

            Assert.That(IndicatorRules.Approval(_state, _config), Is.EqualTo(IndicatorLevel.Attention));
        }

        [Test]
        public void Approval_NearResignation_IsDanger()
        {
            _state.Approval = _config.OustedApproval + _config.AlertApprovalMargin - 1f;

            Assert.That(IndicatorRules.Approval(_state, _config), Is.EqualTo(IndicatorLevel.Danger));
        }

        [Test]
        public void Debt_WithinWhatVotersTolerate_IsNotFlagged()
        {
            _state.Treasury = -Gdp * (_config.ToleratedDebt - 0.01f);

            Assert.That(IndicatorRules.Treasury(_state, _config), Is.EqualTo(IndicatorLevel.Normal));
        }

        [Test]
        public void Debt_AboveWhatVotersTolerate_AsksForAttention()
        {
            _state.Treasury = -Gdp * (_config.ToleratedDebt + 0.01f);

            Assert.That(IndicatorRules.Treasury(_state, _config), Is.EqualTo(IndicatorLevel.Attention));
        }

        [Test]
        public void Debt_CloseToBankruptcy_IsDanger()
        {
            _state.Treasury = -Gdp * (_config.BankruptcyDebtRatio - _config.AlertDebtMargin + 0.01f);

            Assert.That(IndicatorRules.Treasury(_state, _config), Is.EqualTo(IndicatorLevel.Danger));
        }

        [TestCase(-0.001f, false)]
        [TestCase(0f, false)]
        [TestCase(0.001f, true)]
        public void InflationCell_LightsUpTogetherWithItsAlert(float aboveTolerated, bool expected)
        {
            _state.Inflation = _config.ToleratedInflation + aboveTolerated;

            Assert.That(IndicatorRules.Inflation(_state, _config) != IndicatorLevel.Normal, Is.EqualTo(expected));
            Assert.That(HasAlert(AlertKind.Inflation, AlertSeverity.Warning), Is.EqualTo(expected));
        }

        [TestCase(-0.001f, false)]
        [TestCase(0f, false)]
        [TestCase(0.001f, true)]
        public void UnemploymentCell_LightsUpTogetherWithItsAlert(float aboveTolerated, bool expected)
        {
            _state.Unemployment = _config.ToleratedUnemployment + aboveTolerated;

            Assert.That(IndicatorRules.Unemployment(_state, _config) != IndicatorLevel.Normal, Is.EqualTo(expected));
            Assert.That(HasAlert(AlertKind.Unemployment, AlertSeverity.Warning), Is.EqualTo(expected));
        }

        [TestCase(-0.001d, false)]
        [TestCase(0d, false)]
        [TestCase(0.001d, true)]
        public void TreasuryCell_LightsUpTogetherWithTheDebtWarning(double aboveTolerated, bool expected)
        {
            _state.Treasury = -Gdp * (_config.ToleratedDebt + aboveTolerated);

            Assert.That(IndicatorRules.Treasury(_state, _config) != IndicatorLevel.Normal, Is.EqualTo(expected));
            Assert.That(HasAlert(AlertKind.Debt, AlertSeverity.Warning), Is.EqualTo(expected));
        }

        [TestCase(-0.001d, false)]
        [TestCase(0d, false)]
        [TestCase(0.001d, true)]
        public void TreasuryCell_TurnsRedTogetherWithTheBankruptcyAlert(double aboveDangerous, bool expected)
        {
            _state.Treasury = -Gdp * (IndicatorRules.DangerousDebt(_config) + aboveDangerous);

            Assert.That(IndicatorRules.Treasury(_state, _config) == IndicatorLevel.Danger, Is.EqualTo(expected));
            Assert.That(HasAlert(AlertKind.Debt, AlertSeverity.Danger), Is.EqualTo(expected));
        }

        [TestCase(-0.001f, false)]
        [TestCase(0f, false)]
        [TestCase(0.001f, true)]
        public void InflationCell_TurnsRedTogetherWithItsDangerAlert(float aboveHigh, bool expected)
        {
            _state.Inflation = _config.HighInflation + aboveHigh;

            Assert.That(IndicatorRules.Inflation(_state, _config) == IndicatorLevel.Danger, Is.EqualTo(expected));
            Assert.That(HasAlert(AlertKind.Inflation, AlertSeverity.Danger), Is.EqualTo(expected));
        }

        [TestCase(-0.01f, true)]
        [TestCase(0f, false)]
        [TestCase(0.01f, false)]
        public void ApprovalCell_TurnsRedTogetherWithTheResignationAlert(float aboveMargin, bool expected)
        {
            _state.Approval = _config.OustedApproval + _config.AlertApprovalMargin + aboveMargin;

            Assert.That(IndicatorRules.Approval(_state, _config) == IndicatorLevel.Danger, Is.EqualTo(expected));
            Assert.That(HasAlert(AlertKind.Resignation, AlertSeverity.Danger), Is.EqualTo(expected));
        }

        [Test]
        public void Inflation_AboveTolerated_AsksForAttention_AndAboveHigh_IsDanger()
        {
            _state.Inflation = _config.ToleratedInflation + 0.005f;
            Assert.That(IndicatorRules.Inflation(_state, _config), Is.EqualTo(IndicatorLevel.Attention));

            _state.Inflation = _config.HighInflation + 0.005f;
            Assert.That(IndicatorRules.Inflation(_state, _config), Is.EqualTo(IndicatorLevel.Danger));
        }

        [Test]
        public void Unemployment_AboveTolerated_AsksForAttention()
        {
            _state.Unemployment = _config.ToleratedUnemployment + 0.005f;

            Assert.That(IndicatorRules.Unemployment(_state, _config), Is.EqualTo(IndicatorLevel.Attention));
        }

        [Test]
        public void Army_BelowTheSecureLevel_AsksForAttention()
        {
            _state.Army = _config.SecureArmyLevel - 1f;

            Assert.That(IndicatorRules.Army(_state, _config), Is.EqualTo(IndicatorLevel.Attention));
        }

        [Test]
        public void HostileNeighbour_RaisesTheSecureLevel()
        {
            _state.Army = _config.SecureArmyLevel + _config.HostileSecurityDemand - 1f;
            Assert.That(IndicatorRules.Army(_state, _config), Is.EqualTo(IndicatorLevel.Normal));

            _state.Relations.Add(new RelationState { CountryId = "RUS", Value = -10 });

            Assert.That(IndicatorRules.SecureArmyLevel(_state, _config), Is.EqualTo(_config.SecureArmyLevel + _config.HostileSecurityDemand));
            Assert.That(IndicatorRules.Army(_state, _config), Is.EqualTo(IndicatorLevel.Attention));
        }

        private bool HasAlert(AlertKind kind, AlertSeverity atLeast)
        {
            foreach (var alert in AlertRules.Evaluate(_state, _config, null, null, id => id))
            {
                if (alert.Kind == kind && alert.Severity >= atLeast)
                    return true;
            }

            return false;
        }

        [Test]
        public void SecureLevel_MatchesTheOneThatCostsApproval()
        {
            var resolver = new TurnResolver(_config);
            _state.Army = IndicatorRules.SecureArmyLevel(_state, _config) - 4f;

            var security = resolver.ApprovalBreakdown(_state).Find(factor => factor.Kind == ApprovalFactorKind.Security);

            Assert.That(security.Value, Is.EqualTo(-_config.InsecurityApprovalPenaltyPerPoint * 4f).Within(1e-4f));
        }
    }
}
