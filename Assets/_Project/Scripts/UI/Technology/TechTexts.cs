using System.Collections.Generic;
using PresidentSimulator.Technology;
using UnityEngine;

namespace PresidentSimulator.UI
{
    public static class TechTexts
    {
        private const float Percent = 100f;
        private const string Separator = " · ";

        public const string ChooseResearch = "Выберите исследование";
        public const string NotChosen = "Не выбрано";
        public const string BranchDone = "Ветка изучена";
        public const string Paused = "на паузе";
        public const string Researched = "Изучено";
        public const string Stalled = "нет очков";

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
            return string.Join(", ", parts);
        }

        public static string BranchTitle(TechBranch branch) => branch switch
        {
            TechBranch.Economy => "Экономика",
            TechBranch.Society => "Общество",
            _ => "Армия",
        };


        public static string MonthsLeft(int months)
        {
            return months == TechOutlook.NoProgress ? Stalled : $"через {months} мес.";
        }

        public static string Points(float points, float cost) => $"{Format.Decimal(points)} из {Format.Decimal(cost)}";

        public static string Rate(float points) => "+" + Format.Decimal(points) + " в месяц";

        public static string Studied(BranchProgress progress) => $"Изучено {progress.Researched} из {progress.Total}";

        public static string Join(string first, string second) => string.IsNullOrEmpty(second) ? first : first + Separator + second;

        public static string Requires(TechDefinition tech) => tech.Prerequisite != null ? "после «" + tech.Prerequisite.Title + "»" : string.Empty;
    }
}
