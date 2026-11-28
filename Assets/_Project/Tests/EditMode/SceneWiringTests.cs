using System;
using System.Collections.Generic;
using NUnit.Framework;
using PresidentSimulator.Core;
using PresidentSimulator.Simulation;
using PresidentSimulator.UI;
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
        public void GameScene_HasRowForEverySocialGroupAndGrowthFactor()
        {
            var content = AssetDatabase.LoadAssetAtPath<GameContent>(ContentPath);
            var scene = EditorSceneManager.OpenScene(GameScene, OpenSceneMode.Additive);
            var groupRows = RowCount<ApprovalPanel>(scene, "_groups");
            var growthRows = RowCount<EconomyPanel>(scene, "_growth");
            EditorSceneManager.CloseScene(scene, true);

            Assert.That(groupRows, Is.GreaterThanOrEqualTo(content.Groups.Count));
            Assert.That(growthRows, Is.EqualTo(Enum.GetValues(typeof(GrowthFactorKind)).Length));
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
