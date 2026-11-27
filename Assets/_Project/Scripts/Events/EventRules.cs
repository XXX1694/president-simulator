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

            var random = new System.Random(unchecked(state.Seed * SeedMultiplier + state.Month));
            return deck[random.Next(deck.Count)];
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

        public static void Apply(GameState state, EventChoice choice)
        {
            state.Treasury += choice.TreasuryBillions;
            state.Approval = Mathf.Clamp(state.Approval + choice.Approval, 0f, MaxStat);
            state.Army = Mathf.Clamp(state.Army + choice.Army, 0f, MaxStat);
            state.Gdp *= 1d + choice.GdpPercent / Percent;

            var relation = DiplomacyRules.Find(state, choice.RelationCountryId);
            if (relation != null)
                DiplomacyRules.ChangeRelation(relation, choice.Relation);

            state.PendingEventId = string.Empty;
        }
    }
}
