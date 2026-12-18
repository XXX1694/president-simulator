using NUnit.Framework;
using PresidentSimulator.Globe;
using UnityEngine;

namespace PresidentSimulator.Tests
{
    public sealed class GlobeMathTests
    {
        private const float ReferenceHeight = 1.2f;
        private const float Exponent = 0.5f;
        private static readonly Vector2 Range = new(0.75f, 1.45f);
        private static readonly Vector2 Astana = new(71.45f, 51.17f);
        private static readonly Vector2 Moscow = new(37.62f, 55.75f);
        private static readonly Vector2 Beijing = new(116.4f, 39.9f);
        private static readonly Vector2 Tashkent = new(69.24f, 41.3f);
        private static readonly Vector2 Dushanbe = new(68.78f, 38.56f);
        private const float ArcLift = 0.006f;
        private const float LabelThreshold = 0.085f;
        private const float SmallLabel = 0.09f;
        private const float LargeLabel = 0.3f;
        private const float StartHeight = 1.2f;
        private const float NearHeight = 0.6f;
        private const float FarHeight = 3.5f;

        [Test]
        public void HitSphere_FindsTheNearSide()
        {
            var ray = new Ray(new Vector3(0f, 0f, -3f), Vector3.forward);

            Assert.That(GlobeMath.HitSphere(ray, 1f, out var point), Is.True);
            Assert.That(point.z, Is.EqualTo(-1f).Within(1e-5f));
            Assert.That(GlobeMath.HitSphere(new Ray(new Vector3(0f, 2f, -3f), Vector3.forward), 1f, out _), Is.False);
            Assert.That(GlobeMath.HitSphere(new Ray(new Vector3(0f, 0f, -3f), Vector3.back), 1f, out _), Is.False);
        }

        [Test]
        public void ZoomToward_MovesFocusPartWayToTheCursor()
        {
            var focus = new Vector2(70f, 40f);

            var zoomed = GlobeMath.ZoomToward(focus, new Vector2(70f, 46f), new Vector2(80f, 50f), 2f);

            Assert.That(zoomed.x, Is.EqualTo(75f).Within(1e-4f));
            Assert.That(zoomed.y, Is.EqualTo(42f).Within(1e-4f));
        }

        [Test]
        public void ZoomToward_TakesTheShortWayAcrossTheDateLine()
        {
            var zoomed = GlobeMath.ZoomToward(new Vector2(175f, 0f), new Vector2(175f, 0f), new Vector2(-175f, 0f), 2f);

            Assert.That(zoomed.x, Is.EqualTo(180f).Within(1e-4f));
        }

        [Test]
        public void Tilt_LooksStraightDownWhenFullyZoomedIn()
        {
            Assert.That(GlobeMath.Tilt(1f, 22f), Is.EqualTo(0f).Within(1e-4f));
            Assert.That(GlobeMath.Tilt(0f, 22f), Is.EqualTo(0f).Within(1e-4f));
            Assert.That(GlobeMath.Tilt(0.5f, 22f), Is.EqualTo(22f).Within(1e-4f));
            Assert.That(GlobeMath.Tilt(0.95f, 22f), Is.LessThan(GlobeMath.Tilt(0.75f, 22f)));
        }

        [Test]
        public void ViewOffset_ShrinksAsTheCameraComesDown()
        {
            var offset = new Vector2(0f, -6f);

            Assert.That(GlobeMath.ViewOffset(offset, 1.2f, 1.2f), Is.EqualTo(offset));
            Assert.That(GlobeMath.ViewOffset(offset, 0.6f, 1.2f).y, Is.EqualTo(-3f).Within(1e-5f));
            Assert.That(GlobeMath.ViewOffset(offset, 3f, 1.2f), Is.EqualTo(offset));
        }

        [Test]
        public void ZoomScale_IsOneAtReferenceHeight()
        {
            Assert.That(GlobeMath.ZoomScale(ReferenceHeight, ReferenceHeight, Exponent, Range), Is.EqualTo(1f).Within(1e-5f));
        }

