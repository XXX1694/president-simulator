using System.Collections.Generic;
using NUnit.Framework;
using PresidentSimulator.Diplomacy;
using PresidentSimulator.Globe;
using PresidentSimulator.Simulation;
using UnityEngine;

namespace PresidentSimulator.Tests
{
    public sealed class GlobeCueTrackerTests
    {
        private BalanceConfig _config;
        private DiplomacyRules _rules;
        private GlobeCueTracker _tracker;
        private List<GlobeCue> _cues;
        private GameState _state;
        private RelationState _russia;
        private RelationState _china;

        [SetUp]
        public void SetUp()
        {
            _config = ScriptableObject.CreateInstance<BalanceConfig>();
            _rules = new DiplomacyRules(_config);
            _tracker = new GlobeCueTracker();
            _cues = new List<GlobeCue>();
            _russia = new RelationState { CountryId = "RUS", Value = 60 };
            _china = new RelationState { CountryId = "CHN", Value = 10 };
            _state = new GameState { CountryId = "KAZ", Month = 5, Gdp = 260d, Treasury = 30d, Approval = 55f, Inflation = 0.05f };
            _state.Relations.Add(_russia);
            _state.Relations.Add(_china);
            _tracker.Observe(_state, _config, _cues);
        }

        [TearDown]
        public void TearDown() => Object.DestroyImmediate(_config);

        [Test]
        public void FirstLook_GivesNoCues()
        {
            Assert.That(_cues, Is.Empty);
        }

        [Test]
        public void NothingChanged_GivesNoCues()
        {
            Observe();

            Assert.That(_cues, Is.Empty);
        }

        [Test]
        public void MonthEnd_SendsWaveFromPlayer()
        {
            _state.Month++;

            Observe();

            Assert.That(_cues, Has.Count.EqualTo(1));
            Assert.That(_cues[0].Kind, Is.EqualTo(GlobeCueKind.MonthWave));
            Assert.That(_cues[0].CountryId, Is.EqualTo("KAZ"));
            Assert.That(_cues[0].WaitsForMap, Is.True);
        }

        [TestCase(DiplomaticAction.Aid, GlobeCueKind.Aid)]
        [TestCase(DiplomaticAction.Trade, GlobeCueKind.Trade)]
        [TestCase(DiplomaticAction.Security, GlobeCueKind.Security)]
        [TestCase(DiplomaticAction.Pressure, GlobeCueKind.Pressure)]
        public void DiplomaticAction_SendsOneArcOfItsKind(DiplomaticAction action, GlobeCueKind expected)
        {
            Assert.That(_rules.TryDo(_state, _russia, action), Is.True);

            Observe();

            Assert.That(_cues, Has.Count.EqualTo(1));
            Assert.That(_cues[0].Kind, Is.EqualTo(expected));
            Assert.That(_cues[0].CountryId, Is.EqualTo("RUS"));
            Assert.That(_cues[0].IsArc, Is.True);
        }

        [Test]
        public void RelationChangedOutsideTalks_FlashesThatCountry()
        {
            DiplomacyRules.ChangeRelation(_china, -15);

            Observe();

            Assert.That(_cues, Has.Count.EqualTo(1));
            Assert.That(_cues[0].Kind, Is.EqualTo(GlobeCueKind.RelationShift));
            Assert.That(_cues[0].CountryId, Is.EqualTo("CHN"));
            Assert.That(_cues[0].IsArc, Is.False);
        }

        [Test]
        public void SameActionSeenTwice_IsReportedOnce()
        {
            _rules.TryDo(_state, _russia, DiplomaticAction.Aid);
            Observe();

            Observe();

            Assert.That(_cues, Is.Empty);
        }

        [Test]
        public void NewGame_StartsFromScratch()
        {
            var other = new GameState { CountryId = "UZB", Month = 9 };
            other.Relations.Add(new RelationState { CountryId = "RUS", Value = -40 });

            _tracker.Observe(other, _config, _cues);

            Assert.That(_cues, Is.Empty);
        }

        [Test]
        public void Reelection_CelebratesInsteadOfWave()
        {
            _state.Month++;
            _state.Outcome = GameOutcome.Reelected;

            Observe();

            Assert.That(_cues, Has.Count.EqualTo(1));
            Assert.That(_cues[0].Kind, Is.EqualTo(GlobeCueKind.Victory));
            Assert.That(_cues[0].WaitsForMap, Is.False);
        }

        [TestCase(GameOutcome.LostElection)]
        [TestCase(GameOutcome.Bankrupt)]
        [TestCase(GameOutcome.Ousted)]
        public void AnyLoss_GivesMutedDefeat(GameOutcome outcome)
        {
            _state.Outcome = outcome;

            Observe();

            Assert.That(_cues, Has.Count.EqualTo(1));
            Assert.That(_cues[0].Kind, Is.EqualTo(GlobeCueKind.Defeat));
            Assert.That(_cues[0].WaitsForMap, Is.False);
        }

        [Test]
        public void PendingEvent_KeepsAlarmRippleOn()
        {
            Assert.That(_tracker.EventPending, Is.False);

            _state.PendingEventId = "strike";
            Observe();
            Assert.That(_tracker.EventPending, Is.True);

            _state.PendingEventId = string.Empty;
            Observe();
            Assert.That(_tracker.EventPending, Is.False);
        }

        [Test]
        public void Danger_FollowsTopBarDangerLevels()
        {
            Assert.That(_tracker.Danger, Is.False);

            _state.Approval = _config.OustedApproval + _config.AlertApprovalMargin - 1f;
            Observe();
            Assert.That(_tracker.Danger, Is.EqualTo(IndicatorRules.Approval(_state, _config) == IndicatorLevel.Danger));
            Assert.That(_tracker.Danger, Is.True);

            _state.Approval = 55f;
            _state.Inflation = _config.HighInflation + 0.01f;
            Observe();
            Assert.That(_tracker.Danger, Is.True);

            _state.Inflation = 0.05f;
            _state.Treasury = -_state.Gdp * (IndicatorRules.DangerousDebt(_config) + 0.01f);
            Observe();
            Assert.That(_tracker.Danger, Is.True);
        }

        [Test]
        public void AttentionLevel_IsNotDanger()
        {
            _state.Approval = _config.ReelectionApproval - 1f;
            _state.Treasury = -_state.Gdp * (_config.ToleratedDebt + 0.01f);

            Observe();

            Assert.That(_tracker.Danger, Is.False);
        }

        [Test]
        public void FinishedTerm_HasNoAlarms()
        {
            _state.PendingEventId = "strike";
            _state.Approval = 1f;
            _state.Outcome = GameOutcome.Ousted;

            Observe();

            Assert.That(_tracker.EventPending, Is.False);
            Assert.That(_tracker.Danger, Is.False);
        }

        private void Observe() => _tracker.Observe(_state, _config, _cues);
    }
}
