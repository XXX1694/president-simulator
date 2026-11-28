using PresidentSimulator.Society;
using UnityEditor;
using UnityEngine;

namespace PresidentSimulator.Tests
{
    public static class TestGroups
    {
        public static SocialGroupDefinition Create(string id, float share, float social = 0f, float taxes = 0f, float defense = 0f, float growth = 0f, float inflation = 0f, float unemployment = 0f)
        {
            var group = ScriptableObject.CreateInstance<SocialGroupDefinition>();
            var so = new SerializedObject(group);
            so.FindProperty("_id").stringValue = id;
            so.FindProperty("_title").stringValue = id;
            so.FindProperty("_share").floatValue = share;
            so.FindProperty("_socialSpending").floatValue = social;
            so.FindProperty("_taxes").floatValue = taxes;
            so.FindProperty("_defenseSpending").floatValue = defense;
            so.FindProperty("_growth").floatValue = growth;
            so.FindProperty("_inflation").floatValue = inflation;
            so.FindProperty("_unemployment").floatValue = unemployment;
            so.ApplyModifiedPropertiesWithoutUndo();
            return group;
        }

        public static SocialGroupDefinition WithInfluence(this SocialGroupDefinition group, string mood, float growth = 0f, float approval = 0f, float army = 0f, float research = 0f)
        {
            var so = new SerializedObject(group);
            var influence = so.FindProperty(mood);
            influence.FindPropertyRelative("_growth").floatValue = growth;
            influence.FindPropertyRelative("_approval").floatValue = approval;
            influence.FindPropertyRelative("_army").floatValue = army;
            influence.FindPropertyRelative("_research").floatValue = research;
            so.ApplyModifiedPropertiesWithoutUndo();
            return group;
        }
    }
}
