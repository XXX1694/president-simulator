using UnityEngine;

namespace PresidentSimulator.Globe
{
    public static class GlobeMath
    {
        private const float MinLabelHeight = 0.01f;

        public static Vector3 ToSphere(Vector2 geo, float radius)
        {
            var lon = geo.x * Mathf.Deg2Rad;
            var lat = geo.y * Mathf.Deg2Rad;
            var cosLat = Mathf.Cos(lat);
            return new Vector3(cosLat * Mathf.Sin(lon), Mathf.Sin(lat), -cosLat * Mathf.Cos(lon)) * radius;
        }

        public static Vector2 ToGeo(Vector3 point)
        {
            var direction = point.normalized;
            var lat = Mathf.Asin(Mathf.Clamp(direction.y, -1f, 1f)) * Mathf.Rad2Deg;
            var lon = Mathf.Atan2(direction.x, -direction.z) * Mathf.Rad2Deg;
            return new Vector2(lon, lat);
        }

        public static float ZoomScale(float height, float referenceHeight, float exponent, Vector2 range)
        {
            var ratio = Mathf.Max(height, 0f) / Mathf.Max(referenceHeight, Mathf.Epsilon);
            return Mathf.Clamp(Mathf.Pow(ratio, exponent), range.x, range.y);
        }

        public static bool LabelVisible(float labelSize, float height, float threshold, bool isPlayer) => isPlayer || labelSize / Mathf.Max(height, MinLabelHeight) >= threshold;

        public static float ArcHeight(Vector2 from, Vector2 to, float heightPerRadian, Vector2 range)
        {
            var angle = Vector3.Angle(ToSphere(from, 1f), ToSphere(to, 1f)) * Mathf.Deg2Rad;
            return Mathf.Clamp(angle * heightPerRadian, range.x, range.y);
        }

        public static void Arc(Vector2 from, Vector2 to, float lift, float height, Vector3[] points)
        {
            var start = ToSphere(from, 1f);
            var end = ToSphere(to, 1f);
            var last = points.Length - 1;
            for (var i = 0; i <= last; i++)
            {
                var t = (float)i / last;
                var bulge = 4f * t * (1f - t);
                points[i] = Vector3.Slerp(start, end, t).normalized * (1f + lift + height * bulge);
            }
        }

        public static Quaternion SurfaceRotation(Vector2 geo)
        {
            var normal = ToSphere(geo, 1f);
            var north = Vector3.ProjectOnPlane(Vector3.up, normal).normalized;
            return Quaternion.LookRotation(-normal, north);
        }
    }
}
