using System;
using System.Collections.Generic;
using PresidentSimulator.Diplomacy;
using PresidentSimulator.Technology;
using UnityEngine;

namespace PresidentSimulator.Simulation
{
    [Serializable]
    public sealed class GameState
    {
        [field: SerializeField] public string CountryId { get; set; }
        [field: SerializeField] public Difficulty Difficulty { get; set; } = Difficulty.Normal;
        [field: SerializeField] public int LastPressureMonth { get; set; } = RelationState.NeverActed;
        [field: SerializeField] public int Seed { get; set; }
        [field: SerializeField] public int Month { get; set; }
        [field: SerializeField] public double Gdp { get; set; }
        [field: SerializeField] public double Treasury { get; set; }
        [field: SerializeField] public float Approval { get; set; }
        [field: SerializeField] public float Army { get; set; }
        [field: SerializeField] public float LastAnnualGrowth { get; set; }
        [field: SerializeField] public Policy Policy { get; set; } = new();
        [field: SerializeField] public GameOutcome Outcome { get; set; }
        [field: SerializeField] public List<RelationState> Relations { get; set; } = new();
        [field: SerializeField] public string PromiseId { get; set; }
        [field: SerializeField] public double StartGdp { get; set; }
        [field: SerializeField] public float PromiseEffect { get; set; }
        [field: SerializeField] public string PendingEventId { get; set; }
        [field: SerializeField] public string LastEventId { get; set; }
        [field: SerializeField] public List<string> ResearchedTechIds { get; set; } = new();
        [field: SerializeField] public List<TechProgress> TechProgress { get; set; } = new();
        [field: SerializeField] public string ActiveTechId { get; set; }

        public bool IsOver => Outcome != GameOutcome.InProgress;
        public double DebtRatio => Gdp <= 0d ? 0d : Math.Max(0d, -Treasury) / Gdp;
    }
}
