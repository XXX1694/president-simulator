using System.Collections.Generic;
using PresidentSimulator.Diplomacy;
using PresidentSimulator.World;

namespace PresidentSimulator.Simulation
{
    public static class NewGameFactory
    {
        public static GameState Create(CountryDefinition country, IEnumerable<CountryDefinition> world, BalanceConfig config, int seed, Difficulty difficulty = Difficulty.Normal)
        {
            var state = new GameState
            {
                CountryId = country.Id,
                Seed = seed,
                Difficulty = difficulty,
                Month = 0,
                Gdp = country.StartGdpBillions,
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
                if (other != null && other != country)
                    state.Relations.Add(new RelationState { CountryId = other.Id, Value = other.InitialRelation });
            }

            return state;
        }
    }
}
