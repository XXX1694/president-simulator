using System;
using UnityEngine;

namespace PresidentSimulator.Globe
{
    [Serializable]
    public sealed class PropShadow
    {
        [SerializeField, Min(1f)] private float _spread = 1.7f;
        [SerializeField, Range(0f, 1f)] private float _strength = 0.8f;
        [SerializeField, Min(0f)] private float _lift = 0.0003f;
        [SerializeField, Min(0f)] private float _reach = 0.9f;
        [SerializeField] private Vector2 _direction = new(0.6f, -0.8f);

        public float Spread => _spread;
        public float Strength => _strength;
        public float Lift => _lift;
        public float Reach => _reach;
        public Vector2 Direction => _direction.normalized;

        public Vector2 Offset(float height) => Direction * height * _reach;

        public Vector2 Size(Vector2 footprint, float height)
        {
            var offset = Offset(height);
            return footprint * _spread + new Vector2(Mathf.Abs(offset.x), Mathf.Abs(offset.y));
        }
    }
}
