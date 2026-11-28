using System;
using UnityEngine;

namespace PresidentSimulator.Events
{
    [Serializable]
    public sealed class ScheduledEvent
    {
        [field: SerializeField] public string EventId { get; set; }
        [field: SerializeField] public int Month { get; set; }
    }
}
