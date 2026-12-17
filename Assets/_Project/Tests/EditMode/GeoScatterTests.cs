using NUnit.Framework;
using PresidentSimulator.Globe;
using PresidentSimulator.World;
using UnityEngine;

namespace PresidentSimulator.Tests
{
    public sealed class GeoScatterTests
    {
        private static readonly GeoPolygon Square = new("Square", new[]
        {
            new Vector2(60f, 40f), new Vector2(70f, 40f), new Vector2(70f, 48f), new Vector2(60f, 48f)
        });

        [Test]
        public void Offset_ConvertsSurfaceDegreesToLongitude()
        {
            var moved = GeoScatter.Offset(new Vector2(10f, 60f), 1f, 2f);

            Assert.That(moved.x, Is.EqualTo(12f).Within(1e-3f));
            Assert.That(moved.y, Is.EqualTo(62f).Within(1e-5f));
            Assert.That(GeoScatter.Distance(new Vector2(10f, 60f), GeoScatter.Offset(new Vector2(10f, 60f), 1f, 0f)), Is.EqualTo(1f).Within(0.02f));
        }

        [Test]
        public void Zone_ContainsOnlyItsBox()
        {
            var zone = new GeoZone(new Vector2(65f, 60f), 1f, 0.5f);

            Assert.That(zone.Contains(new Vector2(66.9f, 60.2f)), Is.True);
            Assert.That(zone.Contains(new Vector2(67.1f, 60f)), Is.False);
            Assert.That(zone.Contains(new Vector2(65f, 60.6f)), Is.False);
        }

        [Test]
        public void Scatter_StaysInlandFreeAndSpaced()
        {
            var avoid = new[] { GeoZone.Circle(new Vector2(65f, 44f), 2f) };
            var points = GeoScatter.Scatter(Square, 6, new System.Random(3), avoid, 1.5f, 0.5f, 500);

            Assert.That(points.Count, Is.EqualTo(6));
            for (var i = 0; i < points.Count; i++)
            {
                Assert.That(GeoScatter.IsInland(Square, points[i], 0.5f), Is.True);
                Assert.That(avoid[0].Contains(points[i]), Is.False);
                for (var j = i + 1; j < points.Count; j++)
                    Assert.That(GeoScatter.Distance(points[i], points[j]), Is.GreaterThanOrEqualTo(1.5f));
            }
        }

        [Test]
        public void Scatter_IsDeterministic()
        {
            var first = GeoScatter.Scatter(Square, 3, new System.Random(7), null, 0f, 0f, 100);
            var second = GeoScatter.Scatter(Square, 3, new System.Random(7), null, 0f, 0f, 100);

            Assert.That(second, Is.EqualTo(first));
        }

        [Test]
        public void SegmentDistance_MeasuresToNearestPoint()
        {
            var distance = GeoScatter.SegmentDistance(new Vector2(0f, 1f), new Vector2(-1f, 0f), new Vector2(1f, 0f));

            Assert.That(distance, Is.EqualTo(1f).Within(1e-3f));
        }

        [TestCase(0, 3, 2f, -2f)]
        [TestCase(1, 3, 2f, 0f)]
        [TestCase(2, 3, 2f, 2f)]
        [TestCase(0, 2, 1f, -0.5f)]
        [TestCase(1, 2, 1f, 0.5f)]
        [TestCase(0, 1, 5f, 0f)]
        public void RowStep_CentersTheRowOnTheSite(int index, int count, float spacing, float expected)
        {
            Assert.That(GeoScatter.RowStep(index, count, spacing), Is.EqualTo(expected).Within(1e-6f));
        }
    }
}
