using System.Collections.Generic;
using PresidentSimulator.Simulation;
using UnityEngine;

namespace PresidentSimulator.Society
{
    public static class SocietyRules
    {
        private const float Percent = 100f;
        private const float MaxStat = 100f;
        private const int SectorCount = 3;

        public static void EnsureGroups(GameState state, IReadOnlyList<SocialGroupDefinition> groups)
        {
            state.Groups ??= new List<GroupState>();
            if (groups == null)
                return;

            foreach (var group in groups)
            {
                if (group != null && Find(state, group.Id) == null)
                    state.Groups.Add(new GroupState { GroupId = group.Id });
            }
        }

        public static GroupState Find(GameState state, string groupId)
        {
            return state.Groups?.Find(item => item.GroupId == groupId);
        }

        public static float Approval(GameState state, SocialGroupDefinition group)
        {
            var entry = Find(state, group.Id);
            return Mathf.Clamp(state.Approval + (entry?.Offset ?? 0f), 0f, MaxStat);
        }

        public static GroupMood Mood(GameState state, SocialGroupDefinition group, BalanceConfig config)
        {
            var entry = Find(state, group.Id);
            if (entry == null)
                return GroupMood.Neutral;
            if (entry.Offset <= -config.GroupMoodMargin && entry.Lean <= -config.GroupStakeMargin)
                return GroupMood.Discontent;

            return entry.Offset >= config.GroupMoodMargin && entry.Lean >= config.GroupStakeMargin ? GroupMood.Support : GroupMood.Neutral;
        }

        public static SocietyLevers Levers(GameState state, BalanceConfig config, float annualGrowth)
        {
            var policy = state.Policy;
            var sector = config.DefaultSpendingRate / SectorCount;
            return new SocietyLevers(
                (policy.SocialSpending - sector) * Percent,
                (policy.TaxRate - config.DefaultTaxRate) * Percent,
                (policy.DefenseSpending - sector) * Percent,
                (policy.EconomySpending - sector) * Percent,
                (annualGrowth - config.TrendGrowth) * Percent,
                (state.Inflation - config.BaseInflation) * Percent,
                (state.Unemployment - config.NaturalUnemployment) * Percent);
        }

        public static float TargetOffset(SocialGroupDefinition group, IReadOnlyList<SocialGroupDefinition> groups, SocietyLevers levers, BalanceConfig config)
        {
            var weight = 0f;
            var mean = 0f;
            foreach (var other in groups)
            {
                if (other == null)
                    continue;

                weight += other.Share;
                mean += other.Share * other.Lean(levers);
            }

            if (weight <= 0f)
                return 0f;

            mean /= weight;
            var widest = 0f;
            foreach (var other in groups)
            {
                if (other != null)
                    widest = Mathf.Max(widest, Mathf.Abs(other.Lean(levers) - mean));
            }

            var scale = widest > config.MaxGroupOffset ? config.MaxGroupOffset / widest : 1f;
            return (group.Lean(levers) - mean) * scale;
        }

        public static void Shift(GameState state, string groupId, float delta, BalanceConfig config)
        {
            var entry = Find(state, groupId);
            if (entry != null)
                entry.Offset = Mathf.Clamp(entry.Offset + delta, -config.MaxGroupOffset, config.MaxGroupOffset);
        }

        public static void Advance(GameState state, IReadOnlyList<SocialGroupDefinition> groups, BalanceConfig config, float annualGrowth)
        {
            if (groups == null || state.Groups == null)
                return;

            var levers = Levers(state, config, annualGrowth);
            foreach (var group in groups)
            {
                var entry = group != null ? Find(state, group.Id) : null;
                if (entry == null)
                    continue;

                entry.Offset = Mathf.Lerp(entry.Offset, TargetOffset(group, groups, levers, config), config.GroupInertia);
                entry.Lean = group.Lean(levers);
            }
        }

        public static List<SocialGroupDefinition> SettleMoods(GameState state, IReadOnlyList<SocialGroupDefinition> groups, BalanceConfig config)
        {
            var changed = new List<SocialGroupDefinition>();
            if (groups == null || state.Groups == null)
                return changed;

            foreach (var group in groups)
            {
                var entry = group != null ? Find(state, group.Id) : null;
                if (entry == null)
                    continue;

                var mood = Mood(state, group, config);
                if (mood == entry.Mood)
                    continue;

                entry.Mood = mood;
                changed.Add(group);
            }

            return changed;
        }

        public static SocietyEffects Effects(GameState state, IReadOnlyList<SocialGroupDefinition> groups, BalanceConfig config)
        {
            if (groups == null || state.Groups == null || state.Groups.Count == 0)
                return SocietyEffects.None;

            var growth = 0f;
            var approval = 0f;
            var army = 0f;
            var research = 0f;
            foreach (var group in groups)
            {
                if (group == null || Find(state, group.Id) == null)
                    continue;

                var mood = Mood(state, group, config);
                if (mood == GroupMood.Neutral)
                    continue;

                var influence = mood == GroupMood.Support ? group.Support : group.Discontent;
                growth += influence.Growth;
                approval += influence.Approval;
                army += influence.Army;
                research += influence.Research;
            }

            return new SocietyEffects(growth, approval, army, research);
        }
    }
}
