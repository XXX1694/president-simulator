namespace PresidentSimulator.Diplomacy
{
    public readonly struct LeaderTemperament
    {
        public static readonly LeaderTemperament Neutral = new(1f, 1f, 0, 0);

        public LeaderTemperament(float aidGain, float pressureLoss, int tradeOffset, int securityOffset)
        {
            AidGain = aidGain;
            PressureLoss = pressureLoss;
            TradeOffset = tradeOffset;
            SecurityOffset = securityOffset;
        }

        public float AidGain { get; }
        public float PressureLoss { get; }
        public int TradeOffset { get; }
        public int SecurityOffset { get; }
    }
}
