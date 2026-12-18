using NUnit.Framework;
using PresidentSimulator.Globe;
using UnityEngine;

namespace PresidentSimulator.Tests
{
    public sealed class CityModelRulesTests
    {
        private const float BlockRatio = 0.9f;

        [Test]
        public void Kind_FollowsTowerFlagAndProportions()
        {
            var size = new Vector2(0.006f, 0.006f);

            Assert.That(CityModelRules.Kind(new BuildingSpec(Vector2.zero, size, 0.003f, true), BlockRatio), Is.EqualTo(BuildingKind.Tower));
            Assert.That(CityModelRules.Kind(new BuildingSpec(Vector2.zero, size, 0.009f, false), BlockRatio), Is.EqualTo(BuildingKind.Block));
            Assert.That(CityModelRules.Kind(new BuildingSpec(Vector2.zero, size, 0.0035f, false), BlockRatio), Is.EqualTo(BuildingKind.House));
        }

        [Test]
        public void Stretch_StaysInRange()
        {
            var range = new Vector2(0.8f, 1.5f);

            Assert.That(CityModelRules.Stretch(2f, 1f, range), Is.EqualTo(1.5f));
            Assert.That(CityModelRules.Stretch(0.1f, 1f, range), Is.EqualTo(0.8f));
            Assert.That(CityModelRules.Stretch(1.2f, 1f, range), Is.EqualTo(1.2f).Within(1e-6f));
            Assert.That(CityModelRules.Stretch(1f, 0f, range), Is.EqualTo(1f));
        }

        [Test]
        public void Pick_IsStableAndCoversChoices()
        {
            var seen = new bool[5];
            for (var i = 0; i < 200; i++)
            {
                var pick = CityModelRules.Pick(77, i, 1, seen.Length);
                Assert.That(pick, Is.InRange(0, seen.Length - 1));
                Assert.That(CityModelRules.Pick(77, i, 1, seen.Length), Is.EqualTo(pick));
                seen[pick] = true;
            }

            Assert.That(seen, Has.All.True);
            Assert.That(CityModelRules.Pick(77, 3, 1, 1), Is.EqualTo(0));
        }

        [Test]
        public void Turn_IsQuarterTurn()
        {
            for (var i = 0; i < 20; i++)
                Assert.That(CityModelRules.Turn(5, i) % 90f, Is.EqualTo(0f));
        }
    }
}
