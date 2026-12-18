using System;
using UnityEngine;

namespace PresidentSimulator.Globe
{
    [Serializable]
    public sealed class CityProfile
    {
        [SerializeField, Min(0.01f)] private float _smallGdpBillions = 10f;
        [SerializeField, Min(0.01f)] private float _largeGdpBillions = 4000f;
        [SerializeField] private Vector2Int _buildings = new(7, 24);
        [SerializeField] private Vector2 _radius = new(0.042f, 0.062f);
        [SerializeField, Min(0f)] private float _keepOut = 0.013f;
        [SerializeField, Min(0f)] private float _frontLane = 0.014f;
        [SerializeField] private Vector2 _tallest = new(0.014f, 0.036f);
        [SerializeField, Min(0f)] private float _lowest = 0.0045f;
        [SerializeField] private Vector2 _footprint = new(0.0072f, 0.0098f);
        [SerializeField, Min(0f)] private float _gap = 0.0008f;
        [SerializeField, Range(0f, 1f)] private float _towerChance = 0.35f;
        [SerializeField, Min(0.001f)] private float _cell = 0.0106f;
        [SerializeField] private float _coreShift = 0.008f;
        [SerializeField, Min(0f)] private float _blockRatio = 0.9f;
        [SerializeField] private Vector2 _stretch = new(0.8f, 1.5f);

        public float SmallGdpBillions => _smallGdpBillions;
        public float LargeGdpBillions => _largeGdpBillions;
        public Vector2Int Buildings => _buildings;
        public Vector2 Radius => _radius;
        public float KeepOut => _keepOut;
        public float FrontLane => _frontLane;
        public Vector2 Tallest => _tallest;
        public float Lowest => _lowest;
        public Vector2 Footprint => _footprint;
        public float Gap => _gap;
        public float TowerChance => _towerChance;
        public float Cell => _cell;
        public float CoreShift => _coreShift;
        public float BlockRatio => _blockRatio;
        public Vector2 Stretch => _stretch;
    }
}
