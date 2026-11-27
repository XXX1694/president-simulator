using System.Collections.Generic;
using PresidentSimulator.World;
using UnityEngine;
using UnityEngine.UI;

namespace PresidentSimulator.UI.Map
{
    public abstract class GeoShape : MaskableGraphic
    {
        [SerializeField] private MapDefinition _map;
        [SerializeField, Min(1f)] private float _pixelsPerDegree = 100f;
        [SerializeField] private Color _fillColor = Color.gray;
        [SerializeField] private Color _outlineColor = Color.black;
        [SerializeField, Min(0f)] private float _outlineWidth = 2f;

        private readonly List<Vector2> _localPoints = new();

        protected MapDefinition Map => _map;
        protected abstract GeoPolygon Polygon { get; }
        public MapProjection Projection => new(_map != null ? _map.Bounds : new Rect(0f, 0f, 1f, 1f), _pixelsPerDegree);

        public void Configure(MapDefinition map, float pixelsPerDegree)
        {
            _map = map;
            _pixelsPerDegree = pixelsPerDegree;
            SetVerticesDirty();
        }

        public void SetColors(Color fill, Color outline, float outlineWidth)
        {
            _fillColor = fill;
            _outlineColor = outline;
            _outlineWidth = outlineWidth;
            SetVerticesDirty();
        }

        public bool ContainsGeo(Vector2 geo) => Polygon != null && Polygon.Contains(geo);

        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();
            var polygon = Polygon;
            if (_map == null || polygon?.Points == null || polygon.Points.Length < 3)
                return;

            var projection = Projection;
            _localPoints.Clear();
            foreach (var geo in polygon.Points)
                _localPoints.Add(projection.ToLocal(geo));

            AddFill(vh);
            if (_outlineWidth > 0f)
                AddOutline(vh);
        }

        private void AddFill(VertexHelper vh)
        {
            var start = vh.currentVertCount;
            foreach (var point in _localPoints)
                vh.AddVert(point, _fillColor, Vector4.zero);

            var triangles = PolygonTriangulator.Triangulate(_localPoints);
            for (var i = 0; i < triangles.Count; i += 3)
                vh.AddTriangle(start + triangles[i], start + triangles[i + 1], start + triangles[i + 2]);
        }

        private void AddOutline(VertexHelper vh)
        {
            var half = _outlineWidth * 0.5f;
            var count = _localPoints.Count;
            for (var i = 0; i < count; i++)
            {
                var previous = _localPoints[(i + count - 1) % count];
                var current = _localPoints[i];
                var next = _localPoints[(i + 1) % count];
                var normalIn = Normal(previous, current);
                var normalOut = Normal(current, next);
                var miter = (normalIn + normalOut).normalized;
                var length = Mathf.Min(half / Mathf.Max(0.3f, Vector2.Dot(miter, normalOut)), half * 3f);
                vh.AddVert(current + miter * length, _outlineColor, Vector4.zero);
                vh.AddVert(current - miter * length, _outlineColor, Vector4.zero);
            }

            var start = vh.currentVertCount - count * 2;
            for (var i = 0; i < count; i++)
            {
                var a = start + i * 2;
                var b = start + (i + 1) % count * 2;
                vh.AddTriangle(a, b, a + 1);
                vh.AddTriangle(b, b + 1, a + 1);
            }
        }

        private static Vector2 Normal(Vector2 from, Vector2 to)
        {
            var direction = (to - from).normalized;
            return new Vector2(-direction.y, direction.x);
        }
    }
}
