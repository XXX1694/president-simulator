using System;
using System.Collections.Generic;
using PresidentSimulator.Simulation;
using UnityEngine;

namespace PresidentSimulator.Records
{
    [Serializable]
    public sealed class RecordBook
    {
        [field: SerializeField] public List<RecordEntry> Entries { get; set; } = new();

        public RecordEntry Find(string countryId, Difficulty difficulty)
        {
            return Entries.Find(entry => entry.CountryId == countryId && entry.Difficulty == difficulty);
        }

        public bool Register(GameState state)
        {
            if (state.Outcome != GameOutcome.Reelected)
                return false;

            var entry = Find(state.CountryId, state.Difficulty);
            if (entry == null)
            {
                entry = new RecordEntry { CountryId = state.CountryId, Difficulty = state.Difficulty };
                Entries.Add(entry);
            }

            entry.Wins++;
            if (state.ElectionResult <= entry.BestApproval)
                return false;

            entry.BestApproval = state.ElectionResult;
            return true;
        }
    }
}
