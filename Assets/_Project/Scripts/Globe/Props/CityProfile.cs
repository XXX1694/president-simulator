using System;
using UnityEngine;

namespace PresidentSimulator.Globe
{
    [Serializable]
    public sealed class CityProfile
    {
        [SerializeField, Min(0.01f)] private float _smallGdpBillions = 10f;
        [SerializeField, Min(0.01f)] private float _largeGdpBillions = 4000f;
        [SerializeField] private Vector2Int _buildings = new(6, 20);
        [SerializeField] private Vector2 _radius = new(0.017f, 0.034f);
        [SerializeField, Min(0f)] private float _keepOut = 0.0055f;
        [SerializeField] private Vector2 _tallest = new(0.011f, 0.032f);
        [SerializeField, Min(0f)] private float _lowest = 0.0035f;
        [SerializeField] private Vector2 _footprint = new(0.0048f, 0.0085f);
        [SerializeField, Min(0f)] private float _gap = 0.0016f;
        [SerializeField, Range(0f, 1f)] private float _towerChance = 0.35f;
        [SerializeField, Min(1)] private int _attemptsPerBuilding = 40;

        public float SmallGdpBillions => _smallGdpBillions;
        public float LargeGdpBillions => _largeGdpBillions;
        public Vector2Int Buildings => _buildings;
        public Vector2 Radius => _radius;
        public float KeepOut => _keepOut;
        public Vector2 Tallest => _tallest;
        public float Lowest => _lowest;
        public Vector2 Footprint => _footprint;
        public float Gap => _gap;
        public float TowerChance => _towerChance;
        public int AttemptsPerBuilding => _attemptsPerBuilding;
    }
}
