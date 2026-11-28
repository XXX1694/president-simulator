using System;
using System.Collections.Generic;
using PresidentSimulator.Journal;
using PresidentSimulator.Simulation;
using UnityEngine;

namespace PresidentSimulator.Laws
{
    public static class LawRules
    {
        private const float MaxStat = 100f;

        public static bool IsEnacted(GameState state, LawDefinition law) => state.EnactedLawIds.Contains(law.Id);

        public static double Cost(GameState state, LawDefinition law) => state.Gdp * law.CostShare;

        public static int MonthsUntilNext(GameState state, BalanceConfig config)
        {
            if (state.LastLawMonth == GameState.Never)
                return 0;

            return Math.Max(0, state.LastLawMonth + config.LawIntervalMonths - state.Month);
        }

        public static bool CanEnact(GameState state, LawDefinition law, BalanceConfig config)
        {
            if (state.IsOver || law == null || IsEnacted(state, law) || MonthsUntilNext(state, config) > 0)
                return false;
            if (law.CostShare > 0f && state.Treasury < Cost(state, law))
                return false;

            return state.Approval - law.ApprovalCost >= config.OustedApproval;
        }

        public static bool TryEnact(GameState state, LawDefinition law, BalanceConfig config)
        {
            if (!CanEnact(state, law, config))
                return false;

            state.Treasury -= Cost(state, law);
            state.Approval = Mathf.Clamp(state.Approval - law.ApprovalCost, 0f, MaxStat);
            state.EnactedLawIds.Add(law.Id);
            state.LastLawMonth = state.Month;
            JournalRules.Add(state, JournalKind.Law, JournalTexts.Law(law.Title));
            return true;
        }

        public static LawEffects Effects(GameState state, IReadOnlyList<LawDefinition> laws)
        {
            if (laws == null || state.EnactedLawIds.Count == 0)
                return LawEffects.None;

            var growth = 0f;
            var approval = 0f;
            var army = 0f;
            var research = 0f;
            var budget = 0f;
            foreach (var law in laws)
            {
                if (law == null || !IsEnacted(state, law))
                    continue;

                growth += law.GrowthBonus;
                approval += law.ApprovalBonus;
                army += law.ArmyBonus;
                research += law.ResearchBonus;
                budget += law.BudgetShare;
            }

            return new LawEffects(growth, approval, army, research, budget);
        }
    }
}
