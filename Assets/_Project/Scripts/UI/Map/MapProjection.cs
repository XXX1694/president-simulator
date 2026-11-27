using UnityEngine;

namespace PresidentSimulator.UI.Map
{
    public readonly struct MapProjection
    {
        private readonly Rect _bounds;
        private readonly float _pixelsPerDegree;
        private readonly float _lonScale;

        public MapProjection(Rect bounds, float pixelsPerDegree)
        {
            _bounds = bounds;
            _pixelsPerDegree = pixelsPerDegree;
            _lonScale = Mathf.Cos(bounds.center.y * Mathf.Deg2Rad);
        }

        public Vector2 Size => new(_bounds.width * _lonScale * _pixelsPerDegree, _bounds.height * _pixelsPerDegree);

        public Vector2 ToLocal(Vector2 geo)
        {
            var center = _bounds.center;
            return new Vector2((geo.x - center.x) * _lonScale * _pixelsPerDegree, (geo.y - center.y) * _pixelsPerDegree);
        }

        public Vector2 ToGeo(Vector2 local)
        {
            var center = _bounds.center;
            return new Vector2(center.x + local.x / (_lonScale * _pixelsPerDegree), center.y + local.y / _pixelsPerDegree);
        }
    }
}
