using System.Collections.Generic;
using PresidentSimulator.Diplomacy;
using PresidentSimulator.Events;
using PresidentSimulator.Journal;
using PresidentSimulator.Simulation;
using UnityEngine;

namespace PresidentSimulator.Intelligence
{
    public sealed class IntelRules
    {
        private const float MaxStat = 100f;
        private const int SeedMultiplier = 32452843;

        private readonly BalanceConfig _config;

        public IntelRules(BalanceConfig config)
        {
            _config = config;
        }

        public double Cost(GameState state, IntelOperation operation) => operation switch
        {
            IntelOperation.Forecast => state.Gdp * _config.ForecastCostShare,
            IntelOperation.CounterIntel => state.Gdp * _config.CounterIntelCostShare,
            IntelOperation.Influence => state.Gdp * _config.InfluenceCostShare,
            _ => 0d
        };

        public bool ActedThisMonth(GameState state) => state.LastIntelMonth == state.Month;

        public bool IsCounterIntelActive(GameState state) => EventRules.HasCrisisBonus(state);

        public bool HasForecast(GameState state) => !string.IsNullOrEmpty(state.ForecastEventId) && state.ForecastEventMonth > state.Month;

        public bool CanForecast(GameState state, IReadOnlyList<EventDefinition> deck)
        {
            return CanAct(state, IntelOperation.Forecast) && !HasForecast(state) && EventRules.Upcoming(state, deck, _config) != null;
        }

        public bool TryForecast(GameState state, IReadOnlyList<EventDefinition> deck)
        {
            if (!CanForecast(state, deck))
                return false;

            Pay(state, IntelOperation.Forecast);
            state.ForecastEventId = EventRules.Upcoming(state, deck, _config).Id;
            state.ForecastEventMonth = EventRules.NextEventMonth(state, _config);
            JournalRules.Add(state, JournalKind.Intelligence, JournalTexts.Forecast);
            return true;
        }

        public bool CanCounter(GameState state) => CanAct(state, IntelOperation.CounterIntel) && !IsCounterIntelActive(state);

        public bool TryCounter(GameState state)
        {
            if (!CanCounter(state))
                return false;

            Pay(state, IntelOperation.CounterIntel);
            state.CrisisArmyBonus = _config.CounterIntelArmyBonus;
            state.CrisisBonusUntilMonth = state.Month + _config.CounterIntelMonths;
            JournalRules.Add(state, JournalKind.Intelligence, JournalTexts.CounterIntel);
            return true;
        }

        public bool CanInfluence(GameState state, RelationState relation)
        {
            return relation != null && CanAct(state, IntelOperation.Influence) && relation.Value < DiplomacyRules.MaxRelation;
        }

        public bool WillBeExposed(GameState state)
        {
            var random = new System.Random(unchecked(state.Seed * SeedMultiplier + state.Month));
            return random.NextDouble() < _config.InfluenceExposureChance;
        }

        public IntelOutcome TryInfluence(GameState state, RelationState relation, string countryName)
        {
            if (!CanInfluence(state, relation))
                return IntelOutcome.Refused;

            var outcome = WillBeExposed(state) ? IntelOutcome.Exposed : IntelOutcome.Done;
            Pay(state, IntelOperation.Influence);
            if (outcome == IntelOutcome.Exposed)
            {
                DiplomacyRules.ChangeRelation(relation, -_config.ExposureRelationLoss);
                state.Approval = Mathf.Clamp(state.Approval - _config.ExposureApprovalLoss, 0f, MaxStat);
            }
            else
            {
                DiplomacyRules.ChangeRelation(relation, _config.InfluenceRelationGain);
            }

            JournalRules.Add(state, JournalKind.Intelligence, JournalTexts.Influence(countryName, outcome));
            return outcome;
        }

        private bool CanAct(GameState state, IntelOperation operation)
        {
            return !state.IsOver && !ActedThisMonth(state) && state.Treasury >= Cost(state, operation);
        }

        private void Pay(GameState state, IntelOperation operation)
        {
            state.Treasury -= Cost(state, operation);
            state.LastIntelMonth = state.Month;
        }
    }
}
