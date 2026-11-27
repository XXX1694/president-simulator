using System;
using System.Collections.Generic;
using PresidentSimulator.Diplomacy;
using PresidentSimulator.Events;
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

        public TermSimulator(BalanceConfig config, IReadOnlyList<TechDefinition> techs, IReadOnlyList<EventDefinition> events)
        {
            _config = config;
            _techs = techs;
            _events = events;
            _resolver = new TurnResolver(config, techs);
            Diplomacy = new DiplomacyRules(config);
        }

        public DiplomacyRules Diplomacy { get; }
        public IReadOnlyList<TechDefinition> Techs => _techs;
        public BalanceConfig Config => _config;

        public GameState Run(GameState state, Action<GameState, TermSimulator> eachMonth, Func<EventDefinition, int> chooseEvent)
        {
            while (!state.IsOver)
            {
                eachMonth(state, this);
                _resolver.Advance(state);
                if (!EventRules.IsEventMonth(state, _config))
                    continue;

                var picked = EventRules.Pick(state, _events);
                if (picked != null)
                    EventRules.Apply(state, picked.Choices[chooseEvent(picked)], _config);
            }

            return state;
        }
    }
}
