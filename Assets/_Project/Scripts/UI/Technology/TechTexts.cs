using System.Collections.Generic;
using PresidentSimulator.Technology;
using UnityEngine;

namespace PresidentSimulator.UI
{
    public static class TechTexts
    {
        private const float Percent = 100f;

        public static string Effects(TechDefinition tech)
        {
            var parts = new List<string>();
            if (tech.GrowthBonus != 0f)
                parts.Add("рост " + Format.SignedPoints(tech.GrowthBonus * Percent) + "%");
            if (tech.ArmyBonus != 0f)
                parts.Add("армия " + Format.SignedInt(Mathf.RoundToInt(tech.ArmyBonus)));
            if (tech.ApprovalBonus != 0f)
                parts.Add("рейтинг " + Format.SignedInt(Mathf.RoundToInt(tech.ApprovalBonus)));
            if (tech.InterestReduction != 0f)
                parts.Add("проценты по долгу −" + Format.Percentage(tech.InterestReduction));
            return string.Join(" · ", parts);
        }
    }
}
