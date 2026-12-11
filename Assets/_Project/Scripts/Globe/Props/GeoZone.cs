using UnityEngine;

namespace PresidentSimulator.Globe
{
    public readonly struct GeoZone
    {
        public GeoZone(Vector2 center, float halfWidthDegrees, float halfHeightDegrees)
        {
            Center = center;
            HalfWidth = halfWidthDegrees;
            HalfHeight = halfHeightDegrees;
        }

        public Vector2 Center { get; }
        public float HalfWidth { get; }
        public float HalfHeight { get; }

        public static GeoZone Circle(Vector2 center, float radiusDegrees) => new(center, radiusDegrees, radiusDegrees);

        public bool Contains(Vector2 geo)
        {
            var east = Mathf.Abs(Mathf.DeltaAngle(Center.x, geo.x)) * Mathf.Cos(Center.y * Mathf.Deg2Rad);
            var north = Mathf.Abs(geo.y - Center.y);
            return east <= HalfWidth && north <= HalfHeight;
        }
    }
}
