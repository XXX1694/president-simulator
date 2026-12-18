using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace PresidentSimulator.Globe
{
    public sealed class MeshBuilder
    {
        private const float BaseShade = 0.62f;

        private readonly List<Vector3> _vertices = new();
        private readonly List<Vector3> _normals = new();
        private readonly List<Color> _colors = new();
        private readonly List<Vector2> _uvs = new();
        private readonly List<int> _triangles = new();

        public int VertexCount => _vertices.Count;
        public float WindowWidth { get; set; } = 0.0015f;
        public float FloorHeight { get; set; } = 0.0014f;

        public void Box(Vector3 center, Vector3 size, Color side, Color top, bool windows = false) => Box(center, size, Quaternion.identity, side, top, windows);

        public void Box(Vector3 center, Vector3 size, Quaternion rotation, Color side, Color top, bool windows = false)
        {
            var half = size * 0.5f;
            var bottom = center.y - half.y;
            for (var face = 0; face < 4; face++)
            {
                var angle = face * 90f;
                var turn = rotation * Quaternion.Euler(0f, angle, 0f);
                var width = face % 2 == 0 ? half.x : half.z;
                var depth = face % 2 == 0 ? half.z : half.x;
                var normal = turn * Vector3.forward;
                var right = turn * Vector3.right;
                var up = rotation * Vector3.up;
                var origin = center + normal * depth;
                var a = origin - right * width - up * half.y;
                var b = origin + right * width - up * half.y;
                var c = origin + right * width + up * half.y;
                var d = origin - right * width + up * half.y;
                var mask = windows ? 1f : 0f;
                Quad(a, b, c, d, normal,
                    Shade(side, mask, BaseShade), Shade(side, mask, BaseShade), Shade(side, mask, 1f), Shade(side, mask, 1f),
                    WallUv(0f, a.y - bottom), WallUv(width * 2f, b.y - bottom), WallUv(width * 2f, c.y - bottom), WallUv(0f, d.y - bottom));
            }

            var lid = rotation * Vector3.up;
            Cap(center, half, rotation, lid, top);
            Cap(center, half, rotation, -lid, side * BaseShade);
        }

        public void Frustum(Vector3 from, Vector3 to, float startRadius, float endRadius, int sides, Color color, bool capEnd = true)
        {
            var axis = (to - from).normalized;
            var rotation = Quaternion.FromToRotation(Vector3.up, axis);
            for (var i = 0; i < sides; i++)
            {
                var a0 = Ring(i, sides, rotation);
                var a1 = Ring(i + 1, sides, rotation);
                var normal = Ring(i + 0.5f, sides, rotation);
                Quad(from + a0 * startRadius, from + a1 * startRadius, to + a1 * endRadius, to + a0 * endRadius, normal, color, color, color, color, Vector2.zero, Vector2.zero, Vector2.zero, Vector2.zero);
            }

            if (!capEnd || endRadius <= 0f)
                return;

            for (var i = 0; i < sides; i++)
                Triangle(to, to + Ring(i + 1, sides, rotation) * endRadius, to + Ring(i, sides, rotation) * endRadius, axis, color);
        }

        public void Prism(Vector2[] outline, float bottom, float top, Color side, Color lid)
        {
            for (var i = 0; i < outline.Length; i++)
            {
                var p = outline[i];
                var q = outline[(i + 1) % outline.Length];
                var a = new Vector3(p.x, bottom, p.y);
                var b = new Vector3(q.x, bottom, q.y);
                var normal = Vector3.Cross(b - a, Vector3.up).normalized;
                Quad(a, b, new Vector3(q.x, top, q.y), new Vector3(p.x, top, p.y), normal,
                    side * BaseShade, side * BaseShade, side, side, Vector2.zero, Vector2.zero, Vector2.zero, Vector2.zero);
            }

            var center = Vector3.zero;
            foreach (var point in outline)
                center += new Vector3(point.x, top, point.y);
            center /= outline.Length;
            for (var i = 0; i < outline.Length; i++)
            {
                var p = outline[i];
                var q = outline[(i + 1) % outline.Length];
                Triangle(center, new Vector3(q.x, top, q.y), new Vector3(p.x, top, p.y), Vector3.up, lid);
            }
        }

        public void Dome(Vector3 center, float radius, int sides, int rings, Color color)
        {
            for (var ring = 0; ring < rings; ring++)
            {
                var low = ring * 90f / rings * Mathf.Deg2Rad;
                var high = (ring + 1) * 90f / rings * Mathf.Deg2Rad;
                for (var i = 0; i < sides; i++)
                {
                    var a0 = Ring(i, sides, Quaternion.identity);
                    var a1 = Ring(i + 1, sides, Quaternion.identity);
                    var p0 = center + (a0 * Mathf.Cos(low) + Vector3.up * Mathf.Sin(low)) * radius;
                    var p1 = center + (a1 * Mathf.Cos(low) + Vector3.up * Mathf.Sin(low)) * radius;
                    var p2 = center + (a1 * Mathf.Cos(high) + Vector3.up * Mathf.Sin(high)) * radius;
                    var p3 = center + (a0 * Mathf.Cos(high) + Vector3.up * Mathf.Sin(high)) * radius;
                    var normal = ((p0 + p1 + p2 + p3) * 0.25f - center).normalized;
                    Quad(p0, p1, p2, p3, normal, color, color, color, color, Vector2.zero, Vector2.zero, Vector2.zero, Vector2.zero);
                }
            }
        }

        public void Append(PropModelPart part, int variant, Matrix4x4 transform, ModelTone tone = null)
        {
            var start = _vertices.Count;
            var normalMatrix = transform.inverse.transpose;
            var colors = part.Colors(variant);
            var rise = transform.lossyScale.y;
            for (var i = 0; i < part.Positions.Count; i++)
            {
                _vertices.Add(transform.MultiplyPoint3x4(part.Positions[i]));
                _normals.Add(normalMatrix.MultiplyVector(part.Normals[i]).normalized);
                _colors.Add(tone != null ? tone.Apply(colors[i], part.Positions[i].y * rise) : (Color)colors[i]);
                _uvs.Add(Vector2.zero);
            }

            foreach (var index in part.Indices)
                _triangles.Add(start + index);
        }

        public void Blob(Vector3 center, Vector2 size, float strength)
        {
            var start = _vertices.Count;
            var half = new Vector3(size.x * 0.5f, 0f, size.y * 0.5f);
            var color = new Color(1f, 1f, 1f, strength);
            AddCorner(center + new Vector3(-half.x, 0f, -half.z), new Vector2(0f, 0f), color);
            AddCorner(center + new Vector3(-half.x, 0f, half.z), new Vector2(0f, 1f), color);
            AddCorner(center + new Vector3(half.x, 0f, half.z), new Vector2(1f, 1f), color);
            AddCorner(center + new Vector3(half.x, 0f, -half.z), new Vector2(1f, 0f), color);
            _triangles.Add(start);
            _triangles.Add(start + 1);
            _triangles.Add(start + 2);
            _triangles.Add(start);
            _triangles.Add(start + 2);
            _triangles.Add(start + 3);
        }

        public Mesh Build(string name)
        {
            var mesh = new Mesh { name = name, indexFormat = _vertices.Count > ushort.MaxValue ? IndexFormat.UInt32 : IndexFormat.UInt16 };
            mesh.SetVertices(_vertices);
            mesh.SetNormals(_normals);
            mesh.SetColors(_colors);
            mesh.SetUVs(0, _uvs);
            mesh.SetTriangles(_triangles, 0);
            mesh.RecalculateBounds();
            return mesh;
        }

        private void AddCorner(Vector3 position, Vector2 uv, Color color)
        {
            _vertices.Add(position);
            _normals.Add(Vector3.up);
            _colors.Add(color);
            _uvs.Add(uv);
        }

        private void Cap(Vector3 center, Vector3 half, Quaternion rotation, Vector3 normal, Color color)
        {
            var up = rotation * Vector3.up;
            var sign = Vector3.Dot(normal, up) > 0f ? 1f : -1f;
            var origin = center + up * (half.y * sign);
            var right = rotation * Vector3.right * half.x;
            var forward = rotation * Vector3.forward * half.z * sign;
            Quad(origin - right - forward, origin + right - forward, origin + right + forward, origin - right + forward, normal,
                Opaque(color), Opaque(color), Opaque(color), Opaque(color), Vector2.zero, Vector2.zero, Vector2.zero, Vector2.zero);
        }

        private void Quad(Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector3 normal, Color ca, Color cb, Color cc, Color cd, Vector2 ua, Vector2 ub, Vector2 uc, Vector2 ud)
        {
            var start = _vertices.Count;
            _vertices.Add(a);
            _vertices.Add(b);
            _vertices.Add(c);
            _vertices.Add(d);
            for (var i = 0; i < 4; i++)
                _normals.Add(normal);
            _colors.Add(ca);
            _colors.Add(cb);
            _colors.Add(cc);
            _colors.Add(cd);
            _uvs.Add(ua);
            _uvs.Add(ub);
            _uvs.Add(uc);
            _uvs.Add(ud);
            var flip = Vector3.Dot(Vector3.Cross(b - a, c - a), normal) < 0f;
            if (flip)
            {
                _triangles.AddRange(new[] { start, start + 2, start + 1, start, start + 3, start + 2 });
                return;
            }

            _triangles.AddRange(new[] { start, start + 1, start + 2, start, start + 2, start + 3 });
        }

        private void Triangle(Vector3 a, Vector3 b, Vector3 c, Vector3 normal, Color color)
        {
            var start = _vertices.Count;
            _vertices.Add(a);
            _vertices.Add(b);
            _vertices.Add(c);
            for (var i = 0; i < 3; i++)
            {
                _normals.Add(normal);
                _colors.Add(Opaque(color));
                _uvs.Add(Vector2.zero);
            }

            var flip = Vector3.Dot(Vector3.Cross(b - a, c - a), normal) < 0f;
            _triangles.AddRange(flip ? new[] { start, start + 2, start + 1 } : new[] { start, start + 1, start + 2 });
        }

        private Vector2 WallUv(float along, float height) => new(along / WindowWidth, height / FloorHeight);

        private static Vector3 Ring(float step, int sides, Quaternion rotation)
        {
            var angle = step / sides * Mathf.PI * 2f;
            return rotation * new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle));
        }

        private static Color Shade(Color color, float mask, float shade) => new(color.r * shade, color.g * shade, color.b * shade, mask);

        private static Color Opaque(Color color) => new(color.r, color.g, color.b, 0f);
    }
}
