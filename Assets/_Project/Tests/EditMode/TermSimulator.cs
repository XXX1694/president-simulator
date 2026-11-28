using System;
using System.Collections.Generic;
using PresidentSimulator.Diplomacy;
using PresidentSimulator.Economy;
using PresidentSimulator.Events;
using PresidentSimulator.Intelligence;
using PresidentSimulator.Laws;
using PresidentSimulator.Military;
using PresidentSimulator.Promises;
using PresidentSimulator.Simulation;
using PresidentSimulator.Society;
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
        private readonly IReadOnlyList<LawDefinition> _laws;

        public TermSimulator(BalanceConfig config, IReadOnlyList<TechDefinition> techs, IReadOnlyList<EventDefinition> events, IReadOnlyList<PromiseDefinition> promises, Func<string, LeaderTemperament> temperamentOf, IReadOnlyList<LawDefinition> laws = null, IReadOnlyList<SocialGroupDefinition> groups = null)
        {
            _config = config;
            _techs = techs;
            _events = events;
            _promises = promises;
            _temperamentOf = temperamentOf;
            _laws = laws;
            _resolver = new TurnResolver(config, techs, promises, laws, groups);
            Diplomacy = new DiplomacyRules(config);
            Army = new ArmyRules(config);
            Loans = new LoanRules(config);
            Intel = new IntelRules(config);
        }

        public DiplomacyRules Diplomacy { get; }
        public ArmyRules Army { get; }
        public LoanRules Loans { get; }
        public IntelRules Intel { get; }
        public IReadOnlyList<LawDefinition> Laws => _laws;
        public IReadOnlyList<EventDefinition> Events => _events;
        public IReadOnlyList<TechDefinition> Techs => _techs;
        public BalanceConfig Config => _config;

        public bool Do(GameState state, RelationState relation, DiplomaticAction action)
        {
            return Diplomacy.TryDo(state, relation, action, _temperamentOf(relation.CountryId));
        }

        public GameState Run(GameState state, Action<GameState, TermSimulator> eachMonth, Func<GameState, EventDefinition, int> chooseEvent, Func<List<PromiseDefinition>, PromiseDefinition> choosePromise = null)
        {
            if (PromiseRules.NeedsChoice(state, _promises))
            {
                var offers = PromiseRules.Offer(state, _promises);
                state.PromiseId = (choosePromise != null ? choosePromise(offers) : offers[0]).Id;
            }

            while (!state.IsOver)
            {
                eachMonth(state, this);
                _resolver.Advance(state);
                var picked = EventRules.Due(state, _events, _config);
                state.PendingEventId = picked != null ? picked.Id : string.Empty;
                if (picked != null)
                    EventRules.Resolve(state, picked, picked.Choices[chooseEvent(state, picked)], _config);
            }

            return state;
        }
    }
}
