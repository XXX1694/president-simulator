using PresidentSimulator.Simulation;

namespace PresidentSimulator.Reports
{
    public readonly struct HistoryThreshold
    {
        public HistoryThreshold(HistoryThresholdKind kind, float value, IndicatorLevel level)
        {
            Kind = kind;
            Value = value;
            Level = level;
        }

        public HistoryThresholdKind Kind { get; }
        public float Value { get; }
        public IndicatorLevel Level { get; }
    }
}
