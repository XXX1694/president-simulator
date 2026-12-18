using NUnit.Framework;
using PresidentSimulator.Globe;
using UnityEngine;

namespace PresidentSimulator.Tests
{
    public sealed class PropShadowTests
    {
        [Test]
        public void Offset_FallsAwayFromLightAndGrowsWithHeight()
        {
            var shadow = new PropShadow();

            var low = shadow.Offset(0.005f);
            var high = shadow.Offset(0.02f);

            Assert.That(low.y, Is.LessThan(0f));
            Assert.That(high.magnitude, Is.EqualTo(low.magnitude * 4f).Within(1e-6f));
        }

        [Test]
        public void Size_CoversFootprintAndCastLength()
        {
            var shadow = new PropShadow();
            var footprint = new Vector2(0.008f, 0.006f);

            var size = shadow.Size(footprint, 0.02f);

            Assert.That(size.x, Is.GreaterThan(footprint.x * shadow.Spread));
            Assert.That(size.y, Is.GreaterThan(footprint.y * shadow.Spread));
        }

        [Test]
        public void CityShadow_HasOneBlobPerBuilding()
        {
            var buildings = new[]
            {
                new BuildingSpec(new Vector2(0.02f, 0f), new Vector2(0.008f, 0.008f), 0.01f, false),
                new BuildingSpec(new Vector2(0f, 0.02f), new Vector2(0.008f, 0.008f), 0.02f, true)
            };

            var mesh = PropMeshes.CityShadow(buildings, new PropShadow());

            Assert.That(mesh.vertexCount, Is.EqualTo(8));
            Assert.That(mesh.triangles.Length, Is.EqualTo(12));
            Object.DestroyImmediate(mesh);
        }
    }
}
