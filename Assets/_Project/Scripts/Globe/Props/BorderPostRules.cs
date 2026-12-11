using System.Collections.Generic;
using PresidentSimulator.World;
using UnityEngine;

namespace PresidentSimulator.Globe
{
    public static class BorderPostRules
    {
        public static int Count(float army, float armyPerPost, Vector2Int range)
        {
            var count = 1 + Mathf.FloorToInt(Mathf.Max(army, 0f) / Mathf.Max(armyPerPost, 1f));
            return Mathf.Clamp(count, range.x, range.y);
        }

        public static List<Vector2> Candidates(GeoPolygon own, IReadOnlyList<GeoPolygon> neighbors, float stepDegrees, float insetDegrees, float nearDegrees, IReadOnlyList<GeoZone> avoid)
        {
            var result = new List<Vector2>();
            if (own == null || own.Points.Length < 3)
                return result;

            var points = own.Points;
            var carried = 0f;
            for (var i = 0; i < points.Length; i++)
            {
                var a = points[i];
                var b = points[(i + 1) % points.Length];
                var length = GeoScatter.Distance(a, b);
                if (length <= 0f)
                    continue;

                for (var at = carried; at < length; at += stepDegrees)
                    TryAdd(own, neighbors, a, b, at / length, insetDegrees, nearDegrees, avoid, result);
                carried = Mathf.Repeat(carried - length, stepDegrees);
            }

            return result;
        }

        public static List<Vector2> Spread(List<Vector2> candidates, int count)
        {
            var chosen = new List<Vector2>(count);
            if (candidates.Count == 0 || count <= 0)
                return chosen;

            chosen.Add(candidates[0]);
            while (chosen.Count < count && chosen.Count < candidates.Count)
            {
                var best = -1;
                var bestDistance = -1f;
                for (var i = 0; i < candidates.Count; i++)
                {
                    var nearest = Nearest(candidates[i], chosen);
                    if (nearest > bestDistance)
                    {
                        bestDistance = nearest;
                        best = i;
                    }
                }

                if (bestDistance <= 0f)
                    break;
                chosen.Add(candidates[best]);
            }

            return chosen;
        }

        private static void TryAdd(GeoPolygon own, IReadOnlyList<GeoPolygon> neighbors, Vector2 a, Vector2 b, float t, float insetDegrees, float nearDegrees, IReadOnlyList<GeoZone> avoid, List<Vector2> result)
        {
            var edge = Vector2.Lerp(a, b, t);
            if (!NearAny(edge, neighbors, nearDegrees))
                return;

            var direction = new Vector2(Mathf.DeltaAngle(a.x, b.x) * Mathf.Cos(edge.y * Mathf.Deg2Rad), b.y - a.y).normalized;
            var normal = new Vector2(-direction.y, direction.x);
            for (var side = 1f; side >= -1f; side -= 2f)
            {
                var inset = GeoScatter.Offset(edge, normal.x * side * insetDegrees, normal.y * side * insetDegrees);
                if (!GeoScatter.IsInland(own, inset, insetDegrees * 0.5f) || !GeoScatter.IsFree(inset, avoid))
                    continue;

                result.Add(inset);
                return;
            }
        }

        private static bool NearAny(Vector2 geo, IReadOnlyList<GeoPolygon> neighbors, float nearDegrees)
        {
            if (neighbors == null || neighbors.Count == 0)
                return true;

            foreach (var neighbor in neighbors)
            {
                var points = neighbor.Points;
                for (int i = 0, j = points.Length - 1; i < points.Length; j = i++)
                {
                    if (GeoScatter.SegmentDistance(geo, points[j], points[i]) < nearDegrees)
                        return true;
                }
            }

            return false;
        }

        private static float Nearest(Vector2 geo, List<Vector2> chosen)
        {
            var nearest = float.MaxValue;
            foreach (var point in chosen)
                nearest = Mathf.Min(nearest, GeoScatter.Distance(geo, point));
            return nearest;
        }
    }
}
