using System;
using PresidentSimulator.Simulation;
using UnityEngine;

namespace PresidentSimulator.Records
{
    [Serializable]
    public sealed class RecordEntry
    {
        [field: SerializeField] public string CountryId { get; set; }
        [field: SerializeField] public Difficulty Difficulty { get; set; }
        [field: SerializeField] public float BestApproval { get; set; }
        [field: SerializeField] public int Wins { get; set; }
    }
}
