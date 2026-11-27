using System;
using PresidentSimulator.Simulation;
using UnityEngine;

namespace PresidentSimulator.Save
{
    [Serializable]
    public sealed class SaveFile
    {
        [field: SerializeField] public int Version { get; set; }
        [field: SerializeField] public string SavedAtUtc { get; set; }
        [field: SerializeField] public GameState State { get; set; }
    }
}
