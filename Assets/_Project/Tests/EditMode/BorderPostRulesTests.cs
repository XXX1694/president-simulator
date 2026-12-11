using NUnit.Framework;
using PresidentSimulator.Globe;
using PresidentSimulator.World;
using UnityEngine;

namespace PresidentSimulator.Tests
{
    public sealed class BorderPostRulesTests
    {
        private const float Step = 0.5f;
        private const float Inset = 0.8f;
        private const float Near = 0.6f;
        private static readonly Vector2Int Range = new(1, 5);

        private static readonly GeoPolygon West = new("West", new[]
        {
            new Vector2(60f, 40f), new Vector2(66f, 40f), new Vector2(66f, 46f), new Vector2(60f, 46f)
        });

        private static readonly GeoPolygon East = new("East", new[]
        {
            new Vector2(66f, 40f), new Vector2(72f, 40f), new Vector2(72f, 46f), new Vector2(66f, 46f)
        });

        [Test]
        public void Count_GrowsWithArmyWithinRange()
        {
            Assert.That(BorderPostRules.Count(0f, 20f, Range), Is.EqualTo(1));
            Assert.That(BorderPostRules.Count(40f, 20f, Range), Is.EqualTo(3));
            Assert.That(BorderPostRules.Count(100f, 20f, Range), Is.EqualTo(5));
            Assert.That(BorderPostRules.Count(-10f, 20f, Range), Is.EqualTo(1));
        }

        [Test]
        public void Candidates_SitInsideNearTheSharedBorder()
        {
            var candidates = BorderPostRules.Candidates(West, new[] { East }, Step, Inset, Near, null);

            Assert.That(candidates.Count, Is.GreaterThan(3));
            foreach (var point in candidates)
            {
                Assert.That(West.Contains(point), Is.True, point.ToString());
                Assert.That(point.x, Is.GreaterThan(64f), point.ToString());
            }
        }

        [Test]
        public void Candidates_RespectAvoidZones()
        {
            var avoid = new[] { new GeoZone(new Vector2(65f, 43f), 3f, 10f) };

            Assert.That(BorderPostRules.Candidates(West, new[] { East }, Step, Inset, Near, avoid), Is.Empty);
        }

        [Test]
        public void Spread_PicksDistinctFarApartSites()
        {
            var candidates = BorderPostRules.Candidates(West, new[] { East }, Step, Inset, Near, null);
            var sites = BorderPostRules.Spread(candidates, 3);

            Assert.That(sites.Count, Is.EqualTo(3));
            Assert.That(GeoScatter.Distance(sites[0], sites[1]), Is.GreaterThan(2f));
            Assert.That(GeoScatter.Distance(sites[1], sites[2]), Is.GreaterThan(1f));
        }

        [Test]
        public void Zoom_HidesPropsFarAway()
        {
            var fade = new Vector2(1.35f, 1.9f);

            Assert.That(PropZoom.Grow(1.2f, fade), Is.EqualTo(1f));
            Assert.That(PropZoom.Grow(1.6f, fade), Is.InRange(0.01f, 0.99f));
            Assert.That(PropZoom.Grow(3.2f, fade), Is.EqualTo(0f));
        }

        [Test]
        public void Motion_SpinsAndNods()
        {
            Assert.That(PropMotion.Angle(1f, 90f, 0f, 0f, 0f), Is.EqualTo(90f).Within(1e-4f));
            Assert.That(PropMotion.Angle(5f, 90f, 0f, 0f, 0f), Is.EqualTo(90f).Within(1e-3f));
            Assert.That(PropMotion.Angle(0.5f, 0f, 16f, 2f, 0f), Is.EqualTo(16f).Within(1e-3f));
            Assert.That(Mathf.Abs(PropMotion.Angle(3.3f, 0f, 16f, 2f, 0.4f)), Is.LessThanOrEqualTo(16f));
        }
    }
}