        [Test]
        public void ZoomScale_GrowsWithHeight()
        {
            var near = GlobeMath.ZoomScale(1f, ReferenceHeight, Exponent, Range);
            var far = GlobeMath.ZoomScale(2f, ReferenceHeight, Exponent, Range);

            Assert.That(far, Is.GreaterThan(near));
        }

        [Test]
        public void ZoomScale_StaysInsideRange()
        {
            Assert.That(GlobeMath.ZoomScale(0f, ReferenceHeight, Exponent, Range), Is.EqualTo(Range.x));
            Assert.That(GlobeMath.ZoomScale(100f, ReferenceHeight, Exponent, Range), Is.EqualTo(Range.y));
        }

        [Test]
        public void LabelVisible_HidesSmallLabelsWhenFarOut()
        {
            Assert.That(GlobeMath.LabelVisible(SmallLabel, StartHeight, LabelThreshold, false), Is.False);
            Assert.That(GlobeMath.LabelVisible(LargeLabel, StartHeight, LabelThreshold, false), Is.True);
            Assert.That(GlobeMath.LabelVisible(SmallLabel, NearHeight, LabelThreshold, false), Is.True);
        }

        [Test]
        public void LabelVisible_AlwaysShowsThePlayer()
        {
            Assert.That(GlobeMath.LabelVisible(SmallLabel, StartHeight, LabelThreshold, true), Is.True);
            Assert.That(GlobeMath.LabelVisible(SmallLabel, FarHeight, LabelThreshold, true), Is.True);
        }

        [Test]
        public void ToGeo_InvertsToSphere()
        {
            var geo = GlobeMath.ToGeo(GlobeMath.ToSphere(Astana, 1f));

            Assert.That(geo.x, Is.EqualTo(Astana.x).Within(1e-3f));
            Assert.That(geo.y, Is.EqualTo(Astana.y).Within(1e-3f));
        }

        [Test]
        public void SurfaceRotation_KeepsNorthUp()
        {
            var normal = GlobeMath.ToSphere(Astana, 1f);
            var rotation = GlobeMath.SurfaceRotation(Astana);

            Assert.That(Vector3.Dot(rotation * Vector3.back, normal), Is.EqualTo(1f).Within(1e-4f));
            Assert.That(Vector3.Dot(rotation * Vector3.up, Vector3.up), Is.GreaterThan(0f));
        }

        [Test]
        public void Arc_StartsAndEndsAboveCapitals()
        {
            var points = new Vector3[48];

            GlobeMath.Arc(Astana, Moscow, ArcLift, 0.05f, points);

            Assert.That(Vector3.Distance(points[0], GlobeMath.ToSphere(Astana, 1f + ArcLift)), Is.LessThan(1e-5f));
            Assert.That(Vector3.Distance(points[^1], GlobeMath.ToSphere(Moscow, 1f + ArcLift)), Is.LessThan(1e-5f));
        }

        [Test]
        public void Arc_NeverDipsUnderItsLift()
        {
            var points = new Vector3[48];

            GlobeMath.Arc(Astana, Beijing, ArcLift, 0.08f, points);

            foreach (var point in points)
                Assert.That(point.magnitude, Is.GreaterThanOrEqualTo(1f + ArcLift - 1e-5f));
        }

        [Test]
        public void Arc_PeaksInTheMiddle()
        {
            var points = new Vector3[49];

            GlobeMath.Arc(Astana, Beijing, ArcLift, 0.08f, points);

            Assert.That(points[24].magnitude, Is.EqualTo(1f + ArcLift + 0.08f).Within(1e-4f));
        }

        [Test]
        public void ArcHeight_GrowsWithDistanceInsideRange()
        {
            var range = new Vector2(0.014f, 0.08f);
            var near = GlobeMath.ArcHeight(Tashkent, Dushanbe, 0.16f, range);
            var middle = GlobeMath.ArcHeight(Astana, Moscow, 0.16f, range);
            var far = GlobeMath.ArcHeight(Astana, Beijing, 0.16f, range);

            Assert.That(near, Is.EqualTo(range.x));
            Assert.That(middle, Is.GreaterThan(near));
            Assert.That(far, Is.GreaterThanOrEqualTo(middle));
            Assert.That(far, Is.LessThanOrEqualTo(range.y));
        }
    }
}
