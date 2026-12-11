using System.Collections.Generic;
using NUnit.Framework;
using PresidentSimulator.Reports;
using PresidentSimulator.Simulation;
using UnityEngine;

namespace PresidentSimulator.Tests
{
    public sealed class HistoryRulesTests
    {
        private BalanceConfig _config;

        [SetUp]
        public void SetUp() => _config = ScriptableObject.CreateInstance<BalanceConfig>();

        [TearDown]
        public void TearDown() => Object.DestroyImmediate(_config);

        [Test]
        public void Build_TakesEveryRecordInOrder_InDisplayUnits()
        {
            var history = new List<MonthRecord>
            {
                new() { Month = 1, Approval = 48f, Inflation = 0.052f, Unemployment = 0.061f, Treasury = 12.5d, Growth = 0.031f },
                new() { Month = 2, Approval = 49.5f, Inflation = 0.058f, Unemployment = 0.064f, Treasury = -3.25d, Growth = -0.012f }
            };

            Assert.That(Values(HistoryRules.Build(history, HistoryMetric.Approval, _config)), Is.EqualTo(new[] { 48f, 49.5f }).Within(1e-4f));
            Assert.That(Values(HistoryRules.Build(history, HistoryMetric.Inflation, _config)), Is.EqualTo(new[] { 5.2f, 5.8f }).Within(1e-4f));
            Assert.That(Values(HistoryRules.Build(history, HistoryMetric.Unemployment, _config)), Is.EqualTo(new[] { 6.1f, 6.4f }).Within(1e-4f));
            Assert.That(Values(HistoryRules.Build(history, HistoryMetric.Treasury, _config)), Is.EqualTo(new[] { 12.5f, -3.25f }).Within(1e-4f));
            Assert.That(Values(HistoryRules.Build(history, HistoryMetric.Growth, _config)), Is.EqualTo(new[] { 3.1f, -1.2f }).Within(1e-4f));
            var series = HistoryRules.Build(history, HistoryMetric.Approval, _config);
            Assert.That(series.Points[1].Month, Is.EqualTo(2));
            Assert.That(series.Months, Is.EqualTo(_config.TermLengthMonths));
        }

        [Test]
        public void Build_WithoutHistory_IsEmpty_ButKeepsThresholdsOnTheScale()
        {
            var series = HistoryRules.Build(new List<MonthRecord>(), HistoryMetric.Approval, _config);

            Assert.That(series.IsEmpty, Is.True);
            Assert.That(series.Scale.Min, Is.LessThanOrEqualTo(_config.OustedApproval));
            Assert.That(series.Scale.Max, Is.GreaterThanOrEqualTo(_config.ReelectionApproval));
            Assert.That(HistoryRules.Build(null, HistoryMetric.Treasury, _config).IsEmpty, Is.True);
        }

        [Test]
        public void Thresholds_ComeFromBalance()
        {
            var approval = HistoryRules.Thresholds(HistoryMetric.Approval, _config);
            Assert.That(approval[0].Value, Is.EqualTo(_config.ReelectionApproval));
            Assert.That(approval[0].Level, Is.EqualTo(IndicatorLevel.Attention));
            Assert.That(approval[1].Value, Is.EqualTo(_config.OustedApproval));
            Assert.That(approval[1].Level, Is.EqualTo(IndicatorLevel.Danger));

            var inflation = HistoryRules.Thresholds(HistoryMetric.Inflation, _config);
            Assert.That(inflation[0].Value, Is.EqualTo(_config.ToleratedInflation * 100f).Within(1e-4f));
            Assert.That(inflation[1].Value, Is.EqualTo(_config.HighInflation * 100f).Within(1e-4f));
            Assert.That(inflation[1].Level, Is.EqualTo(IndicatorLevel.Danger));

            var unemployment = HistoryRules.Thresholds(HistoryMetric.Unemployment, _config);
            Assert.That(unemployment.Count, Is.EqualTo(1));
            Assert.That(unemployment[0].Value, Is.EqualTo(_config.ToleratedUnemployment * 100f).Within(1e-4f));

            Assert.That(HistoryRules.Thresholds(HistoryMetric.Treasury, _config), Is.Empty);
            Assert.That(HistoryRules.MarksZero(HistoryMetric.Treasury), Is.True);
            Assert.That(HistoryRules.MarksZero(HistoryMetric.Growth), Is.True);
            Assert.That(HistoryRules.MarksZero(HistoryMetric.Approval), Is.False);
        }

