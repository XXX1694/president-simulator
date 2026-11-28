using PresidentSimulator.Events;
using UnityEditor;
using UnityEngine;

namespace PresidentSimulator.Tests
{
    public static class TestEvents
    {
        public static EventDefinition Create(string id, int minMonth = 0, EventTrigger trigger = EventTrigger.None, string group = "", float threshold = 0f, bool followUpOnly = false)
        {
            var definition = ScriptableObject.CreateInstance<EventDefinition>();
            var so = new SerializedObject(definition);
            so.FindProperty("_id").stringValue = id;
            so.FindProperty("_title").stringValue = id;
            so.FindProperty("_minMonth").intValue = minMonth;
            so.FindProperty("_trigger").enumValueIndex = (int)trigger;
            so.FindProperty("_triggerGroupId").stringValue = group;
            so.FindProperty("_triggerThreshold").floatValue = threshold;
            so.FindProperty("_followUpOnly").boolValue = followUpOnly;
            so.ApplyModifiedPropertiesWithoutUndo();
            return definition;
        }

        public static EventDefinition WithChoice(this EventDefinition definition, string label, float approval = 0f, string group = "", float shift = 0f, float inflation = 0f, float unemployment = 0f, EventDefinition followUp = null, int months = 3)
        {
            var so = new SerializedObject(definition);
            var choices = so.FindProperty("_choices");
            choices.arraySize++;
            var choice = choices.GetArrayElementAtIndex(choices.arraySize - 1);
            choice.FindPropertyRelative("_label").stringValue = label;
            choice.FindPropertyRelative("_treasuryBillions").doubleValue = 0d;
            choice.FindPropertyRelative("_approval").floatValue = approval;
            choice.FindPropertyRelative("_army").floatValue = 0f;
            choice.FindPropertyRelative("_gdpPercent").floatValue = 0f;
            choice.FindPropertyRelative("_relationCountryId").stringValue = string.Empty;
            choice.FindPropertyRelative("_relation").intValue = 0;
            choice.FindPropertyRelative("_groupId").stringValue = group;
            choice.FindPropertyRelative("_groupShift").floatValue = shift;
            choice.FindPropertyRelative("_inflationPoints").floatValue = inflation;
            choice.FindPropertyRelative("_unemploymentPoints").floatValue = unemployment;
            choice.FindPropertyRelative("_requiredArmy").floatValue = 0f;
            choice.FindPropertyRelative("_followUp").objectReferenceValue = followUp;
            choice.FindPropertyRelative("_followUpMonths").intValue = months;
            so.ApplyModifiedPropertiesWithoutUndo();
            return definition;
        }
    }
}
