using NUnit.Framework;
using PresidentSimulator.Diplomacy;
using PresidentSimulator.Simulation;
using UnityEngine;

namespace PresidentSimulator.Tests
{
    public sealed class IndicatorRulesTests
    {
        private const double Gdp = 200d;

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
