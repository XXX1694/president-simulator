using System;
using System.Collections.Generic;
using PresidentSimulator.Simulation;

namespace PresidentSimulator.Journal
{
    public static class JournalRules
    {
        public const int MaxEntries = 60;

        public static void Add(GameState state, JournalKind kind, string text)
        {
            state.Journal.Insert(0, new JournalEntry { Month = state.Month, Kind = kind, Text = text });
            if (state.Journal.Count > MaxEntries)
                state.Journal.RemoveRange(MaxEntries, state.Journal.Count - MaxEntries);
        }

        public static List<JournalEntry> Latest(GameState state, int count)
        {
            return state.Journal.GetRange(0, Math.Min(Math.Max(0, count), state.Journal.Count));
        }
    }
}
