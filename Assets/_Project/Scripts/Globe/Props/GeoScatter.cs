using System.Collections.Generic;
using PresidentSimulator.World;
using UnityEngine;

namespace PresidentSimulator.Globe
{
    public static class GeoScatter
    {
        private const float MinLatitudeCos = 0.05f;

        public static Vector2 Offset(Vector2 geo, float eastDegrees, float northDegrees)
        {
            var cos = Mathf.Max(Mathf.Cos(geo.y * Mathf.Deg2Rad), MinLatitudeCos);
            return new Vector2(geo.x + eastDegrees / cos, geo.y + northDegrees);
        }

        public static float RowStep(int index, int count, float spacing) => (index - (count - 1) / 2f) * spacing;

        public static float Distance(Vector2 a, Vector2 b) => Vector3.Angle(GlobeMath.ToSphere(a, 1f), GlobeMath.ToSphere(b, 1f));

        public static bool IsFree(Vector2 geo, IReadOnlyList<GeoZone> avoid)
        {
            if (avoid == null)
                return true;

            foreach (var zone in avoid)
            {
                if (zone.Contains(geo))
                    return false;
            }

            return true;
        }

        public static Rect Bounds(Vector2[] points)
        {
            var min = new Vector2(float.MaxValue, float.MaxValue);
            var max = new Vector2(float.MinValue, float.MinValue);
            foreach (var point in points)
            {
                min = Vector2.Min(min, point);
                max = Vector2.Max(max, point);
            }

            return Rect.MinMaxRect(min.x, min.y, max.x, max.y);
        }

        public static bool IsInland(GeoPolygon area, Vector2 geo, float marginDegrees)
        {
            if (!area.Contains(geo))
                return false;

            var points = area.Points;
            for (int i = 0, j = points.Length - 1; i < points.Length; j = i++)
            {
                if (SegmentDistance(geo, points[j], points[i]) < marginDegrees)
                    return false;
            }

            return true;
        }

        public static List<Vector2> Scatter(GeoPolygon area, int count, System.Random random, IReadOnlyList<GeoZone> avoid, float spacingDegrees, float marginDegrees, int attempts)
        {
            var result = new List<Vector2>(count);
            if (area == null || area.Points.Length < 3 || count <= 0)
                return result;

            var bounds = Bounds(area.Points);
            for (var attempt = 0; attempt < attempts && result.Count < count; attempt++)
            {
                var candidate = new Vector2(
                    Mathf.Lerp(bounds.xMin, bounds.xMax, (float)random.NextDouble()),
                    Mathf.Lerp(bounds.yMin, bounds.yMax, (float)random.NextDouble()));
                if (IsInland(area, candidate, marginDegrees) && IsFree(candidate, avoid) && IsSpaced(candidate, result, spacingDegrees))
                    result.Add(candidate);
            }

            return result;
        }

        public static float SegmentDistance(Vector2 geo, Vector2 a, Vector2 b)
        {
            var cos = Mathf.Cos(geo.y * Mathf.Deg2Rad);
            var p = new Vector2(Mathf.DeltaAngle(geo.x, a.x) * cos, a.y - geo.y);
            var q = new Vector2(Mathf.DeltaAngle(geo.x, b.x) * cos, b.y - geo.y);
            var segment = q - p;
            var t = segment.sqrMagnitude > 0f ? Mathf.Clamp01(-Vector2.Dot(p, segment) / segment.sqrMagnitude) : 0f;
            return (p + segment * t).magnitude;
        }

        private static bool IsSpaced(Vector2 candidate, List<Vector2> placed, float spacingDegrees)
        {
            foreach (var point in placed)
            {
                if (Distance(candidate, point) < spacingDegrees)
                    return false;
            }

            return true;
        }
    }
}
