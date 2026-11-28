using System.Collections.Generic;
using PresidentSimulator.Diplomacy;
using PresidentSimulator.Journal;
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
            return PickAt(state, deck, state.Month, state.LastEventId);
        }

        public static int NextEventMonth(GameState state, BalanceConfig config)
        {
            var interval = config.EventIntervalMonths;
            var next = (state.Month / interval + 1) * interval;
            return next < config.TermLengthMonths ? next : GameState.Never;
        }

        public static EventDefinition Upcoming(GameState state, IReadOnlyList<EventDefinition> deck, BalanceConfig config)
        {
            var month = NextEventMonth(state, config);
            if (state.IsOver || month == GameState.Never)
                return null;

            var previous = string.IsNullOrEmpty(state.PendingEventId) ? state.LastEventId : state.PendingEventId;
            return PickAt(state, deck, month, previous);
        }

        private static EventDefinition PickAt(GameState state, IReadOnlyList<EventDefinition> deck, int month, string previousId)
        {
            if (deck == null || deck.Count == 0)
                return null;

            var eligible = new List<EventDefinition>();
            foreach (var item in deck)
            {
                if (item != null && item.Id != previousId && IsEligibleAt(state, item, month))
                    eligible.Add(item);
            }

            if (eligible.Count == 0)
                return null;

            var random = new System.Random(unchecked(state.Seed * SeedMultiplier + month));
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

        public static bool IsEligible(GameState state, EventDefinition definition) => IsEligibleAt(state, definition, state.Month);

        private static bool IsEligibleAt(GameState state, EventDefinition definition, int month)
        {
            if (month < definition.MinMonth)
                return false;

            foreach (var choice in definition.Choices)
            {
                if (!string.IsNullOrEmpty(choice.RelationCountryId) && DiplomacyRules.Find(state, choice.RelationCountryId) == null)
                    return false;
            }

            return true;
        }

        public static bool ClearUnknownPending(GameState state, IReadOnlyList<EventDefinition> deck)
        {
            if (string.IsNullOrEmpty(state.PendingEventId) || Find(deck, state.PendingEventId) != null)
                return false;

            state.PendingEventId = string.Empty;
            return true;
        }

        public static bool HasCrisisBonus(GameState state) => state.CrisisArmyBonus > 0f && state.Month <= state.CrisisBonusUntilMonth;

        public static float CheckStrength(GameState state) => state.Army + (HasCrisisBonus(state) ? state.CrisisArmyBonus : 0f);

        public static bool Passes(GameState state, EventChoice choice) => !choice.NeedsArmy || CheckStrength(state) >= choice.RequiredArmy;

        public static EventEffect Outcome(GameState state, EventChoice choice, BalanceConfig config)
        {
            var effect = Passes(state, choice) ? choice.Success : choice.Failure;
            var treasury = effect.TreasuryBillions * state.Gdp / config.ReferenceGdpBillions;
            return new EventEffect(treasury, effect.Approval, effect.Army, effect.GdpPercent, effect.Relation);
        }

        public static void Resolve(GameState state, EventDefinition definition, EventChoice choice, BalanceConfig config)
        {
            JournalRules.Add(state, JournalKind.Event, JournalTexts.Event(definition.Title, choice.Label));
            Apply(state, choice, config);
        }

        public static void Apply(GameState state, EventChoice choice, BalanceConfig config)
        {
            var effect = Outcome(state, choice, config);
            state.Treasury += effect.TreasuryBillions;
            state.Approval = Mathf.Clamp(state.Approval + effect.Approval, 0f, MaxStat);
            state.Army = Mathf.Clamp(state.Army + effect.Army, 0f, MaxStat);
            state.Gdp *= 1d + effect.GdpPercent / Percent;

            var relation = DiplomacyRules.Find(state, choice.RelationCountryId);
            if (relation != null)
                DiplomacyRules.ChangeRelation(relation, effect.Relation);

            state.LastEventId = state.PendingEventId;
            state.PendingEventId = string.Empty;
        }
    }
}
