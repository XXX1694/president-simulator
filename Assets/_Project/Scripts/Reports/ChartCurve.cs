using System.Collections.Generic;
using UnityEngine;

namespace PresidentSimulator.Reports
{
    public static class ChartCurve
    {
        private const float MaxTangentSquare = 9f;
        private const float TangentLimit = 3f;
        private const float Half = 0.5f;

        public static List<Vector2> Smooth(IReadOnlyList<Vector2> points, int steps)
        {
            var result = new List<Vector2>();
            var count = points.Count;
            if (count < 3 || steps < 2)
            {
                for (var i = 0; i < count; i++)
                    result.Add(points[i]);
                return result;
            }

            var tangents = Tangents(points);
            for (var i = 0; i < count - 1; i++)
            {
                var start = points[i];
                var end = points[i + 1];
                var width = end.x - start.x;
                for (var step = 0; step < steps; step++)
                {
                    var t = step / (float)steps;
                    result.Add(new Vector2(start.x + width * t, Hermite(start.y, end.y, tangents[i] * width, tangents[i + 1] * width, t)));
                }
            }

            result.Add(points[count - 1]);
            return result;
        }

        public static List<Vector2> Cut(IReadOnlyList<Vector2> points, float limit)
        {
            var result = new List<Vector2>();
            for (var i = 0; i < points.Count; i++)
            {
                if (points[i].x <= limit)
                {
                    result.Add(points[i]);
                    continue;
                }

                if (i > 0)
                {
                    var previous = points[i - 1];
                    var t = Mathf.InverseLerp(previous.x, points[i].x, limit);
                    result.Add(Vector2.Lerp(previous, points[i], t));
                }

                break;
            }

            return result;
        }

        private static float[] Tangents(IReadOnlyList<Vector2> points)
        {
            var count = points.Count;
            var slopes = new float[count - 1];
            for (var i = 0; i < count - 1; i++)
            {
                var width = points[i + 1].x - points[i].x;
                slopes[i] = width > 0f ? (points[i + 1].y - points[i].y) / width : 0f;
            }

            var tangents = new float[count];
            tangents[0] = slopes[0];
            tangents[count - 1] = slopes[count - 2];
            for (var i = 1; i < count - 1; i++)
                tangents[i] = slopes[i - 1] * slopes[i] <= 0f ? 0f : (slopes[i - 1] + slopes[i]) * Half;

            for (var i = 0; i < count - 1; i++)
            {
                if (Mathf.Approximately(slopes[i], 0f))
                {
                    tangents[i] = 0f;
                    tangents[i + 1] = 0f;
                    continue;
                }

                var a = tangents[i] / slopes[i];
                var b = tangents[i + 1] / slopes[i];
                var square = a * a + b * b;
                if (square <= MaxTangentSquare)
                    continue;

                var scale = TangentLimit / Mathf.Sqrt(square);
                tangents[i] = scale * a * slopes[i];
                tangents[i + 1] = scale * b * slopes[i];
            }

            return tangents;
        }

        private static float Hermite(float start, float end, float startTangent, float endTangent, float t)
        {
            var square = t * t;
            var cube = square * t;
            return (2f * cube - 3f * square + 1f) * start
                   + (cube - 2f * square + t) * startTangent
                   + (-2f * cube + 3f * square) * end
                   + (cube - square) * endTangent;
        }
    }
}
