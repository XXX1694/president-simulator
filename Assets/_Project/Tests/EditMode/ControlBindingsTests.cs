using System.IO;
using NUnit.Framework;
using PresidentSimulator.Controls;
using UnityEngine;
using UnityEngine.InputSystem;

namespace PresidentSimulator.Tests
{
    public sealed class ControlBindingsTests
    {
        private const string AssetPath = "Assets/_Project/Data/Input/GameInput.inputactions";

        private InputActionAsset _asset;

        [SetUp]
        public void SetUp() => _asset = InputActionAsset.FromJson(File.ReadAllText(AssetPath));

        [TearDown]
        public void TearDown() => Object.DestroyImmediate(_asset);

        [Test]
        public void Catalog_MatchesAsset()
        {
            foreach (var binding in ControlCatalog.All)
            {
                var action = _asset.FindAction(binding.ActionName);
                Assert.That(action, Is.Not.Null, binding.ActionName);
                var found = false;
                foreach (var candidate in action.bindings)
                {
                    if (candidate.id.ToString() != binding.Id)
                        continue;

                    found = true;
                    Assert.That(candidate.path, Is.EqualTo(binding.DefaultPath), binding.Id);
                }

                Assert.That(found, Is.True, $"{binding.Action} {binding.Id}");
            }
        }

        [Test]
        public void Read_UntouchedAsset_EqualsDefaults()
        {
            var layout = ControlBindings.Read(_asset);

            foreach (var action in ControlCatalog.Rebindable)
                Assert.That(layout.IsDefault(action), Is.True, action.ToString());
        }

        [Test]
        public void Overrides_SurviveSaveAndLoad()
        {
            var layout = KeyLayout.Defaults();
            layout.Assign(ControlAction.Journal, "<Keyboard>/n");
            layout.Assign(ControlAction.PanUp, "<Keyboard>/i");
            ControlBindings.Write(_asset, layout);
            var json = ControlBindings.Save(_asset);

            var fresh = InputActionAsset.FromJson(File.ReadAllText(AssetPath));
            ControlBindings.Load(fresh, json);
            var loaded = ControlBindings.Read(fresh);
            Object.DestroyImmediate(fresh);

            Assert.That(loaded.PathOf(ControlAction.Journal), Is.EqualTo("<Keyboard>/n"));
            Assert.That(loaded.PathOf(ControlAction.Alerts), Is.EqualTo("<Keyboard>/j"));
            Assert.That(loaded.PathOf(ControlAction.PanUp), Is.EqualTo("<Keyboard>/i"));
            Assert.That(loaded.IsDefault(ControlAction.Policy), Is.True);
        }

        [Test]
        public void Write_Defaults_RemovesOverrides()
        {
            var layout = KeyLayout.Defaults();
            layout.Assign(ControlAction.History, "<Keyboard>/k");
            ControlBindings.Write(_asset, layout);

            ControlBindings.Write(_asset, KeyLayout.Defaults());

            Assert.That(ControlBindings.Read(_asset).IsDefault(ControlAction.History), Is.True);
            Assert.That(ControlBindings.Save(_asset), Does.Not.Contain("<Keyboard>/k"));
        }

        [Test]
        public void Load_ConflictingOverrides_FallsBackToDefaults()
        {
            var action = _asset.FindAction(InputActionNames.Journal);
            action.ApplyBindingOverride(0, "<Keyboard>/n");
            var json = ControlBindings.Save(_asset);
            _asset.RemoveAllBindingOverrides();

            ControlBindings.Load(_asset, json);

            Assert.That(ControlBindings.Read(_asset).IsDefault(ControlAction.Journal), Is.True);
        }

        [Test]
        public void Load_Garbage_FallsBackToDefaults()
        {
            ControlBindings.Load(_asset, "not json");

            Assert.That(ControlBindings.Read(_asset).IsDefault(ControlAction.Journal), Is.True);
        }
    }
}
