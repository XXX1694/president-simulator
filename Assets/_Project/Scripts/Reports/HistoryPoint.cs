namespace PresidentSimulator.Reports
{
    public readonly struct HistoryPoint
    {
        public HistoryPoint(int month, float value)
        {
            Month = month;
            Value = value;
        }

        public int Month { get; }
        public float Value { get; }
    }
}
