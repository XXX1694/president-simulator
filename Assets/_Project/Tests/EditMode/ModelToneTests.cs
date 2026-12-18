using NUnit.Framework;
using PresidentSimulator.Globe;
using UnityEngine;

namespace PresidentSimulator.Tests
{
    public sealed class ModelToneTests
    {
        [Test]
        public void DefaultTone_KeepsColors()
        {
            var tone = new ModelTone();
            var color = new Color32(200, 80, 40, 0);

            Assert.That(tone.Apply(color, 1f), Is.EqualTo(color));
        }

        [Test]
        public void Saturation_PullsTowardsGray()
        {
            var tone = new ModelTone(0f, 0f, Color.white, 1f, 0.001f);

            var result = tone.Apply(new Color32(255, 0, 0, 0), 1f);

            Assert.That(result.r, Is.EqualTo(result.g));
            Assert.That(result.g, Is.EqualTo(result.b));
        }

        [Test]
        public void Occlusion_DarkensOnlyTheFooting()
        {
            var tone = new ModelTone(1f, 0f, Color.white, 0.5f, 0.004f);
            var wall = new Color32(200, 200, 200, 0);

            Assert.That(tone.Apply(wall, 0f).r, Is.EqualTo(100).Within(1));
            Assert.That(tone.Apply(wall, 0.002f).r, Is.EqualTo(150).Within(1));
            Assert.That(tone.Apply(wall, 0.01f).r, Is.EqualTo(200));
        }

        [Test]
        public void Lift_MovesTowardsLiftColor()
        {
            var tone = new ModelTone(1f, 0.5f, Color.white, 1f, 0.001f);

            Assert.That(tone.Apply(new Color32(0, 0, 0, 0), 1f).r, Is.EqualTo(128).Within(1));
        }
    }
}
