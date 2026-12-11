using System;
using UnityEngine;

namespace PresidentSimulator.Globe
{
    [Serializable]
    public sealed class FlightWeights
    {
        [SerializeField, Min(0f)] private float _neighbor = 1f;
        [SerializeField, Min(0f)] private float _player = 1.5f;
        [SerializeField, Min(0f)] private float _partner = 4f;
        [SerializeField, Min(1f)] private float _maxDegrees = 45f;

        public float Neighbor => _neighbor;
        public float Player => _player;
        public float Partner => _partner;
        public float MaxDegrees => _maxDegrees;
    }
}
