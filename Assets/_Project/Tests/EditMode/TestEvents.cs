using PresidentSimulator.Events;
using UnityEditor;
using UnityEngine;

namespace PresidentSimulator.Tests
{
    public static class TestEvents
    {
        public static EventDefinition Create(string id, int minMonth = 0)
        {
            var definition = ScriptableObject.CreateInstance<EventDefinition>();
            var so = new SerializedObject(definition);
            so.FindProperty("_id").stringValue = id;
            so.FindProperty("_title").stringValue = id;
            so.FindProperty("_minMonth").intValue = minMonth;
            so.ApplyModifiedPropertiesWithoutUndo();
            return definition;
        }
    }
}
