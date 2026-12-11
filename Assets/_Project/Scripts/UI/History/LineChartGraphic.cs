using System.Collections.Generic;
using PresidentSimulator.Reports;
using UnityEngine;
using UnityEngine.UI;

namespace PresidentSimulator.UI
{
    public sealed class LineChartGraphic : MaskableGraphic
    {
        private const float MinMiter = 0.35f;
        private const float Half = 0.5f;
        private const int Bands = 3;
        private const int VerticesPerPoint = 4;

        [SerializeField, Min(0.5f)] private float _thickness = 3f;
        [SerializeField, Min(0f)] private float _feather = 1f;
        [SerializeField, Range(0f, 1f)] private float _fillAlpha = 0.16f;

        private readonly List<Vector2> _points = new();
        private float _baseline;
        private float _reveal = 1f;

        public float Reveal
        {
            get => _reveal;
            set
            {
                _reveal = Mathf.Clamp01(value);
                SetVerticesDirty();
            }
        }

        public void SetPoints(IReadOnlyList<Vector2> points, float baseline)
        {
            _points.Clear();
            _points.AddRange(points);
            _baseline = baseline;
            SetVerticesDirty();
        }

        protected override void OnPopulateMesh(VertexHelper helper)
        {
            helper.Clear();
            if (_points.Count < 2)
                return;

            var limit = Mathf.Lerp(_points[0].x, _points[^1].x, _reveal);
            var visible = ChartCurve.Cut(_points, limit);
            if (visible.Count < 2)
                return;

            var rect = rectTransform.rect;
            var positions = new List<Vector2>(visible.Count);
            foreach (var point in visible)
                positions.Add(new Vector2(rect.xMin + point.x * rect.width, rect.yMin + point.y * rect.height));

            AddFill(helper, positions, rect.yMin + _baseline * rect.height, rect.height);
            AddLine(helper, positions);
        }

        private void AddFill(VertexHelper helper, List<Vector2> positions, float baseline, float height)
        {
            var bottom = WithAlpha(0f);
            for (var i = 0; i < positions.Count - 1; i++)
            {
                var start = helper.currentVertCount;
                helper.AddVert(positions[i], FillColor(positions[i].y, baseline, height), Vector4.zero);
                helper.AddVert(positions[i + 1], FillColor(positions[i + 1].y, baseline, height), Vector4.zero);
                helper.AddVert(new Vector2(positions[i + 1].x, baseline), bottom, Vector4.zero);
                helper.AddVert(new Vector2(positions[i].x, baseline), bottom, Vector4.zero);
                helper.AddTriangle(start, start + 1, start + 2);
                helper.AddTriangle(start, start + 2, start + 3);
            }
        }

        private Color32 FillColor(float y, float baseline, float height)
        {
            var share = height > 0f ? Mathf.Clamp01(Mathf.Abs(y - baseline) / height) : 0f;
            return WithAlpha(color.a * _fillAlpha * share);
        }

        private void AddLine(VertexHelper helper, List<Vector2> positions)
        {
            var solid = WithAlpha(color.a);
            var clear = WithAlpha(0f);
            var half = _thickness * Half;
            var outer = half + _feather;
            var first = helper.currentVertCount;
            for (var i = 0; i < positions.Count; i++)
            {
                var normal = Normal(positions, i, out var stretch);
                helper.AddVert(positions[i] + normal * (outer * stretch), clear, Vector4.zero);
                helper.AddVert(positions[i] + normal * (half * stretch), solid, Vector4.zero);
                helper.AddVert(positions[i] - normal * (half * stretch), solid, Vector4.zero);
                helper.AddVert(positions[i] - normal * (outer * stretch), clear, Vector4.zero);
            }

            for (var i = 0; i < positions.Count - 1; i++)
            {
                var a = first + i * VerticesPerPoint;
                var b = a + VerticesPerPoint;
                for (var band = 0; band < Bands; band++)
                {
                    helper.AddTriangle(a + band, b + band, b + band + 1);
                    helper.AddTriangle(a + band, b + band + 1, a + band + 1);
                }
            }
        }

        private static Vector2 Normal(List<Vector2> positions, int index, out float stretch)
        {
            var before = index > 0 ? (positions[index] - positions[index - 1]).normalized : Vector2.zero;
            var after = index < positions.Count - 1 ? (positions[index + 1] - positions[index]).normalized : Vector2.zero;
            var direction = (before + after).normalized;
            if (direction == Vector2.zero)
                direction = after != Vector2.zero ? after : before;

            var normal = new Vector2(-direction.y, direction.x);
            var edge = after != Vector2.zero ? after : before;
            var edgeNormal = new Vector2(-edge.y, edge.x);
            stretch = 1f / Mathf.Max(MinMiter, Vector2.Dot(normal, edgeNormal));
            return normal;
        }

        private Color32 WithAlpha(float alpha)
        {
            var tinted = color;
            tinted.a = alpha;
            return tinted;
        }
    }
}