        [Test]
        public void Scale_CoversDataThresholdsAndZero_WithNiceTicks()
        {
            var inflation = HistoryRules.Scale(Points(4.2f, 5.1f, 4.8f), HistoryRules.Thresholds(HistoryMetric.Inflation, _config), HistoryMetric.Inflation);
            Assert.That(inflation.Min, Is.EqualTo(0f));
            Assert.That(inflation.Max, Is.GreaterThanOrEqualTo(_config.HighInflation * 100f));

            var treasury = HistoryRules.Scale(Points(-18f, 4f, 30f), new List<HistoryThreshold>(), HistoryMetric.Treasury);
            Assert.That(treasury.Min, Is.LessThan(-18f));
            Assert.That(treasury.Max, Is.GreaterThan(30f));
            AssertTicksAreMultiples(treasury);

            var positive = HistoryRules.Scale(Points(20f, 25f), new List<HistoryThreshold>(), HistoryMetric.Treasury);
            Assert.That(positive.Min, Is.EqualTo(0f));
        }

        [Test]
        public void Scale_KeepsApprovalWithinZeroAndHundred()
        {
            var high = HistoryRules.Scale(Points(96f, 99.5f), HistoryRules.Thresholds(HistoryMetric.Approval, _config), HistoryMetric.Approval);
            Assert.That(high.Max, Is.EqualTo(100f));
            Assert.That(high.Min, Is.LessThanOrEqualTo(_config.OustedApproval));

            var low = HistoryRules.Scale(Points(0.5f, 3f), HistoryRules.Thresholds(HistoryMetric.Approval, _config), HistoryMetric.Approval);
            Assert.That(low.Min, Is.EqualTo(0f));
        }

        [TestCase(0f, 10f, 2f, 0f, 10f)]
        [TestCase(23f, 61f, 10f, 20f, 70f)]
        [TestCase(-3.2f, 1.5f, 1f, -4f, 2f)]
        [TestCase(0f, 0.75f, 0.2f, 0f, 0.8f)]
        public void Fit_RoundsToNiceSteps(float low, float high, float step, float min, float max)
        {
            var scale = ChartScale.Fit(low, high, 5);

            Assert.That(scale.Step, Is.EqualTo(step).Within(1e-4f));
            Assert.That(scale.Min, Is.EqualTo(min).Within(1e-4f));
            Assert.That(scale.Max, Is.EqualTo(max).Within(1e-4f));
            Assert.That(scale.Tick(scale.TickCount - 1), Is.EqualTo(max).Within(1e-4f));
            Assert.That(scale.Normalize(min), Is.EqualTo(0f).Within(1e-5f));
            Assert.That(scale.Normalize(max), Is.EqualTo(1f).Within(1e-5f));
        }

        [Test]
        public void Fit_FlatOrReversedRange_StillHasSpan()
        {
            var flat = ChartScale.Fit(0f, 0f, 5);
            Assert.That(flat.Min, Is.LessThan(0f));
            Assert.That(flat.Max, Is.GreaterThan(0f));

            var reversed = ChartScale.Fit(10f, 0f, 5);
            Assert.That(reversed.Min, Is.EqualTo(0f));
            Assert.That(reversed.Max, Is.EqualTo(10f));
        }

        [TestCase(0.13f, 0.1f)]
        [TestCase(0.25f, 0.2f)]
        [TestCase(4.6f, 5f)]
        [TestCase(8f, 10f)]
        [TestCase(1200f, 1000f)]
        public void NiceStep_PicksOneTwoOrFive(float raw, float expected)
        {
            Assert.That(ChartScale.NiceStep(raw), Is.EqualTo(expected).Within(expected * 1e-4f));
        }

