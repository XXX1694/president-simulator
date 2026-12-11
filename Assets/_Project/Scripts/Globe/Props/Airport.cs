using System.Collections.Generic;
using UnityEngine;

namespace PresidentSimulator.Globe
{
    public readonly struct Airport
    {
        public Airport(string id, Vector2 position, IReadOnlyList<string> neighbors)
        {
            Id = id;
            Position = position;
            Neighbors = neighbors;
        }

        public string Id { get; }
        public Vector2 Position { get; }
        public IReadOnlyList<string> Neighbors { get; }
    }
}
