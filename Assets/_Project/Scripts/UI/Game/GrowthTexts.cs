using PresidentSimulator.Simulation;

namespace PresidentSimulator.UI
{
    public static class GrowthTexts
    {
        public static string Label(GrowthFactorKind kind) => kind switch
        {
            GrowthFactorKind.Base => "База",
            GrowthFactorKind.Investment => "Инвестиции",
            GrowthFactorKind.Taxes => "Налоги",
            GrowthFactorKind.Trade => "Торговля",
            GrowthFactorKind.Hostility => "Враждебные соседи",
            GrowthFactorKind.Science => "Наука",
            GrowthFactorKind.Laws => "Законы",
            GrowthFactorKind.Inflation => "Инфляция",
            GrowthFactorKind.Society => "Общество",
            GrowthFactorKind.Demand => "Бюджет",
            GrowthFactorKind.Market => "Мировой рынок",
            _ => string.Empty
        };
    }
}
