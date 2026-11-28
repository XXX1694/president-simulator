using System;
using UnityEngine;

namespace PresidentSimulator.Society
{
    [Serializable]
    public sealed class GroupState
    {
        [field: SerializeField] public string GroupId { get; set; }
        [field: SerializeField] public float Offset { get; set; }
        [field: SerializeField] public float Lean { get; set; }
        [field: SerializeField] public GroupMood Mood { get; set; }
    }
}
