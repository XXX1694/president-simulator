using PresidentSimulator.World;

namespace PresidentSimulator.Simulation
{
    public static class NewGameFactory
    {
        public static GameState Create(CountryDefinition country, BalanceConfig config, int seed)
        {
            var state = new GameState
            {
                CountryId = country.Id,
                Seed = seed,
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
            return state;
        }
    }
}
