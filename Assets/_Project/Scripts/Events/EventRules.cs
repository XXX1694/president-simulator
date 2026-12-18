using System;
using System.Collections.Generic;
using PresidentSimulator.Diplomacy;
using PresidentSimulator.Journal;
using PresidentSimulator.Military;
using PresidentSimulator.Simulation;
using PresidentSimulator.Society;
using UnityEngine;

namespace PresidentSimulator.Events
{
    public static class EventRules
    {
        private const float MaxStat = 100f;
        private const float Percent = 100f;
        private const int SeedMultiplier = 104729;
        private const int MaxLog = 24;

        public static bool IsEventMonth(GameState state, BalanceConfig config)
        {
            return !state.IsOver && state.Month > 0 && state.Month % config.EventIntervalMonths == 0;
        }

        public static EventDefinition Due(GameState state, IReadOnlyList<EventDefinition> deck, BalanceConfig config)
        {
            if (state.IsOver)
                return null;

            var scheduled = TakeScheduled(state, deck);
            if (scheduled != null)
                return scheduled;

            return IsEventMonth(state, config) ? Pick(state, deck, config) : null;
        }

        public static EventDefinition Pick(GameState state, IReadOnlyList<EventDefinition> deck, BalanceConfig config)
        {
            if (state.ForecastEventMonth == state.Month)
            {
                var foreseen = Find(deck, state.ForecastEventId);
                if (foreseen != null)
                    return foreseen;
            }

            return PickAt(state, deck, state.Month, state.LastEventId, config);
        }

        public static int NextEventMonth(GameState state, BalanceConfig config)
        {
            var interval = config.EventIntervalMonths;
            var regular = (state.Month / interval + 1) * interval;
            var next = regular < config.TermLengthMonths ? regular : GameState.Never;
            var scheduled = NextScheduled(state);
            if (scheduled == null)
                return next;

            var due = Math.Max(scheduled.Month, state.Month + 1);
            return due < config.TermLengthMonths && (next == GameState.Never || due <= next) ? due : next;
        }

