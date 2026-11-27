using System.Collections.Generic;
using UnityEngine;

namespace PresidentSimulator.UI.Map
{
    public static class PolygonTriangulator
    {
        private const float Epsilon = 1e-9f;

        public static List<int> Triangulate(IReadOnlyList<Vector2> points)
        {
            var triangles = new List<int>();
            if (points == null || points.Count < 3)
                return triangles;

            var indices = new List<int>(points.Count);
            var clockwise = SignedArea(points) < 0f;
            for (var i = 0; i < points.Count; i++)
                indices.Add(clockwise ? points.Count - 1 - i : i);

            var guard = indices.Count * indices.Count;
            var cursor = 0;
            while (indices.Count > 3 && guard-- > 0)
            {
                var count = indices.Count;
                var previous = indices[(cursor + count - 1) % count];
                var current = indices[cursor % count];
                var next = indices[(cursor + 1) % count];

                if (IsEar(points, indices, previous, current, next))
                {
                    triangles.Add(previous);
                    triangles.Add(current);
                    triangles.Add(next);
                    indices.RemoveAt(cursor % count);
                    continue;
                }

                cursor = (cursor + 1) % count;
            }

            if (indices.Count == 3)
            {
                triangles.Add(indices[0]);
                triangles.Add(indices[1]);
                triangles.Add(indices[2]);
            }

            return triangles;
        }

        public static float SignedArea(IReadOnlyList<Vector2> points)
        {
            var area = 0f;
            for (int i = 0, j = points.Count - 1; i < points.Count; j = i++)
                area += (points[j].x * points[i].y) - (points[i].x * points[j].y);
            return area * 0.5f;
        }

        private static bool IsEar(IReadOnlyList<Vector2> points, List<int> indices, int a, int b, int c)
        {
            var pa = points[a];
            var pb = points[b];
            var pc = points[c];
            if (Cross(pb - pa, pc - pb) <= Epsilon)
                return false;

            foreach (var index in indices)
            {
                if (index == a || index == b || index == c)
                    continue;
                if (Contains(pa, pb, pc, points[index]))
                    return false;
            }

            return true;
        }

        private static bool Contains(Vector2 a, Vector2 b, Vector2 c, Vector2 p)
        {
            return Cross(b - a, p - a) >= 0f && Cross(c - b, p - b) >= 0f && Cross(a - c, p - c) >= 0f;
        }

        private static float Cross(Vector2 u, Vector2 v) => u.x * v.y - u.y * v.x;
    }
}
