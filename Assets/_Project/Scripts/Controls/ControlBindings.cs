using System;
using PresidentSimulator.Settings;
using UnityEngine;
using UnityEngine.InputSystem;

namespace PresidentSimulator.Controls
{
    public static class ControlBindings
    {
        private const string KeyboardPath = "<Keyboard>";
        private const string EscapePath = "<Keyboard>/escape";
        private const string AnyKeyPath = "<Keyboard>/anyKey";
        private const string ButtonLayout = "Button";

        private static InputActionAsset _loaded;

        public static event Action Changed;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            _loaded = null;
            Changed = null;
        }

        public static void EnsureLoaded(InputActionAsset asset)
        {
            if (asset == null || _loaded == asset)
                return;

            _loaded = asset;
            Load(asset, SettingsService.Current.KeyBindings);
            Changed?.Invoke();
        }

        public static void Load(InputActionAsset asset, string json)
        {
            asset.RemoveAllBindingOverrides();
            if (string.IsNullOrEmpty(json))
                return;

            try
            {
                asset.LoadBindingOverridesFromJson(json);
            }
            catch (Exception)
            {
                asset.RemoveAllBindingOverrides();
                return;
            }

            if (Read(asset).Conflicts().Count > 0)
                asset.RemoveAllBindingOverrides();
        }

        public static string Save(InputActionAsset asset) => asset.SaveBindingOverridesAsJson();

        public static KeyLayout Read(InputActionAsset asset)
        {
            var layout = KeyLayout.Defaults();
            foreach (var binding in ControlCatalog.All)
            {
                if (TryFind(asset, binding, out var action, out var index))
                    layout.Set(binding, action.bindings[index].effectivePath);
            }

            return layout;
        }

        public static void Write(InputActionAsset asset, KeyLayout layout)
        {
            foreach (var binding in ControlCatalog.All)
            {
                if (!binding.Rebindable || !TryFind(asset, binding, out var action, out var index))
                    continue;

                var path = layout.PathOf(binding);
                if (KeyLayout.Same(path, action.bindings[index].path))
                    action.RemoveBindingOverride(index);
                else
                    action.ApplyBindingOverride(index, path);
            }

            Changed?.Invoke();
        }

        public static string Display(InputActionAsset asset, ControlAction control)
        {
            EnsureLoaded(asset);
            var binding = ControlCatalog.Primary(control);
            return TryFind(asset, binding, out var action, out var index) ? KeyNames.Display(action.bindings[index].effectivePath) : string.Empty;
        }

        public static InputActionRebindingExtensions.RebindingOperation Listen(InputActionAsset asset, ControlAction control, Action<string> picked, Action finished)
        {
            var binding = ControlCatalog.Primary(control);
            if (!TryFind(asset, binding, out var action, out var index))
                return null;

            var map = action.actionMap;
            var wasEnabled = map.enabled;
            map.Disable();
            return action.PerformInteractiveRebinding(index)
                .WithExpectedControlType(ButtonLayout)
                .WithControlsHavingToMatchPath(KeyboardPath)
                .WithControlsExcluding(AnyKeyPath)
                .WithCancelingThrough(EscapePath)
                .OnApplyBinding((_, path) => picked(path))
                .OnComplete(operation => Finish(operation, map, wasEnabled, finished))
                .OnCancel(operation => Finish(operation, map, wasEnabled, finished))
                .Start();
        }

        private static void Finish(InputActionRebindingExtensions.RebindingOperation operation, InputActionMap map, bool wasEnabled, Action finished)
        {
            operation.Dispose();
            if (wasEnabled)
                map.Enable();
            finished?.Invoke();
        }

        private static bool TryFind(InputActionAsset asset, ControlBinding binding, out InputAction action, out int index)
        {
            index = -1;
            action = asset.FindAction(binding.ActionName);
            if (action == null)
                return false;

            var bindings = action.bindings;
            for (var i = 0; i < bindings.Count; i++)
            {
                if (bindings[i].id.ToString() == binding.Id)
                {
                    index = i;
                    return true;
                }
            }

            return false;
        }
    }
}
