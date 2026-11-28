using System.Collections.Generic;
using PresidentSimulator.Laws;
using PresidentSimulator.Simulation;

namespace PresidentSimulator.UI
{
    public static class LawTexts
    {
        private const string Separator = ", ";

        public static string Detail(GameState state, LawDefinition law, bool enacted)
        {
            var first = enacted ? "Принят" : "Сразу: " + Price(state, law);
            return first + "\nНавсегда: " + Lasting(law);
        }

        private static string Price(GameState state, LawDefinition law)
        {
            var parts = new List<string>();
            if (law.CostShare > 0f)
                parts.Add("казна " + Format.SignedMoney(-LawRules.Cost(state, law)));
            if (law.ApprovalCost > 0f)
                parts.Add("рейтинг " + Format.SignedCompact(-law.ApprovalCost));
            return string.Join(Separator, parts);
        }

        private static string Lasting(LawDefinition law)
        {
            var parts = new List<string>();
            if (law.GrowthBonus != 0f)
                parts.Add("рост " + Format.SignedPercentage(law.GrowthBonus));
            if (law.ApprovalBonus != 0f)
                parts.Add("рейтинг " + Format.SignedCompact(law.ApprovalBonus));
            if (law.ArmyBonus != 0f)
                parts.Add("армия " + Format.SignedCompact(law.ArmyBonus));
            if (law.ResearchBonus != 0f)
                parts.Add("наука " + Format.SignedCompact(law.ResearchBonus) + " в мес.");
            if (law.BudgetShare != 0f)
                parts.Add("бюджет " + Format.SignedPercentage(law.BudgetShare) + " ВВП");
            return string.Join(Separator, parts);
        }
    }
}
