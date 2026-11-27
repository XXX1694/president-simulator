using System;
using UnityEngine;

namespace PresidentSimulator.Diplomacy
{
    [Serializable]
    public sealed class RelationState
    {
        public const int NeverActed = -1;

        [field: SerializeField] public string CountryId { get; set; }
        [field: SerializeField] public int Value { get; set; }
        [field: SerializeField] public bool HasTrade { get; set; }
        [field: SerializeField] public bool HasSecurity { get; set; }
        [field: SerializeField] public int LastActionMonth { get; set; } = NeverActed;
    }
}
