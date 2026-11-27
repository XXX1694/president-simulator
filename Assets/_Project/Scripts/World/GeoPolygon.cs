using System;
using UnityEngine;

namespace PresidentSimulator.World
{
    [Serializable]
    public sealed class GeoPolygon
    {
        [SerializeField] private string _name;
        [SerializeField] private Vector2[] _points = Array.Empty<Vector2>();

        public GeoPolygon(string name, Vector2[] points)
        {
            _name = name;
            _points = points;
        }

        public string Name => _name;
        public Vector2[] Points => _points;

        public bool Contains(Vector2 geo)
        {
            var inside = false;
            for (int i = 0, j = _points.Length - 1; i < _points.Length; j = i++)
            {
                var a = _points[i];
                var b = _points[j];
                var crosses = (a.y > geo.y) != (b.y > geo.y);
                if (crosses && geo.x < (b.x - a.x) * (geo.y - a.y) / (b.y - a.y) + a.x)
                    inside = !inside;
            }

            return inside;
        }
    }
}
