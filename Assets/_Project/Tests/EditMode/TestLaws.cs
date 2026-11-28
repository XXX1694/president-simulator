using PresidentSimulator.Laws;
using UnityEditor;
using UnityEngine;

namespace PresidentSimulator.Tests
{
    public static class TestLaws
    {
        public static LawDefinition Create(string id, float costShare = 0f, float approvalCost = 0f, float growth = 0f, float approval = 0f, float army = 0f, float research = 0f, float budget = 0f)
        {
            var law = ScriptableObject.CreateInstance<LawDefinition>();
            var so = new SerializedObject(law);
            so.FindProperty("_id").stringValue = id;
            so.FindProperty("_title").stringValue = id;
            so.FindProperty("_costShare").floatValue = costShare;
            so.FindProperty("_approvalCost").floatValue = approvalCost;
            so.FindProperty("_growthBonus").floatValue = growth;
            so.FindProperty("_approvalBonus").floatValue = approval;
            so.FindProperty("_armyBonus").floatValue = army;
            so.FindProperty("_researchBonus").floatValue = research;
            so.FindProperty("_budgetShare").floatValue = budget;
            so.ApplyModifiedPropertiesWithoutUndo();
            return law;
        }
    }
}
