using System.Collections.Generic;
using PresidentSimulator.Simulation;
using UnityEngine;

namespace PresidentSimulator.Reports
{
    public static class HistoryRules
    {
        public const int MonthsPerYear = 12;

        private const float Percent = 100f;
        private const float MaxApproval = 100f;
        private const float Headroom = 0.06f;
        private const float NearestReach = 0.5f;
        private const int TargetTicks = 5;

        public static HistorySeries Build(IReadOnlyList<MonthRecord> history, HistoryMetric metric, BalanceConfig config)
        {
            var points = new List<HistoryPoint>();
            if (history != null)
            {
                foreach (var record in history)
                {
                    if (record != null)
                        points.Add(new HistoryPoint(record.Month, Value(record, metric)));
                }
            }

            var thresholds = Thresholds(metric, config);
            var lastMonth = points.Count > 0 ? points[^1].Month : 0;
            var months = Mathf.Max(config.TermLengthMonths, lastMonth);
            return new HistorySeries(metric, points, thresholds, MarksZero(metric), months, Scale(points, thresholds, metric));
        }

        public static float Value(MonthRecord record, HistoryMetric metric) => metric switch
        {
            HistoryMetric.Approval => record.Approval,
            HistoryMetric.Inflation => record.Inflation * Percent,
            HistoryMetric.Unemployment => record.Unemployment * Percent,
            HistoryMetric.Treasury => (float)record.Treasury,
            HistoryMetric.Growth => record.Growth * Percent,
            _ => 0f
        };

        public static IReadOnlyList<HistoryThreshold> Thresholds(HistoryMetric metric, BalanceConfig config) => metric switch
        {
            HistoryMetric.Approval => new[]
            {
                new HistoryThreshold(HistoryThresholdKind.Reelection, config.ReelectionApproval, IndicatorLevel.Attention),
                new HistoryThreshold(HistoryThresholdKind.Ousted, config.OustedApproval, IndicatorLevel.Danger)
            },
            HistoryMetric.Inflation => new[]
            {
                new HistoryThreshold(HistoryThresholdKind.ToleratedInflation, config.ToleratedInflation * Percent, IndicatorLevel.Attention),
                new HistoryThreshold(HistoryThresholdKind.HighInflation, config.HighInflation * Percent, IndicatorLevel.Danger)
            },
            HistoryMetric.Unemployment => new[]
            {
                new HistoryThreshold(HistoryThresholdKind.ToleratedUnemployment, config.ToleratedUnemployment * Percent, IndicatorLevel.Attention)
            },
            _ => System.Array.Empty<HistoryThreshold>()
        };

        public static bool MarksZero(HistoryMetric metric) => metric is HistoryMetric.Treasury or HistoryMetric.Growth;

        public static ChartScale Scale(IReadOnlyList<HistoryPoint> points, IReadOnlyList<HistoryThreshold> thresholds, HistoryMetric metric)
        {
            var low = float.MaxValue;
            var high = float.MinValue;
            foreach (var point in points)
            {
                low = Mathf.Min(low, point.Value);
                high = Mathf.Max(high, point.Value);
            }

            if (points.Count > 0)
            {
                var padding = (high - low) * Headroom;
                low -= padding;
                high += padding;
            }

            foreach (var threshold in thresholds)
            {
                low = Mathf.Min(low, threshold.Value);
                high = Mathf.Max(high, threshold.Value);
            }

            if (metric != HistoryMetric.Approval)
            {
                low = Mathf.Min(low, 0f);
                high = Mathf.Max(high, 0f);
            }

            if (metric is HistoryMetric.Approval or HistoryMetric.Inflation or HistoryMetric.Unemployment)
                low = Mathf.Max(low, 0f);
            if (metric == HistoryMetric.Approval)
                high = Mathf.Min(high, MaxApproval);

            return ChartScale.Fit(low, high, TargetTicks);
        }

        public static int Nearest(IReadOnlyList<HistoryPoint> points, float month)
        {
            var best = -1;
            var distance = float.MaxValue;
            for (var i = 0; i < points.Count; i++)
            {
                var current = Mathf.Abs(points[i].Month - month);
                if (current >= distance)
                    continue;

                best = i;
                distance = current;
            }

            return distance <= NearestReach ? best : -1;
        }

        public static List<int> YearMarks(int months)
        {
            var marks = new List<int>();
            for (var month = 0; month <= months; month += MonthsPerYear)
                marks.Add(month);
            return marks;
        }

        public static float Lowest(IReadOnlyList<HistoryPoint> points)
        {
            var lowest = float.MaxValue;
            foreach (var point in points)
                lowest = Mathf.Min(lowest, point.Value);
            return lowest;
        }

        public static float Highest(IReadOnlyList<HistoryPoint> points)
        {
            var highest = float.MinValue;
            foreach (var point in points)
                highest = Mathf.Max(highest, point.Value);
            return highest;
        }
    }
}
