using System;
using System.Collections.Generic;
using PresidentSimulator.Diplomacy;
using PresidentSimulator.Events;
using PresidentSimulator.Journal;
using PresidentSimulator.Society;
using PresidentSimulator.Technology;
using UnityEngine;

namespace PresidentSimulator.Simulation
{
    [Serializable]
    public sealed class GameState
    {
        public const int Never = -1;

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
        [field: SerializeField] public float ElectionResult { get; set; }
        [field: SerializeField] public string PendingEventId { get; set; }
        [field: SerializeField] public string LastEventId { get; set; }
        [field: SerializeField] public List<string> ResearchedTechIds { get; set; } = new();
        [field: SerializeField] public List<TechProgress> TechProgress { get; set; } = new();
        [field: SerializeField] public string ActiveTechId { get; set; }
        [field: SerializeField] public List<JournalEntry> Journal { get; set; } = new();
        [field: SerializeField] public List<string> EnactedLawIds { get; set; } = new();
        [field: SerializeField] public int LastLawMonth { get; set; } = Never;
        [field: SerializeField] public int LastArmyOrderMonth { get; set; } = Never;
        [field: SerializeField] public int LastRearmMonth { get; set; } = Never;
        [field: SerializeField] public int LastParadeMonth { get; set; } = Never;
        [field: SerializeField] public float Readiness { get; set; } = 50f;
        [field: SerializeField] public string DeployedCountryId { get; set; } = string.Empty;
        [field: SerializeField] public int LastDeployMonth { get; set; } = Never;
        [field: SerializeField] public double LoanDue { get; set; }
        [field: SerializeField] public int LoanDueMonth { get; set; } = Never;
        [field: SerializeField] public int LastIntelMonth { get; set; } = Never;
        [field: SerializeField] public float CrisisArmyBonus { get; set; }
        [field: SerializeField] public int CrisisBonusUntilMonth { get; set; } = Never;
        [field: SerializeField] public string ForecastEventId { get; set; }
        [field: SerializeField] public int ForecastEventMonth { get; set; } = Never;
        [field: SerializeField] public float Inflation { get; set; }
        [field: SerializeField] public float Unemployment { get; set; }
        [field: SerializeField] public List<GroupState> Groups { get; set; } = new();
        [field: SerializeField] public List<MonthRecord> History { get; set; } = new();
        [field: SerializeField] public float MarketIndex { get; set; }
        [field: SerializeField] public float ResourceShare { get; set; }
        [field: SerializeField] public List<ScheduledEvent> Scheduled { get; set; } = new();
        [field: SerializeField] public List<ScheduledEvent> EventLog { get; set; } = new();
        [field: SerializeField] public IndicatorSnapshot BeforeTurn { get; set; } = new();

        public bool IsOver => Outcome != GameOutcome.InProgress;
        public bool HasLoan => LoanDueMonth != Never;
        public bool IsDeployed => !string.IsNullOrEmpty(DeployedCountryId);
        public double Debt => Math.Max(0d, LoanDue - Treasury);
        public double DebtRatio => Gdp <= 0d ? 0d : Debt / Gdp;
    }
}
