using PresidentSimulator.Simulation;
using UnityEngine;

namespace PresidentSimulator.Economy
{
    public static class MarketRules
    {
        private const int SeedMultiplier = 48611;
        private const float FullTurn = Mathf.PI * 2f;

        public static float Index(int seed, int month, BalanceConfig config)
        {
            var random = new System.Random(unchecked(seed * SeedMultiplier));
            var period = Mathf.Lerp(config.MarketMinPeriodMonths, config.MarketMaxPeriodMonths, (float)random.NextDouble());
            var phase = (float)random.NextDouble() * period;
            return Mathf.Sin(FullTurn * (month + phase) / period);
        }

        public static void Refresh(GameState state, BalanceConfig config)
        {
            state.MarketIndex = Index(state.Seed, state.Month, config);
        }

        public static MarketPhase Phase(GameState state, BalanceConfig config)
        {
            if (state.MarketIndex > config.MarketPhaseThreshold)
                return MarketPhase.Boom;

            return state.MarketIndex < -config.MarketPhaseThreshold ? MarketPhase.Slump : MarketPhase.Calm;
        }

        public static bool IsRising(GameState state, BalanceConfig config)
        {
            return Index(state.Seed, state.Month + 1, config) > Index(state.Seed, state.Month, config);
        }

        public static float Boom(GameState state) => Mathf.Max(0f, state.MarketIndex);

        public static float Slump(GameState state) => Mathf.Max(0f, -state.MarketIndex);

        public static float Growth(GameState state, BalanceConfig config)
        {
            return config.MarketGrowthSwing * DifficultyRules.PressureMultiplier(state.Difficulty, config) * state.MarketIndex;
        }

        public static float Revenue(GameState state) => state.ResourceShare * state.MarketIndex;
    }
}
