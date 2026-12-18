using NUnit.Framework;
using PresidentSimulator.Globe;
using UnityEngine;

namespace PresidentSimulator.Tests
{
    public sealed class GlobeGlideTests
    {
        private const float Tolerance = 0.0001f;

        [Test]
        public void Glide_StartsAtCurrentPose_AndEndsExactlyAtTarget()
        {
            var glide = new GlobeGlide(new Vector2(40f, 30f), new Vector2(68f, 42f), 4.2f, 2.2f, 1.15f, 0f, 2f);

            Assert.That(glide.Focus, Is.EqualTo(new Vector2(40f, 30f)));
            Assert.That(glide.Distance, Is.EqualTo(4.2f).Within(Tolerance));
            Assert.That(glide.Lateral, Is.EqualTo(1.15f).Within(Tolerance));

            glide.Advance(5f);

            Assert.That(glide.Done, Is.True);
            Assert.That(glide.Focus.x, Is.EqualTo(68f).Within(Tolerance));
            Assert.That(glide.Distance, Is.EqualTo(2.2f).Within(Tolerance));
            Assert.That(glide.Lateral, Is.EqualTo(0f).Within(Tolerance));
        }

        [Test]
        public void Glide_TurnsTowardTargetBeforeFinishingTheZoom()
        {
            var glide = new GlobeGlide(Vector2.zero, new Vector2(10f, 0f), 4.2f, 2.2f, 0f, 0f, 2f);

            glide.Advance(1.5f);

            Assert.That(glide.Focus.x, Is.EqualTo(10f).Within(Tolerance));
            Assert.That(glide.Distance, Is.GreaterThan(2.2f));
            Assert.That(glide.Done, Is.False);
        }

        [Test]
        public void Ease_IsClampedAndSymmetric()
        {
            Assert.That(GlobeGlide.Ease(-1f), Is.EqualTo(0f));
            Assert.That(GlobeGlide.Ease(0.5f), Is.EqualTo(0.5f).Within(Tolerance));
            Assert.That(GlobeGlide.Ease(2f), Is.EqualTo(1f));
        }
    }
}
