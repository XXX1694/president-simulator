using System.Collections.Generic;
using PresidentSimulator.World;
using UnityEngine;

namespace PresidentSimulator.Globe
{
    public static class ArmyDisplayRules
    {
        private const float SouthBearing = 180f;
        private const float FullTurn = 360f;
        private static readonly float[] Rings = { 1f, 1.4f, 0.7f };

        public static int Vehicles(float army, float armyPerVehicle, Vector2Int range) => BorderPostRules.Count(army, armyPerVehicle, range);

        public static int Patrols(float army, Vector2 thresholds) => (army >= thresholds.x ? 1 : 0) + (army >= thresholds.y ? 1 : 0);

        public static Vector2 Direction(Vector2 from, Vector2 to)
        {
            var east = Mathf.DeltaAngle(from.x, to.x) * Mathf.Cos(from.y * Mathf.Deg2Rad);
            var direction = new Vector2(east, to.y - from.y);
            return direction.sqrMagnitude > Mathf.Epsilon ? direction.normalized : Vector2.down;
        }

        public static Vector2 Slot(Vector2 site, Vector2 forward, int index, int count, float spacing, float ahead)
        {
            var right = new Vector2(forward.y, -forward.x);
            var offset = right * GeoScatter.RowStep(index, count, spacing) + forward * ahead;
            return GeoScatter.Offset(site, offset.x, offset.y);
        }

        public static Vector2 Orbit(Vector2 center, float radiusDegrees, float bearingDegrees)
        {
            var bearing = bearingDegrees * Mathf.Deg2Rad;
            return GeoScatter.Offset(center, Mathf.Sin(bearing) * radiusDegrees, Mathf.Cos(bearing) * radiusDegrees);
        }

        public static bool TryClosest(IReadOnlyList<Vector2> candidates, Vector2 aim, out Vector2 closest)
        {
            closest = default;
            var best = float.MaxValue;
            foreach (var candidate in candidates)
            {
                var distance = GeoScatter.Distance(candidate, aim);
                if (distance >= best)
                    continue;

                best = distance;
                closest = candidate;
            }

            return best < float.MaxValue;
        }

        public static Vector2 BaseSite(GeoPolygon outline, Vector2 capital, float distance, int tries, float margin, IReadOnlyList<GeoZone> avoid)
        {
            var step = FullTurn / Mathf.Max(tries, 1);
            foreach (var ring in Rings)
            {
                for (var i = 0; i < tries; i++)
                {
                    var turn = (i + 1) / 2 * step * (i % 2 == 0 ? 1f : -1f);
                    var site = Orbit(capital, distance * ring, SouthBearing + turn);
                    if (outline == null || (GeoScatter.IsInland(outline, site, margin) && GeoScatter.IsFree(site, avoid)))
                        return site;
                }
            }

            return Orbit(capital, distance, SouthBearing);
        }

        public static float March(float elapsed, float seconds) => Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(elapsed / Mathf.Max(seconds, Mathf.Epsilon)));

        public static bool ParadeShown(int lastParadeMonth, int month) => lastParadeMonth >= 0 && lastParadeMonth == month;
    }
}
