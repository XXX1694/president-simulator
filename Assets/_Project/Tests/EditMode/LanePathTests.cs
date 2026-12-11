using NUnit.Framework;
using PresidentSimulator.Globe;
using UnityEngine;

namespace PresidentSimulator.Tests
{
    public sealed class LanePathTests
    {
        private static readonly Vector2[] Points = { new(50f, 44f), new(50f, 42f), new(52f, 42f) };

        [Test]
        public void Length_IsSumOfLegs()
        {
            var lane = new LanePath(Points);
            var expected = GeoScatter.Distance(Points[0], Points[1]) + GeoScatter.Distance(Points[1], Points[2]);

            Assert.That(lane.Length, Is.EqualTo(expected).Within(1e-3f));
        }

        [Test]
        public void Sample_StartsAndEndsAtLaneEnds()
        {
            var lane = new LanePath(Points);

            var start = lane.Sample(0f, out _, out var startProgress);
            var end = lane.Sample(lane.Length, out _, out var endProgress);

            Assert.That(Vector3.Angle(start, GlobeMath.ToSphere(Points[0], 1f)), Is.LessThan(0.01f));
            Assert.That(Vector3.Angle(end, GlobeMath.ToSphere(Points[2], 1f)), Is.LessThan(0.01f));
            Assert.That(startProgress, Is.EqualTo(0f));
            Assert.That(endProgress, Is.EqualTo(1f).Within(1e-4f));
        }

        [Test]
        public void Sample_TurnsBackAfterTheEnd()
        {
            var lane = new LanePath(Points);
            var quarter = lane.Length * 0.25f;

            var outward = lane.Sample(quarter, out var forward, out _);
            var back = lane.Sample(lane.Length * 2f - quarter, out var backward, out _);

            Assert.That(Vector3.Angle(outward, back), Is.LessThan(0.01f));
            Assert.That(Vector3.Dot(forward, backward), Is.LessThan(-0.99f));
            Assert.That(Vector3.Dot(forward, outward), Is.EqualTo(0f).Within(1e-4f));
        }
    }
}
