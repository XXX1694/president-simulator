using PresidentSimulator.World;
using UnityEngine;
using UnityEngine.UI;

namespace PresidentSimulator.UI.Map
{
    public sealed class MapGrid : MaskableGraphic
    {
        [SerializeField] private MapDefinition _map;
        [SerializeField, Min(1f)] private float _pixelsPerDegree = 100f;
        [SerializeField, Min(0.1f)] private float _lineWidth = 1.5f;

        public void Configure(MapDefinition map, float pixelsPerDegree)
        {
            _map = map;
            _pixelsPerDegree = pixelsPerDegree;
            SetVerticesDirty();
        }

        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();
            if (_map == null || _map.GridStepDegrees <= 0f)
                return;

            var projection = new MapProjection(_map.Bounds, _pixelsPerDegree);
            var bounds = _map.Bounds;
            var step = _map.GridStepDegrees;
            for (var lon = Mathf.Ceil(bounds.xMin / step) * step; lon <= bounds.xMax; lon += step)
                AddLine(vh, projection.ToLocal(new Vector2(lon, bounds.yMin)), projection.ToLocal(new Vector2(lon, bounds.yMax)));
            for (var lat = Mathf.Ceil(bounds.yMin / step) * step; lat <= bounds.yMax; lat += step)
                AddLine(vh, projection.ToLocal(new Vector2(bounds.xMin, lat)), projection.ToLocal(new Vector2(bounds.xMax, lat)));
        }

        private void AddLine(VertexHelper vh, Vector2 from, Vector2 to)
        {
            var direction = (to - from).normalized;
            var offset = new Vector2(-direction.y, direction.x) * (_lineWidth * 0.5f);
            var start = vh.currentVertCount;
            vh.AddVert(from + offset, color, Vector4.zero);
            vh.AddVert(to + offset, color, Vector4.zero);
            vh.AddVert(to - offset, color, Vector4.zero);
            vh.AddVert(from - offset, color, Vector4.zero);
            vh.AddTriangle(start, start + 1, start + 2);
            vh.AddTriangle(start, start + 2, start + 3);
        }
    }
}
