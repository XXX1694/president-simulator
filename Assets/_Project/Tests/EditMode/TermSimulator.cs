using System;
using System.Collections.Generic;
using PresidentSimulator.Diplomacy;
using PresidentSimulator.Events;
using PresidentSimulator.Promises;
using PresidentSimulator.Simulation;
using PresidentSimulator.Technology;

namespace PresidentSimulator.Tests
{
    public sealed class TermSimulator
    {
        private readonly BalanceConfig _config;
        private readonly IReadOnlyList<TechDefinition> _techs;
        private readonly IReadOnlyList<EventDefinition> _events;
        private readonly TurnResolver _resolver;
        private readonly IReadOnlyList<PromiseDefinition> _promises;
        private readonly Func<string, LeaderTemperament> _temperamentOf;

        public TermSimulator(BalanceConfig config, IReadOnlyList<TechDefinition> techs, IReadOnlyList<EventDefinition> events, IReadOnlyList<PromiseDefinition> promises, Func<string, LeaderTemperament> temperamentOf)
        {
            _config = config;
            _techs = techs;
            _events = events;
            _promises = promises;
            _temperamentOf = temperamentOf;
            _resolver = new TurnResolver(config, techs, promises);
            Diplomacy = new DiplomacyRules(config);
        }

        public DiplomacyRules Diplomacy { get; }
        public IReadOnlyList<TechDefinition> Techs => _techs;
        public BalanceConfig Config => _config;

        public bool Do(GameState state, RelationState relation, DiplomaticAction action)
        {
            return Diplomacy.TryDo(state, relation, action, _temperamentOf(relation.CountryId));
        }

        public GameState Run(GameState state, Action<GameState, TermSimulator> eachMonth, Func<GameState, EventDefinition, int> chooseEvent)
        {
            if (PromiseRules.NeedsChoice(state, _promises))
                state.PromiseId = PromiseRules.Offer(state, _promises)[0].Id;

            while (!state.IsOver)
            {
                eachMonth(state, this);
                _resolver.Advance(state);
                if (!EventRules.IsEventMonth(state, _config))
                    continue;

                var picked = EventRules.Pick(state, _events);
                if (picked != null)
                    EventRules.Apply(state, picked.Choices[chooseEvent(state, picked)], _config);
            }

            return state;
        }
    }
}
