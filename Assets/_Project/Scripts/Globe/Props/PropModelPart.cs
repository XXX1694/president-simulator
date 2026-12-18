using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace PresidentSimulator.Globe
{
    public sealed class PropModelPart
    {
        private readonly Vector3[] _positions;
        private readonly Vector3[] _normals;
        private readonly Color32[][] _colors;
        private readonly int[] _indices;

        public PropModelPart(string name, Vector3 pivot, Vector3[] positions, Vector3[] normals, Color32[][] colors, int[] indices)
        {
            Name = name;
            Pivot = pivot;
            _positions = positions;
            _normals = normals;
            _colors = colors;
            _indices = indices;
            Bounds = Measure(positions);
        }

        public string Name { get; }
        public Vector3 Pivot { get; }
        public Bounds Bounds { get; }
        public IReadOnlyList<Vector3> Positions => _positions;
        public IReadOnlyList<Vector3> Normals => _normals;
        public IReadOnlyList<int> Indices => _indices;
        public int Variants => _colors.Length;

        public IReadOnlyList<Color32> Colors(int variant) => _colors[Mathf.Clamp(variant, 0, _colors.Length - 1)];

        public Mesh ToMesh(string name, int variant, float scale, ModelTone tone = null)
        {
            var vertices = new Vector3[_positions.Length];
            var source = Colors(variant);
            var colors = new Color32[_positions.Length];
            for (var i = 0; i < vertices.Length; i++)
            {
                vertices[i] = _positions[i] * scale;
                colors[i] = tone != null ? tone.Apply(source[i], vertices[i].y) : source[i];
            }

            var mesh = new Mesh { name = name, indexFormat = vertices.Length > ushort.MaxValue ? IndexFormat.UInt32 : IndexFormat.UInt16 };
            mesh.SetVertices(vertices);
            mesh.SetNormals(_normals);
            mesh.SetColors(colors);
            mesh.SetTriangles(_indices, 0);
            mesh.RecalculateBounds();
            return mesh;
        }

        private static Bounds Measure(Vector3[] positions)
        {
            if (positions.Length == 0)
                return default;

            var bounds = new Bounds(positions[0], Vector3.zero);
            foreach (var position in positions)
                bounds.Encapsulate(position);
            return bounds;
        }
    }
}
