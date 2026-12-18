using System.Collections.Generic;
using PresidentSimulator.Diplomacy;
using PresidentSimulator.Economy;
using PresidentSimulator.Events;
using PresidentSimulator.Journal;
using PresidentSimulator.Simulation;
using PresidentSimulator.Society;
using PresidentSimulator.Technology;

namespace PresidentSimulator.Save
{
    public static class SaveMigrator
    {
        public const int OldestSupportedVersion = 6;
        private const int SectionsVersion = 7;
        private const int SocietyVersion = 8;
        private const int WorldVersion = 9;
        private const int BudgetHistoryVersion = 10;
        private const int ReadinessVersion = 11;
        private const float LegacyReadiness = 50f;

        public static bool TryUpgrade(SaveFile file, int currentVersion)
        {
            if (file?.State == null || file.Version < OldestSupportedVersion || file.Version > currentVersion)
                return false;

            if (file.Version < SectionsVersion)
                AddSections(file.State);
            if (file.Version < SocietyVersion)
                AddSociety(file.State);
            if (file.Version < WorldVersion)
                AddWorld(file.State);

            Repair(file.State);
            if (file.Version < BudgetHistoryVersion)
                AddBudgetHistory(file.State);
            if (file.Version < ReadinessVersion)
                AddReadiness(file.State);
            file.Version = currentVersion;
            return true;
        }

        private static void Repair(GameState state)
        {
            state.Policy ??= new Policy();
            state.Relations ??= new List<RelationState>();
            state.ResearchedTechIds ??= new List<string>();
            state.TechProgress ??= new List<TechProgress>();
            state.Journal ??= new List<JournalEntry>();
            state.EnactedLawIds ??= new List<string>();
            state.Groups ??= new List<GroupState>();
            state.History ??= new List<MonthRecord>();
            state.Scheduled ??= new List<ScheduledEvent>();
            state.EventLog ??= new List<ScheduledEvent>();
            state.BeforeTurn ??= new IndicatorSnapshot();
            state.DeployedCountryId ??= string.Empty;
            FillMissingTaxRates(state);
        }

        private static void FillMissingTaxRates(GameState state)
        {
            foreach (var record in state.History)
            {
                if (record != null && record.TaxRate <= 0f)
                    record.TaxRate = state.Policy.TaxRate;
            }
        }

        private static void AddReadiness(GameState state)
        {
            state.Readiness = LegacyReadiness;
            state.DeployedCountryId = string.Empty;
            state.LastDeployMonth = GameState.Never;
            state.LastParadeMonth = GameState.Never;
        }

        private static void AddSections(GameState state)
        {
            state.Journal = new List<JournalEntry>();
            state.EnactedLawIds = new List<string>();
            state.LastLawMonth = GameState.Never;
            state.LastArmyOrderMonth = GameState.Never;
            state.LastRearmMonth = GameState.Never;
            state.LoanDue = 0d;
            state.LoanDueMonth = GameState.Never;
            state.LastIntelMonth = GameState.Never;
            state.CrisisArmyBonus = 0f;
            state.CrisisBonusUntilMonth = GameState.Never;
            state.ForecastEventId = string.Empty;
            state.ForecastEventMonth = GameState.Never;
        }

        private static void AddWorld(GameState state)
        {
            state.MarketIndex = 0f;
            state.ResourceShare = 0f;
            state.Scheduled = new List<ScheduledEvent>();
            state.EventLog = new List<ScheduledEvent>();
        }

        private static void AddBudgetHistory(GameState state)
        {
            var gap = MacroRules.BudgetGap(state, 0f);
            foreach (var record in state.History)
            {
                record.BudgetGap = gap;
                record.TaxRate = state.Policy.TaxRate;
            }
        }

        private static void AddSociety(GameState state)
        {
            state.Inflation = 0f;
            state.Unemployment = 0f;
            state.Groups = new List<GroupState>();
            state.History = new List<MonthRecord>();
        }
    }
}
