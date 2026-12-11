using System.Collections.Generic;
using PresidentSimulator.Controls;
using PresidentSimulator.Settings;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

namespace PresidentSimulator.UI
{
    public sealed class ControlsPage : MonoBehaviour
    {
        private const string Hint = "Нажмите на клавишу действия, чтобы сменить её. Esc и Enter не меняются.";
        private const string Waiting = "…";

        [SerializeField] private InputActionAsset _input;
        [SerializeField] private KeyBindingRow _template;
        [SerializeField] private TMP_Text _status;

        private readonly List<(ControlAction Action, KeyBindingRow Row)> _rows = new();
        private InputActionRebindingExtensions.RebindingOperation _operation;

        private void Awake()
        {
            ControlBindings.EnsureLoaded(_input);
            _template.gameObject.SetActive(false);
            foreach (var action in ControlCatalog.Rebindable)
            {
                var row = Instantiate(_template, _template.transform.parent);
                row.name = ControlCatalog.Title(action);
                row.gameObject.SetActive(true);
                var current = action;
                row.Clicked += () => Listen(current);
                _rows.Add((action, row));
            }
        }

        private void OnEnable()
        {
            _status.text = Hint;
            Refresh();
        }

        private void OnDisable() => Cancel();

        public void ResetKeys()
        {
            Cancel();
            ControlBindings.Write(_input, KeyLayout.Defaults());
            Save();
            _status.text = "Клавиши сброшены.";
            Refresh();
        }

        private void Listen(ControlAction action)
        {
            Cancel();
            foreach (var (current, row) in _rows)
            {
                if (current == action)
                    row.Show(ControlCatalog.Title(current), Waiting);
            }

            _status.text = $"Нажмите клавишу для «{ControlCatalog.Title(action)}». Esc — отмена.";
            _operation = ControlBindings.Listen(_input, action, path => Apply(action, path), Finish);
        }

        private void Apply(ControlAction action, string path)
        {
            var layout = ControlBindings.Read(_input);
            var result = layout.Assign(action, path);
            _status.text = Describe(action, path, result);
            if (!result.Changed)
                return;

            ControlBindings.Write(_input, layout);
            Save();
        }

        private void Finish()
        {
            _operation = null;
            Refresh();
        }

        private void Cancel()
        {
            if (_operation == null)
                return;

            _operation.Cancel();
            _operation = null;
        }

        private void Save()
        {
            var settings = SettingsService.Current.Clone();
            settings.KeyBindings = ControlBindings.Save(_input);
            SettingsService.Update(settings);
        }

        private void Refresh()
        {
            foreach (var (action, row) in _rows)
                row.Show(ControlCatalog.Title(action), ControlBindings.Display(_input, action));
        }

        private static string Describe(ControlAction action, string path, KeyAssignment result)
        {
            var key = KeyNames.Display(path);
            return result.Status switch
            {
                KeyAssignStatus.Assigned => $"«{ControlCatalog.Title(action)}» — {key}.",
                KeyAssignStatus.Swapped => $"«{ControlCatalog.Title(action)}» — {key}, «{ControlCatalog.Title(result.Other)}» — {KeyNames.Display(result.OtherPath)}.",
                KeyAssignStatus.Rejected => $"Клавиша {key} занята: «{ControlCatalog.Title(result.Other)}».",
                _ => Hint
            };
        }
    }
}
