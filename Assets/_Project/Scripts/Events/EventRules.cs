using System.Collections.Generic;
using PresidentSimulator.Diplomacy;
using PresidentSimulator.Simulation;
using UnityEngine;

namespace PresidentSimulator.Events
{
    public static class EventRules
    {
        private const float MaxStat = 100f;
        private const float Percent = 100f;
        private const int SeedMultiplier = 104729;

        public static bool IsEventMonth(GameState state, BalanceConfig config)
        {
            return !state.IsOver && state.Month > 0 && state.Month % config.EventIntervalMonths == 0;
        }

        public static EventDefinition Pick(GameState state, IReadOnlyList<EventDefinition> deck)
        {
            if (deck == null || deck.Count == 0)
                return null;

            var eligible = new List<EventDefinition>();
            foreach (var item in deck)
            {
                if (item != null && item.Id != state.LastEventId && IsEligible(state, item))
                    eligible.Add(item);
            }

            if (eligible.Count == 0)
                return null;

            var random = new System.Random(unchecked(state.Seed * SeedMultiplier + state.Month));
            return eligible[random.Next(eligible.Count)];
        }

        public static EventDefinition Find(IReadOnlyList<EventDefinition> deck, string id)
        {
            if (deck == null || string.IsNullOrEmpty(id))
                return null;

            foreach (var item in deck)
            {
                if (item != null && item.Id == id)
                    return item;
            }

            return null;
        }

        public static bool IsEligible(GameState state, EventDefinition definition)
        {
            foreach (var choice in definition.Choices)
            {
                if (!string.IsNullOrEmpty(choice.RelationCountryId) && DiplomacyRules.Find(state, choice.RelationCountryId) == null)
                    return false;
            }

            return true;
        }

        public static double ScaledTreasury(GameState state, EventChoice choice, BalanceConfig config)
        {
            return choice.TreasuryBillions * state.Gdp / config.ReferenceGdpBillions;
        }

        public static void Apply(GameState state, EventChoice choice, BalanceConfig config)
        {
            state.Treasury += ScaledTreasury(state, choice, config);
            state.Approval = Mathf.Clamp(state.Approval + choice.Approval, 0f, MaxStat);
            state.Army = Mathf.Clamp(state.Army + choice.Army, 0f, MaxStat);
            state.Gdp *= 1d + choice.GdpPercent / Percent;

            var relation = DiplomacyRules.Find(state, choice.RelationCountryId);
            if (relation != null)
                DiplomacyRules.ChangeRelation(relation, choice.Relation);

            state.LastEventId = state.PendingEventId;
            state.PendingEventId = string.Empty;
        }
    }
}
