using UnityEngine;

namespace PresidentSimulator.Globe
{
    public sealed class LanePath
    {
        private readonly Vector3[] _points;
        private readonly float[] _distances;

        public LanePath(Vector2[] geo)
        {
            _points = new Vector3[geo.Length];
            _distances = new float[geo.Length];
            for (var i = 0; i < geo.Length; i++)
            {
                _points[i] = GlobeMath.ToSphere(geo[i], 1f);
                if (i > 0)
                    _distances[i] = _distances[i - 1] + Vector3.Angle(_points[i - 1], _points[i]);
            }
        }

        public float Length => _distances.Length > 0 ? _distances[^1] : 0f;

        public Vector3 Sample(float travelled, out Vector3 forward, out float progress)
        {
            forward = Vector3.forward;
            progress = 0f;
            if (_points.Length == 0)
                return Vector3.up;

            if (_points.Length == 1 || Length <= 0f)
                return _points[0];

            var cycle = Mathf.Repeat(travelled, Length * 2f);
            var back = cycle > Length;
            var at = back ? Length * 2f - cycle : cycle;
            progress = at / Length;
            var segment = 1;
            while (segment < _distances.Length - 1 && _distances[segment] < at)
                segment++;

            var a = _points[segment - 1];
            var b = _points[segment];
            var span = _distances[segment] - _distances[segment - 1];
            var t = span > 0f ? (at - _distances[segment - 1]) / span : 0f;
            var position = Vector3.Slerp(a, b, t).normalized;
            var ahead = back ? a - b : b - a;
            forward = Vector3.ProjectOnPlane(ahead, position).normalized;
            return position;
        }
    }
}
