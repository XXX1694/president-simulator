using System;
using UnityEngine;

namespace PresidentSimulator.Technology
{
    [Serializable]
    public sealed class TechProgress
    {
        [field: SerializeField] public string TechId { get; set; }
        [field: SerializeField] public float Points { get; set; }
    }
}
