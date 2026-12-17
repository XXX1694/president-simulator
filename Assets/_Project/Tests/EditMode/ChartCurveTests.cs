using System.Collections.Generic;
using NUnit.Framework;
using PresidentSimulator.Reports;
using UnityEngine;

namespace PresidentSimulator.Tests
{
    public sealed class ChartCurveTests
    {
        private const int Steps = 6;
        private const float Tolerance = 0.0001f;

        [Test]
        public void Smooth_ProducesStepsPerSegmentPlusLastPoint()
        {
            var points = Line(0f, 2f, 1f, 5f);

            var curve = ChartCurve.Smooth(points, Steps);

            Assert.That(curve, Has.Count.EqualTo((points.Count - 1) * Steps + 1));
        }

        [Test]
        public void Smooth_PassesThroughEveryOriginalPoint()
        {
            var points = Line(0f, 2f, 1f, 5f, 3f);

            var curve = ChartCurve.Smooth(points, Steps);

            for (var i = 0; i < points.Count; i++)
            {
                var sample = curve[i * Steps];
                Assert.That(sample.x, Is.EqualTo(points[i].x).Within(Tolerance));
                Assert.That(sample.y, Is.EqualTo(points[i].y).Within(Tolerance));
            }
        }

        [Test]
        public void Smooth_KeepsRisingDataRising()
        {
            var curve = ChartCurve.Smooth(Line(0f, 1f, 10f, 11f, 30f), Steps);

            for (var i = 1; i < curve.Count; i++)
                Assert.That(curve[i].y, Is.GreaterThanOrEqualTo(curve[i - 1].y - Tolerance));
        }

        [Test]
        public void Smooth_DoesNotOvershootPeaks()
        {
            var points = Line(10f, 50f, 10f, 50f, 10f);

            var curve = ChartCurve.Smooth(points, Steps);

            foreach (var sample in curve)
                Assert.That(sample.y, Is.InRange(10f - Tolerance, 50f + Tolerance));
        }

        [Test]
        public void Smooth_KeepsFlatSegmentsFlat()
        {
            var curve = ChartCurve.Smooth(Line(4f, 4f, 4f, 9f), Steps);

            for (var i = 0; i <= Steps * 2; i++)
                Assert.That(curve[i].y, Is.EqualTo(4f).Within(Tolerance));
        }

        [Test]
        public void Smooth_WithSingleStepReturnsCopy()
        {
            var points = Line(1f, 3f, 2f);

            Assert.That(ChartCurve.Smooth(points, 1), Is.EqualTo(points));
        }

        [Test]
        public void Cut_BeforeFirstPointIsEmpty()
        {
            Assert.That(ChartCurve.Cut(Line(1f, 2f, 3f), -1f), Is.Empty);
        }

        [Test]
        public void Cut_InterpolatesValueAtLimit()
        {
            var cut = ChartCurve.Cut(Line(0f, 10f, 20f), 0.25f);

            Assert.That(cut, Has.Count.EqualTo(2));
            Assert.That(cut[1].x, Is.EqualTo(0.25f).Within(Tolerance));
            Assert.That(cut[1].y, Is.EqualTo(2.5f).Within(Tolerance));
        }

        private static List<Vector2> Line(params float[] values)
        {
            var points = new List<Vector2>();
            for (var i = 0; i < values.Length; i++)
                points.Add(new Vector2(i, values[i]));
            return points;
        }
    }
}
