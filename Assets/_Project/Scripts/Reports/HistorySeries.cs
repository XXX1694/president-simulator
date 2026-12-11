using System.Collections.Generic;

namespace PresidentSimulator.Reports
{
    public sealed class HistorySeries
    {
        public HistorySeries(HistoryMetric metric, IReadOnlyList<HistoryPoint> points, IReadOnlyList<HistoryThreshold> thresholds, bool marksZero, int months, ChartScale scale)
        {
            Metric = metric;
            Points = points;
            Thresholds = thresholds;
            MarksZero = marksZero;
            Months = months;
            Scale = scale;
        }

        public HistoryMetric Metric { get; }
        public IReadOnlyList<HistoryPoint> Points { get; }
        public IReadOnlyList<HistoryThreshold> Thresholds { get; }
        public bool MarksZero { get; }
        public int Months { get; }
        public ChartScale Scale { get; }
        public bool IsEmpty => Points.Count == 0;

        public float X(float month) => Months > 0 ? month / Months : 0f;

        public float Y(float value) => Scale.Normalize(value);

        public float MonthAt(float x) => x * Months;
    }
}
