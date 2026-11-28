using UnityEngine;

namespace PresidentSimulator.Simulation
{
    public static class ElectionRules
    {
        private const float MaxStat = 100f;

        public static float TermAverage(GameState state) => Average(state, int.MaxValue);

        public static float RecentAverage(GameState state, BalanceConfig config) => Average(state, config.ElectionRecentMonths);

        public static float Score(GameState state, BalanceConfig config)
        {
            return Mathf.Clamp(Mathf.Lerp(RecentAverage(state, config), TermAverage(state), config.ElectionMemoryWeight), 0f, MaxStat);
        }

        public static float Forecast(GameState state, BalanceConfig config, float outlook)
        {
            return Mathf.Clamp(Mathf.Lerp(Score(state, config), outlook, config.ElectionOutlookWeight), 0f, MaxStat);
        }

        public static float Result(GameState state, BalanceConfig config, float outlook, float promiseEffect)
        {
            return Mathf.Clamp(Forecast(state, config, outlook) + promiseEffect, 0f, MaxStat);
        }

        private static float Average(GameState state, int months)
        {
            if (state.History == null || state.History.Count == 0)
                return state.Approval;

            var first = Mathf.Max(0, state.History.Count - months);
            var sum = 0f;
            for (var i = first; i < state.History.Count; i++)
                sum += state.History[i].Approval;
            return sum / (state.History.Count - first);
        }
    }
}
