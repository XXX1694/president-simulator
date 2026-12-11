using UnityEngine;

namespace PresidentSimulator.Globe
{
    public static class PropPath
    {
        public static Vector3 Flight(Vector2 from, Vector2 to, float t, float lift, float height)
        {
            var start = GlobeMath.ToSphere(from, 1f);
            var end = GlobeMath.ToSphere(to, 1f);
            var bulge = 4f * t * (1f - t);
            var climb = Mathf.Sqrt(bulge);
            return Vector3.Slerp(start, end, t).normalized * (1f + lift + height * climb);
        }

        public static Quaternion Facing(Vector3 position, Vector3 forward)
        {
            var up = position.normalized;
            var flat = Vector3.ProjectOnPlane(forward, up);
            if (flat.sqrMagnitude < Mathf.Epsilon)
                flat = Vector3.ProjectOnPlane(Vector3.up, up);
            return Quaternion.LookRotation(flat.normalized, up);
        }

        public static Quaternion Heading(Vector2 geo, float degrees)
        {
            var up = GlobeMath.ToSphere(geo, 1f);
            var north = Vector3.ProjectOnPlane(Vector3.up, up).normalized;
            return Quaternion.LookRotation(Quaternion.AngleAxis(degrees, up) * north, up);
        }

        public static float Appear(float t, float edge) => Mathf.SmoothStep(0f, 1f, t / edge) * Mathf.SmoothStep(0f, 1f, (1f - t) / edge);
    }
}
