using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using PresidentSimulator.Core;
using PresidentSimulator.Simulation;
using PresidentSimulator.UI;
using PresidentSimulator.World;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace PresidentSimulator.Tests
{
    public sealed class SceneWiringTests
    {
        private const string GameScene = "Assets/_Project/Scenes/Game.unity";
        private const string MenuScene = "Assets/Scenes/SerikbayAbzal.unity";
        private const string ContentPath = "Assets/_Project/Data/Content/GameContent.asset";
        private const string MapPath = "Assets/_Project/Data/World/CentralAsiaMap.asset";

        [Test]
        public void GameScene_HasNoMissingReferences()
        {
            Assert.That(MissingReferences(GameScene), Is.Empty);
        }

        [Test]
        public void MenuScene_HasNoMissingReferences()
        {
            Assert.That(MissingReferences(MenuScene), Is.Empty);
        }

        [Test]
        public void GameScene_HasRowForEverySocialGroup()
        {
            var content = AssetDatabase.LoadAssetAtPath<GameContent>(ContentPath);
            var scene = EditorSceneManager.OpenScene(GameScene, OpenSceneMode.Additive);
            var groupRows = RowCount<ApprovalPanel>(scene, "_groups");
            var choiceButtons = RowCount<EventPopup>(scene, "_choices");
            var diplomacyRows = RowCount<DiplomacyOverview>(scene, "_rows");
            EditorSceneManager.CloseScene(scene, true);
            var map = AssetDatabase.LoadAssetAtPath<MapDefinition>(MapPath);

            Assert.That(groupRows, Is.GreaterThanOrEqualTo(content.Groups.Count));
            Assert.That(choiceButtons, Is.GreaterThanOrEqualTo(content.Events.Max(item => item.Choices.Count)));
            Assert.That(diplomacyRows, Is.GreaterThanOrEqualTo(map.PlayableCountries().Max(country => country.Neighbors.Count)));
        }

        [Test]
        public void EveryGrowthFactor_HasLabel()
        {
            foreach (GrowthFactorKind kind in Enum.GetValues(typeof(GrowthFactorKind)))
                Assert.That(GrowthTexts.Label(kind), Is.Not.Empty, kind.ToString());
        }

        private static int RowCount<T>(Scene scene, string property) where T : Component
        {
            foreach (var root in scene.GetRootGameObjects())
            {
                var panel = root.GetComponentInChildren<T>(true);
                if (panel != null)
                    return new SerializedObject(panel).FindProperty(property).arraySize;
            }

            return 0;
        }

        private static List<string> MissingReferences(string scenePath)
        {
            var scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Additive);
            var missing = new List<string>();
            foreach (var root in scene.GetRootGameObjects())
            {
                foreach (var behaviour in root.GetComponentsInChildren<MonoBehaviour>(true))
                {
                    if (behaviour == null || !behaviour.GetType().Namespace.StartsWith("PresidentSimulator"))
                        continue;

                    var property = new SerializedObject(behaviour).GetIterator();
                    while (property.NextVisible(true))
                    {
                        if (property.propertyType == SerializedPropertyType.ObjectReference && property.objectReferenceValue == null && property.name != "m_Script")
                            missing.Add($"{behaviour.name}.{behaviour.GetType().Name}.{property.propertyPath}");
                    }
                }
            }

            EditorSceneManager.CloseScene(scene, true);
            return missing;
        }
    }
}