        [Test]
        public void Nearest_FindsClosestMonth_AndNothingPastHalfAMonth()
        {
            var points = new List<HistoryPoint> { new(1, 40f), new(2, 41f), new(3, 42f) };

            Assert.That(HistoryRules.Nearest(points, 1.9f), Is.EqualTo(1));
            Assert.That(HistoryRules.Nearest(points, 2.4f), Is.EqualTo(1));
            Assert.That(HistoryRules.Nearest(points, 3.5f), Is.EqualTo(2));
            Assert.That(HistoryRules.Nearest(points, 3.6f), Is.EqualTo(-1));
            Assert.That(HistoryRules.Nearest(points, 0.2f), Is.EqualTo(-1));
            Assert.That(HistoryRules.Nearest(new List<HistoryPoint>(), 1f), Is.EqualTo(-1));
        }

        [Test]
        public void Series_MapsMonthsAcrossTheWholeTerm()
        {
            var series = HistoryRules.Build(new List<MonthRecord> { new() { Month = 12, Approval = 50f } }, HistoryMetric.Approval, _config);

            Assert.That(series.X(0f), Is.EqualTo(0f));
            Assert.That(series.X(_config.TermLengthMonths), Is.EqualTo(1f));
            Assert.That(series.MonthAt(series.X(12f)), Is.EqualTo(12f).Within(1e-4f));
            Assert.That(HistoryRules.YearMarks(48), Is.EqualTo(new[] { 0, 12, 24, 36, 48 }));
        }

        [Test]
        public void Smooth_PassesThroughPoints_WithoutOvershoot()
        {
            var points = new List<Vector2> { new(0f, 0f), new(1f, 0.1f), new(2f, 0.9f), new(3f, 1f), new(4f, 1f) };

            var curve = ChartCurve.Smooth(points, 8);

            Assert.That(curve, Has.Count.EqualTo(4 * 8 + 1));
            for (var i = 0; i < points.Count; i++)
                Assert.That(Vector2.Distance(curve[i * 8], points[i]), Is.LessThan(1e-5f));
            for (var i = 1; i < curve.Count; i++)
            {
                Assert.That(curve[i].x, Is.GreaterThan(curve[i - 1].x));
                Assert.That(curve[i].y, Is.GreaterThanOrEqualTo(curve[i - 1].y - 1e-5f));
                Assert.That(curve[i].y, Is.LessThanOrEqualTo(1f + 1e-5f));
            }
        }

        [Test]
        public void Smooth_LeavesShortSeriesAsIs()
        {
            var two = new List<Vector2> { new(0f, 0f), new(1f, 1f) };

            Assert.That(ChartCurve.Smooth(two, 8), Is.EqualTo(two));
            Assert.That(ChartCurve.Smooth(new List<Vector2>(), 8), Is.Empty);
        }

        [Test]
        public void Cut_StopsAtTheLimit()
        {
            var points = new List<Vector2> { new(0f, 0f), new(1f, 1f), new(2f, 0f) };

            var half = ChartCurve.Cut(points, 1.5f);
            Assert.That(half, Has.Count.EqualTo(3));
            Assert.That(half[2].x, Is.EqualTo(1.5f).Within(1e-5f));
            Assert.That(half[2].y, Is.EqualTo(0.5f).Within(1e-5f));
            Assert.That(ChartCurve.Cut(points, 5f), Has.Count.EqualTo(3));
        }

        private static List<HistoryPoint> Points(params float[] values)
        {
            var points = new List<HistoryPoint>();
            for (var i = 0; i < values.Length; i++)
                points.Add(new HistoryPoint(i + 1, values[i]));
            return points;
        }

        private static float[] Values(HistorySeries series)
        {
            var values = new float[series.Points.Count];
            for (var i = 0; i < values.Length; i++)
                values[i] = series.Points[i].Value;
            return values;
        }

        private static void AssertTicksAreMultiples(ChartScale scale)
        {
            for (var i = 0; i < scale.TickCount; i++)
            {
                var ratio = scale.Tick(i) / scale.Step;
                Assert.That(ratio, Is.EqualTo(Mathf.Round(ratio)).Within(1e-3f));
            }
        }
    }
}
