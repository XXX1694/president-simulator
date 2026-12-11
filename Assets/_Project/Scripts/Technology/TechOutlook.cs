using System.Collections.Generic;
using PresidentSimulator.Simulation;
using UnityEngine;

namespace PresidentSimulator.Technology
{
    public static class TechOutlook
    {
        public const int NoProgress = -1;
        private const float RoundingSlack = 1e-4f;

        public static TechNodeState State(GameState state, TechDefinition tech)
        {
            if (TechRules.IsResearched(state, tech))
                return TechNodeState.Researched;
            if (!TechRules.IsAvailable(state, tech))
                return TechNodeState.Locked;
            if (TechRules.IsActive(state, tech))
                return TechNodeState.Active;

            return TechRules.IsStarted(state, tech) ? TechNodeState.Paused : TechNodeState.Available;
        }

        public static float Fraction(GameState state, TechDefinition tech)
        {
            if (TechRules.IsResearched(state, tech))
                return 1f;

            return Mathf.Clamp01(TechRules.Points(state, tech) / tech.Cost);
        }

        public static float MonthlyPoints(GameState state, TechBranch branch, BalanceConfig config, float bonusPoints)
        {
            return Mathf.Max(0f, TechRules.MonthlyPoints(state.Policy, branch, config) + bonusPoints);
        }

        public static int MonthsLeft(float points, float cost, float monthlyPoints)
        {
            if (points >= cost)
                return 0;
            if (monthlyPoints <= 0f)
                return NoProgress;

            return Mathf.Max(1, Mathf.CeilToInt((cost - points) / monthlyPoints - RoundingSlack));
        }

        public static int MonthsLeft(GameState state, TechDefinition tech, BalanceConfig config, float bonusPoints)
        {
            if (TechRules.IsResearched(state, tech))
                return 0;

            return MonthsLeft(TechRules.Points(state, tech), tech.Cost, MonthlyPoints(state, tech.Branch, config, bonusPoints));
        }

        public static BranchProgress Progress(GameState state, IReadOnlyList<TechDefinition> techs, TechBranch branch)
        {
            var researched = 0;
            var total = 0;
            foreach (var tech in techs)
            {
                if (tech == null || tech.Branch != branch)
                    continue;

                total++;
                if (TechRules.IsResearched(state, tech))
                    researched++;
            }

            return new BranchProgress(researched, total);
        }

        public static BranchFocus Focus(GameState state, IReadOnlyList<TechDefinition> techs, TechBranch branch, BalanceConfig config, float bonusPoints)
        {
            var progress = Progress(state, techs, branch);
            var active = TechRules.Find(techs, state.ActiveTechId);
            if (active != null && active.Branch == branch && TechRules.IsAvailable(state, active))
                return new BranchFocus(BranchFocusKind.Active, active, Fraction(state, active), MonthsLeft(state, active, config, bonusPoints), progress);

            var paused = MostAdvancedPaused(state, techs, branch);
            if (paused != null)
                return new BranchFocus(BranchFocusKind.Paused, paused, Fraction(state, paused), NoProgress, progress);

            var kind = progress.IsComplete ? BranchFocusKind.Complete : BranchFocusKind.Idle;
            return new BranchFocus(kind, null, progress.IsComplete ? 1f : 0f, NoProgress, progress);
        }

        public static bool HasActive(GameState state, IReadOnlyList<TechDefinition> techs)
        {
            var active = TechRules.Find(techs, state.ActiveTechId);
            return active != null && TechRules.IsAvailable(state, active);
        }

        private static TechDefinition MostAdvancedPaused(GameState state, IReadOnlyList<TechDefinition> techs, TechBranch branch)
        {
            TechDefinition best = null;
            var bestFraction = -1f;
            foreach (var tech in techs)
            {
                if (tech == null || tech.Branch != branch || State(state, tech) != TechNodeState.Paused)
                    continue;

                var fraction = Fraction(state, tech);
                if (fraction <= bestFraction)
                    continue;

                best = tech;
                bestFraction = fraction;
            }

            return best;
        }
    }
}
