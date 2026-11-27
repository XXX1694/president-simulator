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
    }
}
