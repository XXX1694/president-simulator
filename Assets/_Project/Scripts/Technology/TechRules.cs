using System.Collections.Generic;
using PresidentSimulator.Simulation;
using UnityEngine;

namespace PresidentSimulator.Technology
{
    public static class TechRules
    {
        private const float Percent = 100f;

        public static bool IsResearched(GameState state, TechDefinition tech) => state.ResearchedTechIds.Contains(tech.Id);

        public static bool IsAvailable(GameState state, TechDefinition tech)
        {
            if (IsResearched(state, tech))
                return false;

            return tech.Prerequisite == null || IsResearched(state, tech.Prerequisite);
        }

        public static bool IsActive(GameState state, TechDefinition tech) => state.ActiveTechId == tech.Id;

        public static float Points(GameState state, TechDefinition tech)
        {
            var entry = state.TechProgress.Find(item => item.TechId == tech.Id);
            return entry?.Points ?? 0f;
        }

        public static bool IsStarted(GameState state, TechDefinition tech) => state.TechProgress.Exists(item => item.TechId == tech.Id);

        public static double Cost(GameState state, TechDefinition tech, BalanceConfig config)
        {
            return IsStarted(state, tech) ? 0d : state.Gdp * config.ResearchCostPerPoint * tech.Cost;
        }

        public static bool CanSelect(GameState state, TechDefinition tech, BalanceConfig config)
        {
            if (state.IsOver || !IsAvailable(state, tech) || IsActive(state, tech))
                return false;

            return IsStarted(state, tech) || state.Treasury >= Cost(state, tech, config);
        }

        public static bool TrySelect(GameState state, TechDefinition tech, BalanceConfig config)
        {
            if (!CanSelect(state, tech, config))
                return false;

            state.Treasury -= Cost(state, tech, config);
            if (!IsStarted(state, tech))
                state.TechProgress.Add(new TechProgress { TechId = tech.Id });
            state.ActiveTechId = tech.Id;
            return true;
        }

        public static float MonthlyPoints(Policy policy, TechBranch branch, BalanceConfig config)
        {
            var spending = branch switch
            {
                TechBranch.Economy => policy.EconomySpending,
                TechBranch.Society => policy.SocialSpending,
                _ => policy.DefenseSpending,
            };
            return config.ResearchBasePoints + config.ResearchPointsPerSpendingPoint * spending * Percent;
        }

        public static TechDefinition Advance(GameState state, IReadOnlyList<TechDefinition> techs, BalanceConfig config, float bonusPoints = 0f)
        {
            var active = Find(techs, state.ActiveTechId);
            if (active == null || !IsAvailable(state, active))
                return null;

            var entry = state.TechProgress.Find(item => item.TechId == active.Id);
            if (entry == null)
            {
                entry = new TechProgress { TechId = active.Id };
                state.TechProgress.Add(entry);
            }

            entry.Points += Mathf.Max(0f, MonthlyPoints(state.Policy, active.Branch, config) + bonusPoints);
            if (entry.Points < active.Cost)
                return null;

            state.TechProgress.Remove(entry);
            state.ResearchedTechIds.Add(active.Id);
            state.ActiveTechId = string.Empty;
            return active;
        }

        public static TechEffects Effects(GameState state, IReadOnlyList<TechDefinition> techs)
        {
            if (techs == null || state.ResearchedTechIds.Count == 0)
                return TechEffects.None;

            var growth = 0f;
            var army = 0f;
            var approval = 0f;
            var interest = 1f;
            foreach (var tech in techs)
            {
                if (tech == null || !IsResearched(state, tech))
                    continue;

                growth += tech.GrowthBonus;
                army += tech.ArmyBonus;
                approval += tech.ApprovalBonus;
                interest *= 1f - tech.InterestReduction;
            }

            return new TechEffects(growth, army, approval, Mathf.Max(0f, interest));
        }

        public static TechDefinition Find(IReadOnlyList<TechDefinition> techs, string id)
        {
            if (techs == null || string.IsNullOrEmpty(id))
                return null;

            foreach (var tech in techs)
            {
                if (tech != null && tech.Id == id)
                    return tech;
            }

            return null;
        }
    }
}
