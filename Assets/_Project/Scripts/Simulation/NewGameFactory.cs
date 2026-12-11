using System.Collections.Generic;
using PresidentSimulator.Diplomacy;
using PresidentSimulator.Economy;
using PresidentSimulator.Events;
using PresidentSimulator.Society;
using PresidentSimulator.World;

namespace PresidentSimulator.Simulation
{
    public static class NewGameFactory
    {
        public static GameState Create(CountryDefinition country, IEnumerable<CountryDefinition> world, BalanceConfig config, int seed, Difficulty difficulty = Difficulty.Normal, IReadOnlyList<SocialGroupDefinition> groups = null)
        {
            var state = new GameState
            {
                CountryId = country.Id,
                Seed = seed,
                Difficulty = difficulty,
                Month = 0,
                Gdp = country.StartGdpBillions,
                StartGdp = country.StartGdpBillions,
                Treasury = country.StartTreasuryBillions,
                Approval = country.StartApproval,
                Army = country.StartArmy,
                LastAnnualGrowth = config.BaseAnnualGrowth,
                Policy = new Policy
                {
                    TaxRate = config.DefaultTaxRate,
                    SpendingRate = config.DefaultSpendingRate
                },
                Outcome = GameOutcome.InProgress
            };
            state.Policy.Sanitize(config);
            foreach (var other in world)
            {
                if (other != null && IsNeighbor(country, other))
                    state.Relations.Add(new RelationState { CountryId = other.Id, Value = other.RelationTo(country.Id) });
            }

            Prepare(state, country, config, groups);
            return state;
        }

        public static void Prepare(GameState state, CountryDefinition country, BalanceConfig config, IReadOnlyList<SocialGroupDefinition> groups)
        {
            MacroRules.EnsureStarted(state, config, country);
            MarketRules.Refresh(state, config);
            state.ResourceShare = country != null ? country.ResourceShare : 0f;
            SocietyRules.EnsureGroups(state, groups);
            state.History ??= new List<MonthRecord>();
            state.Scheduled ??= new List<ScheduledEvent>();
            state.EventLog ??= new List<ScheduledEvent>();
        }

        private static bool IsNeighbor(CountryDefinition country, CountryDefinition other)
        {
            foreach (var id in country.Neighbors)
            {
                if (id == other.Id)
                    return true;
            }

            return false;
        }
    }
}
