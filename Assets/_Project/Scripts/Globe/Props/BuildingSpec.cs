using UnityEngine;

namespace PresidentSimulator.Globe
{
    public readonly struct BuildingSpec
    {
        public BuildingSpec(Vector2 position, Vector2 size, float height, bool tower)
        {
            Position = position;
            Size = size;
            Height = height;
            Tower = tower;
        }

        public Vector2 Position { get; }
        public Vector2 Size { get; }
        public float Height { get; }
        public bool Tower { get; }

        public float Reach => Position.magnitude + Size.magnitude * 0.5f;
    }
}
