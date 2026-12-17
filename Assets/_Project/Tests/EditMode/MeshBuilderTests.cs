using NUnit.Framework;
using PresidentSimulator.Globe;
using UnityEngine;

namespace PresidentSimulator.Tests
{
    public sealed class MeshBuilderTests
    {
        private const int QuadVertices = 4;
        private const int TriangleVertices = 3;
        private const int Sides = 8;

        private static readonly Color Wall = new(0.8f, 0.8f, 0.8f);
        private static readonly Color Roof = new(0.4f, 0.3f, 0.3f);

        [Test]
        public void Box_AddsSixQuads()
        {
            var builder = new MeshBuilder();

            builder.Box(Vector3.zero, Vector3.one, Wall, Roof);

            Assert.That(builder.VertexCount, Is.EqualTo(6 * QuadVertices));
        }

        [Test]
        public void Frustum_WithCapAddsSideQuadsAndCapTriangles()
        {
            var builder = new MeshBuilder();

            builder.Frustum(Vector3.zero, Vector3.up, 1f, 0.5f, Sides, Wall);

            Assert.That(builder.VertexCount, Is.EqualTo(Sides * QuadVertices + Sides * TriangleVertices));
        }

        [Test]
        public void Frustum_ToPointSkipsCap()
        {
            var builder = new MeshBuilder();

            builder.Frustum(Vector3.zero, Vector3.up, 1f, 0f, Sides, Wall);

            Assert.That(builder.VertexCount, Is.EqualTo(Sides * QuadVertices));
        }

        [Test]
        public void Prism_AddsWallPerEdgeAndFannedLid()
        {
            var builder = new MeshBuilder();
            var outline = Square();

            builder.Prism(outline, 0f, 1f, Wall, Roof);

            Assert.That(builder.VertexCount, Is.EqualTo(outline.Length * (QuadVertices + TriangleVertices)));
        }

        [Test]
        public void Dome_AddsQuadPerRingSegment()
        {
            var builder = new MeshBuilder();
            const int rings = 3;

            builder.Dome(Vector3.zero, 1f, Sides, rings, Wall);

            Assert.That(builder.VertexCount, Is.EqualTo(Sides * rings * QuadVertices));
        }

        [Test]
        public void Build_FacesPointAlongTheirNormals()
        {
            var builder = new MeshBuilder();
            builder.Box(Vector3.zero, new Vector3(1f, 2f, 0.5f), Quaternion.Euler(0f, 30f, 0f), Wall, Roof, true);
            builder.Frustum(Vector3.zero, Vector3.up, 1f, 0.4f, Sides, Wall);
            builder.Prism(Square(), 0f, 1f, Wall, Roof);
            builder.Dome(Vector3.up, 1f, Sides, 2, Roof);

            var mesh = builder.Build("test");
            try
            {
                AssertWindingMatchesNormals(mesh);
            }
            finally
            {
                Object.DestroyImmediate(mesh);
            }
        }

        [Test]
        public void Build_BoundsEncloseBox()
        {
            var builder = new MeshBuilder();
            builder.Box(new Vector3(1f, 2f, 3f), new Vector3(2f, 4f, 6f), Wall, Roof);

            var mesh = builder.Build("box");
            try
            {
                Assert.That(mesh.name, Is.EqualTo("box"));
                Assert.That(mesh.bounds.center.x, Is.EqualTo(1f).Within(0.0001f));
                Assert.That(mesh.bounds.size.y, Is.EqualTo(4f).Within(0.0001f));
                Assert.That(mesh.bounds.size.z, Is.EqualTo(6f).Within(0.0001f));
            }
            finally
            {
                Object.DestroyImmediate(mesh);
            }
        }

        private static void AssertWindingMatchesNormals(Mesh mesh)
        {
            var vertices = mesh.vertices;
            var normals = mesh.normals;
            var triangles = mesh.triangles;
            for (var i = 0; i < triangles.Length; i += 3)
            {
                var a = vertices[triangles[i]];
                var b = vertices[triangles[i + 1]];
                var c = vertices[triangles[i + 2]];
                var face = Vector3.Cross(b - a, c - a);
                Assert.That(Vector3.Dot(face, normals[triangles[i]]), Is.GreaterThanOrEqualTo(-0.000001f), $"triangle {i / 3}");
            }
        }

        private static Vector2[] Square() => new[]
        {
            new Vector2(-1f, -1f),
            new Vector2(1f, -1f),
            new Vector2(1f, 1f),
            new Vector2(-1f, 1f)
        };
    }
}
