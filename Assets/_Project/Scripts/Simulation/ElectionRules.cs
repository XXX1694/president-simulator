using UnityEngine;

namespace PresidentSimulator.Simulation
{
    public static class ElectionRules
    {
        private const float MaxStat = 100f;

        public static float TermAverage(GameState state)
        {
            if (state.History == null || state.History.Count == 0)
                return state.Approval;

            var sum = 0f;
            foreach (var record in state.History)
                sum += record.Approval;
            return sum / state.History.Count;
        }

        public static float Score(GameState state, BalanceConfig config)
        {
            return Mathf.Clamp(Mathf.Lerp(state.Approval, TermAverage(state), config.ElectionMemoryWeight), 0f, MaxStat);
        }

        public static float Result(GameState state, BalanceConfig config, float promiseEffect)
        {
            return Mathf.Clamp(Score(state, config) + promiseEffect, 0f, MaxStat);
        }
    }
}
