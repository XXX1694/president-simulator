using System;
using UnityEngine;

namespace PresidentSimulator.Globe
{
    [Serializable]
    public sealed class SeaLane
    {
        [SerializeField] private string _name;
        [SerializeField, Min(0)] private int _ships = 1;
        [SerializeField] private Vector2[] _points = Array.Empty<Vector2>();

        public SeaLane(string name, int ships, Vector2[] points)
        {
            _name = name;
            _ships = ships;
            _points = points;
        }

        public string Name => _name;
        public int Ships => _ships;
        public Vector2[] Points => _points;
    }
}
