using PresidentSimulator.Simulation;

namespace PresidentSimulator.UI
{
    public static class ApprovalTexts
    {
        public static string Label(ApprovalFactorKind kind) => kind switch
        {
            ApprovalFactorKind.Base => "База",
            ApprovalFactorKind.Social => "Соцсфера",
            ApprovalFactorKind.Taxes => "Налоги",
            ApprovalFactorKind.Growth => "Рост экономики",
            ApprovalFactorKind.Debt => "Долг",
            ApprovalFactorKind.Deficit => "Дефицит",
            ApprovalFactorKind.Security => "Безопасность",
            ApprovalFactorKind.Fatigue => "Усталость избирателей",
            ApprovalFactorKind.Science => "Наука",
            ApprovalFactorKind.Laws => "Законы",
            ApprovalFactorKind.Inflation => "Инфляция",
            ApprovalFactorKind.Unemployment => "Безработица",
            ApprovalFactorKind.Society => "Общество",
            ApprovalFactorKind.Reserves => "Запас в казне",
            _ => string.Empty
        };
    }
}
