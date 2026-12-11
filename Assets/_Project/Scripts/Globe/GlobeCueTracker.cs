using System.Collections.Generic;
using PresidentSimulator.Diplomacy;
using PresidentSimulator.Simulation;

namespace PresidentSimulator.Globe
{
    public sealed class GlobeCueTracker
    {
        private readonly List<RelationState> _relations = new();
        private GameState _state;
        private int _month;
        private bool _over;

        public bool EventPending { get; private set; }
        public bool Danger { get; private set; }

        public void Observe(GameState state, BalanceConfig config, List<GlobeCue> cues)
        {
            cues.Clear();
            EventPending = !state.IsOver && !string.IsNullOrEmpty(state.PendingEventId);
            Danger = !state.IsOver && IsDanger(state, config);
            if (ReferenceEquals(state, _state))
                Compare(state, cues);

            Remember(state);
        }

        public static bool IsDanger(GameState state, BalanceConfig config)
        {
            return IndicatorRules.Approval(state, config) == IndicatorLevel.Danger
                || IndicatorRules.Treasury(state, config) == IndicatorLevel.Danger
                || IndicatorRules.Inflation(state, config) == IndicatorLevel.Danger;
        }

        public static GlobeCueKind ActionKind(RelationState before, RelationState after)
        {
            if (after.HasTrade && !before.HasTrade)
                return GlobeCueKind.Trade;
            if (after.HasSecurity && !before.HasSecurity)
                return GlobeCueKind.Security;
            return after.Value < before.Value ? GlobeCueKind.Pressure : GlobeCueKind.Aid;
        }

        private void Compare(GameState state, List<GlobeCue> cues)
        {
            if (state.IsOver && !_over)
                cues.Add(new GlobeCue(state.Outcome == GameOutcome.Reelected ? GlobeCueKind.Victory : GlobeCueKind.Defeat, state.CountryId));
            else if (state.Month > _month && !state.IsOver)
                cues.Add(new GlobeCue(GlobeCueKind.MonthWave, state.CountryId));

            foreach (var relation in state.Relations)
            {
                var before = Find(relation.CountryId);
                if (before == null)
                    continue;

                if (relation.LastActionMonth != before.LastActionMonth && relation.LastActionMonth == state.Month)
                    cues.Add(new GlobeCue(ActionKind(before, relation), relation.CountryId));
                else if (relation.Value != before.Value)
                    cues.Add(new GlobeCue(GlobeCueKind.RelationShift, relation.CountryId));
            }
        }

        private void Remember(GameState state)
        {
            _state = state;
            _month = state.Month;
            _over = state.IsOver;
            if (_relations.Count != state.Relations.Count)
            {
                _relations.Clear();
                foreach (var _ in state.Relations)
                    _relations.Add(new RelationState());
            }

            for (var i = 0; i < state.Relations.Count; i++)
            {
                var source = state.Relations[i];
                var copy = _relations[i];
                copy.CountryId = source.CountryId;
                copy.Value = source.Value;
                copy.HasTrade = source.HasTrade;
                copy.HasSecurity = source.HasSecurity;
                copy.LastActionMonth = source.LastActionMonth;
            }
        }

        private RelationState Find(string countryId)
        {
            foreach (var relation in _relations)
            {
                if (relation.CountryId == countryId)
                    return relation;
            }

            return null;
        }
    }
}
