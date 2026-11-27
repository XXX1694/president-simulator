using NUnit.Framework;
using PresidentSimulator.UI.Map;
using UnityEngine;

namespace PresidentSimulator.Tests
{
    public sealed class PolygonTriangulatorTests
    {
        [Test]
        public void Square_GivesTwoTriangles()
        {
            var square = new[] { new Vector2(0, 0), new Vector2(1, 0), new Vector2(1, 1), new Vector2(0, 1) };

            Assert.That(PolygonTriangulator.Triangulate(square).Count, Is.EqualTo(6));
        }

        [Test]
        public void ConcavePolygon_CoversWholeArea()
        {
            var shape = new[] { new Vector2(0, 0), new Vector2(4, 0), new Vector2(4, 4), new Vector2(2, 1), new Vector2(0, 4) };

            var triangles = PolygonTriangulator.Triangulate(shape);

            Assert.That(triangles.Count, Is.EqualTo((shape.Length - 2) * 3));
            Assert.That(Area(shape, triangles), Is.EqualTo(Mathf.Abs(PolygonTriangulator.SignedArea(shape))).Within(1e-4f));
        }

        [Test]
        public void ClockwisePolygon_IsTriangulated()
        {
            var clockwise = new[] { new Vector2(0, 0), new Vector2(0, 1), new Vector2(1, 1), new Vector2(1, 0) };

            Assert.That(PolygonTriangulator.Triangulate(clockwise).Count, Is.EqualTo(6));
        }

        private static float Area(Vector2[] points, System.Collections.Generic.List<int> triangles)
        {
            var sum = 0f;
            for (var i = 0; i < triangles.Count; i += 3)
            {
                var a = points[triangles[i]];
                var b = points[triangles[i + 1]];
                var c = points[triangles[i + 2]];
                sum += Mathf.Abs((b.x - a.x) * (c.y - a.y) - (c.x - a.x) * (b.y - a.y)) * 0.5f;
            }

            return sum;
        }
    }
}
