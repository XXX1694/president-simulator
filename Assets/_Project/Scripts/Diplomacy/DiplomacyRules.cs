using PresidentSimulator.Simulation;
using UnityEngine;

namespace PresidentSimulator.Diplomacy
{
    public sealed class DiplomacyRules
    {
        public const int MinRelation = -100;
        public const int MaxRelation = 100;
        private const float MaxStat = 100f;

        private readonly BalanceConfig _config;

        public DiplomacyRules(BalanceConfig config)
        {
            _config = config;
        }

        public static RelationState Find(GameState state, string countryId)
        {
            return state.Relations.Find(relation => relation.CountryId == countryId);
        }

        public static int TradeCount(GameState state) => state.Relations.FindAll(relation => relation.HasTrade).Count;

        public static int HostileCount(GameState state) => state.Relations.FindAll(relation => relation.Value < 0).Count;

        public static int SecurityCount(GameState state) => state.Relations.FindAll(relation => relation.HasSecurity).Count;

        public static void ChangeRelation(RelationState relation, int delta)
        {
            relation.Value = Mathf.Clamp(relation.Value + delta, MinRelation, MaxRelation);
            if (relation.Value >= 0)
                return;

            relation.HasTrade = false;
            relation.HasSecurity = false;
        }

        public double AidCost(GameState state) => state.Gdp * _config.AidCostShare;

        public bool CanDo(GameState state, RelationState relation, DiplomaticAction action)
        {
            if (state.IsOver || relation == null || relation.LastActionMonth == state.Month)
                return false;

            return action switch
            {
                DiplomaticAction.Aid => state.Treasury >= AidCost(state) && relation.Value < MaxRelation,
                DiplomaticAction.Trade => !relation.HasTrade && relation.Value >= _config.TradeRelationRequired,
                DiplomaticAction.Security => !relation.HasSecurity && relation.Value >= _config.SecurityRelationRequired,
                DiplomaticAction.Pressure => relation.Value > MinRelation && state.LastPressureMonth != state.Month,
                _ => false
            };
        }

        public bool TryDo(GameState state, RelationState relation, DiplomaticAction action)
        {
            if (!CanDo(state, relation, action))
                return false;

            switch (action)
            {
                case DiplomaticAction.Aid:
                    state.Treasury -= AidCost(state);
                    ChangeRelation(relation, _config.AidRelationGain);
                    break;
                case DiplomaticAction.Trade:
                    relation.HasTrade = true;
                    ChangeRelation(relation, _config.TreatyRelationGain);
                    break;
                case DiplomaticAction.Security:
                    relation.HasSecurity = true;
                    ChangeRelation(relation, _config.TreatyRelationGain);
                    break;
                case DiplomaticAction.Pressure:
                    state.Approval = Mathf.Clamp(state.Approval + _config.PressureApprovalGain, 0f, MaxStat);
                    ChangeRelation(relation, -_config.PressureRelationLoss);
                    state.LastPressureMonth = state.Month;
                    break;
            }

            relation.LastActionMonth = state.Month;
            return true;
        }
    }
}
