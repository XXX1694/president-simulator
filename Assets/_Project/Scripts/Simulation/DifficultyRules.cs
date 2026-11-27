namespace PresidentSimulator.Simulation
{
    public static class DifficultyRules
    {
        public static float ApprovalOffset(Difficulty difficulty, BalanceConfig config) => difficulty switch
        {
            Difficulty.Easy => config.EasyApprovalBonus,
            Difficulty.Hard => -config.HardApprovalPenalty,
            _ => 0f
        };

        public static float PressureMultiplier(Difficulty difficulty, BalanceConfig config) => difficulty switch
        {
            Difficulty.Easy => config.EasyPressureMultiplier,
            Difficulty.Hard => config.HardPressureMultiplier,
            _ => 1f
        };
    }
}