        public static EventDefinition Upcoming(GameState state, IReadOnlyList<EventDefinition> deck, BalanceConfig config)
        {
            var month = NextEventMonth(state, config);
            if (state.IsOver || month == GameState.Never)
                return null;

            var scheduled = NextScheduled(state);
            if (scheduled != null && Math.Max(scheduled.Month, state.Month + 1) == month)
                return Find(deck, scheduled.EventId);

            var previous = string.IsNullOrEmpty(state.PendingEventId) ? state.LastEventId : state.PendingEventId;
            return PickAt(state, deck, month, previous, config);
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

        public static bool ClearUnknownPending(GameState state, IReadOnlyList<EventDefinition> deck)
        {
            if (string.IsNullOrEmpty(state.PendingEventId) || Find(deck, state.PendingEventId) != null)
                return false;

            state.PendingEventId = string.Empty;
            return true;
        }

        public static bool IsEligible(GameState state, EventDefinition definition) => IsEligibleAt(state, definition, state.Month);

        public static bool IsTriggerMet(GameState state, EventDefinition definition) => definition.Trigger switch
        {
            EventTrigger.None => true,
            EventTrigger.GroupDiscontent => SocietyRules.Find(state, definition.TriggerGroupId)?.Mood == GroupMood.Discontent,
            EventTrigger.GroupSupport => SocietyRules.Find(state, definition.TriggerGroupId)?.Mood == GroupMood.Support,
            EventTrigger.InflationAbove => state.Inflation > definition.TriggerThreshold,
            EventTrigger.UnemploymentAbove => state.Unemployment > definition.TriggerThreshold,
            EventTrigger.DebtAbove => state.DebtRatio > definition.TriggerThreshold,
            EventTrigger.MarketBoom => state.MarketIndex > definition.TriggerThreshold,
            EventTrigger.MarketSlump => state.MarketIndex < -definition.TriggerThreshold,
            _ => false
        };

        public static bool HasCrisisBonus(GameState state) => state.CrisisArmyBonus > 0f && state.Month <= state.CrisisBonusUntilMonth;

        public static float CounterIntelBonus(GameState state) => HasCrisisBonus(state) ? state.CrisisArmyBonus : 0f;

        public static float CheckStrength(GameState state, EventChoice choice, BalanceConfig config)
        {
            return new ArmyRules(config).CrisisStrength(state, choice.RelationCountryId, CounterIntelBonus(state));
        }

        public static bool Passes(GameState state, EventChoice choice, BalanceConfig config)
        {
            return !choice.NeedsArmy || CheckStrength(state, choice, config) >= choice.RequiredArmy;
        }

        public static EventEffect Outcome(GameState state, EventChoice choice, BalanceConfig config)
        {
            var effect = Passes(state, choice, config) ? choice.Success : choice.Failure;
            var treasury = effect.TreasuryBillions * state.Gdp / config.ReferenceGdpBillions;
            return new EventEffect(treasury, effect.Approval, effect.Army, effect.GdpPercent, effect.Relation, effect.GroupShift, effect.InflationPoints, effect.UnemploymentPoints);
        }

        public static void Resolve(GameState state, EventDefinition definition, EventChoice choice, BalanceConfig config)
        {
            JournalRules.Add(state, JournalKind.Event, JournalTexts.Event(definition.Title, choice.Label));
            Remember(state, definition);
            Apply(state, choice, config);
        }

        public static void Apply(GameState state, EventChoice choice, BalanceConfig config)
        {
            var effect = Outcome(state, choice, config);
            state.Treasury += effect.TreasuryBillions;
            state.Approval = Mathf.Clamp(state.Approval + effect.Approval, 0f, MaxStat);
            state.Army = Mathf.Clamp(state.Army + effect.Army, 0f, MaxStat);
            state.Gdp *= 1d + effect.GdpPercent / Percent;
            if (effect.InflationPoints != 0f)
                state.Inflation = Mathf.Clamp(state.Inflation + effect.InflationPoints / Percent, config.MinInflation, config.MaxInflation);
            if (effect.UnemploymentPoints != 0f)
                state.Unemployment = Mathf.Clamp(state.Unemployment + effect.UnemploymentPoints / Percent, config.MinUnemployment, config.MaxUnemployment);
            if (effect.GroupShift != 0f)
                SocietyRules.Shift(state, choice.GroupId, effect.GroupShift, config);

            var relation = DiplomacyRules.Find(state, choice.RelationCountryId);
            if (relation != null)
                DiplomacyRules.ChangeRelation(relation, effect.Relation);

            Schedule(state, choice, config);
            state.LastEventId = state.PendingEventId;
            state.PendingEventId = string.Empty;
        }

        public static int FollowUpMonth(int month, int delay, BalanceConfig config)
        {
            var target = month + delay;
            return target % config.EventIntervalMonths == 0 ? target + 1 : target;
        }

        private static void Schedule(GameState state, EventChoice choice, BalanceConfig config)
        {
            if (choice.FollowUp == null)
                return;

            state.Scheduled ??= new List<ScheduledEvent>();
            state.Scheduled.Add(new ScheduledEvent { EventId = choice.FollowUp.Id, Month = FollowUpMonth(state.Month, choice.FollowUpMonths, config) });
        }

        private static void Remember(GameState state, EventDefinition definition)
        {
            state.EventLog ??= new List<ScheduledEvent>();
            state.EventLog.Add(new ScheduledEvent { EventId = definition.Id, Month = state.Month });
            if (state.EventLog.Count > MaxLog)
                state.EventLog.RemoveRange(0, state.EventLog.Count - MaxLog);
        }

        private static ScheduledEvent NextScheduled(GameState state)
        {
            ScheduledEvent next = null;
            if (state.Scheduled == null)
                return null;

            foreach (var item in state.Scheduled)
            {
                if (next == null || item.Month < next.Month)
                    next = item;
            }

            return next;
        }

        private static EventDefinition TakeScheduled(GameState state, IReadOnlyList<EventDefinition> deck)
        {
            var next = NextScheduled(state);
            if (next == null || next.Month > state.Month)
                return null;

            state.Scheduled.Remove(next);
            return Find(deck, next.EventId);
        }

        private static EventDefinition PickAt(GameState state, IReadOnlyList<EventDefinition> deck, int month, string previousId, BalanceConfig config)
        {
            if (deck == null || deck.Count == 0)
                return null;

            var triggered = new List<EventDefinition>();
            var regular = new List<EventDefinition>();
            foreach (var item in deck)
            {
                if (item == null || item.IsFollowUpOnly || item.Id == previousId || !IsEligibleAt(state, item, month))
                    continue;

                if (item.Trigger == EventTrigger.None)
                    regular.Add(item);
                else if (IsTriggerMet(state, item) && !IsOnCooldown(state, item, month, config))
                    triggered.Add(item);
            }

            var random = new System.Random(unchecked(state.Seed * SeedMultiplier + month));
            var urgent = triggered.Count > 0 && (regular.Count == 0 || random.NextDouble() < config.TriggeredEventShare);
            var pool = urgent ? triggered : regular;
            return pool.Count == 0 ? null : pool[random.Next(pool.Count)];
        }

        private static bool IsOnCooldown(GameState state, EventDefinition definition, int month, BalanceConfig config)
        {
            if (state.EventLog == null)
                return false;

            foreach (var entry in state.EventLog)
            {
                if (entry.EventId == definition.Id && month - entry.Month < config.TriggeredEventCooldownMonths)
                    return true;
            }

            return false;
        }

        private static bool IsEligibleAt(GameState state, EventDefinition definition, int month)
        {
            if (month < definition.MinMonth || !IsForPlayer(state, definition))
                return false;

            foreach (var choice in definition.Choices)
            {
                if (!string.IsNullOrEmpty(choice.RelationCountryId) && DiplomacyRules.Find(state, choice.RelationCountryId) == null)
                    return false;
            }

            return true;
        }

        private static bool IsForPlayer(GameState state, EventDefinition definition)
        {
            if (definition.PlayerCountryIds.Count == 0)
                return true;

            foreach (var id in definition.PlayerCountryIds)
            {
                if (id == state.CountryId)
                    return true;
            }

            return false;
        }
    }
}
