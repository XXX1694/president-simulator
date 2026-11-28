using System;
using UnityEngine;

namespace PresidentSimulator.Journal
{
    [Serializable]
    public sealed class JournalEntry
    {
        [field: SerializeField] public int Month { get; set; }
        [field: SerializeField] public JournalKind Kind { get; set; }
        [field: SerializeField] public string Text { get; set; }
    }
}
