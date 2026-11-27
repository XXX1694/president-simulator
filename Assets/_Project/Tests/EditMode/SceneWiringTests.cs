using System.Collections.Generic;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace PresidentSimulator.Tests
{
    public sealed class SceneWiringTests
    {
        private const string GameScene = "Assets/_Project/Scenes/Game.unity";
        private const string MenuScene = "Assets/Scenes/SerikbayAbzal.unity";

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
