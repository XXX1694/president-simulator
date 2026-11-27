using System;
using System.Collections.Generic;
using System.Linq;
using PresidentSimulator.Settings;
using UnityEngine;
using UnityEngine.UIElements;

namespace PresidentSimulator.UI.Views
{
    public sealed class SettingsPanelView
    {
        private const float Percent = 100f;
        private const string ResolutionSeparator = " x ";

        private readonly VisualElement _root;
        private readonly Slider _volume;
        private readonly Label _volumeValue;
        private readonly Toggle _fullscreen;
        private readonly DropdownField _resolution;
        private readonly Toggle _vsync;
        private readonly Slider _uiScale;
        private readonly Label _uiScaleValue;
        private readonly Toggle _autosave;
        private readonly Button _back;
        private readonly List<Vector2Int> _resolutions;

        public SettingsPanelView(VisualElement root)
        {
            _root = root;
            _volume = root.Q<Slider>("master-volume");
            _volumeValue = root.Q<Label>("master-volume-value");
            _fullscreen = root.Q<Toggle>("fullscreen");
            _resolution = root.Q<DropdownField>("resolution");
            _vsync = root.Q<Toggle>("vsync");
            _uiScale = root.Q<Slider>("ui-scale");
            _uiScaleValue = root.Q<Label>("ui-scale-value");
            _autosave = root.Q<Toggle>("autosave");
            _back = root.Q<Button>("settings-back");
            _resolutions = AvailableResolutions();

            _uiScale.lowValue = GameSettings.MinUiScale;
            _uiScale.highValue = GameSettings.MaxUiScale;
            _resolution.choices = _resolutions.Select(FormatResolution).ToList();

            _volume.RegisterValueChangedCallback(evt => Change(s => s.MasterVolume = evt.newValue));
            _fullscreen.RegisterValueChangedCallback(evt => Change(s => s.Fullscreen = evt.newValue));
            _resolution.RegisterValueChangedCallback(_ => Change(ApplyResolution));
            _vsync.RegisterValueChangedCallback(evt => Change(s => s.VSync = evt.newValue));
            _uiScale.RegisterValueChangedCallback(evt => Change(s => s.UiScale = evt.newValue));
            _autosave.RegisterValueChangedCallback(evt => Change(s => s.Autosave = evt.newValue));
            root.Q<Button>("settings-defaults").clicked += ResetToDefaults;
            _back.clicked += Hide;
        }

        public event Action Closed;

        public bool IsOpen => Overlay.IsShown(_root);

        public void Show()
        {
            Refresh(SettingsService.Current);
            Overlay.Show(_root);
            _back.Focus();
        }

        public void Hide()
        {
            if (!IsOpen)
                return;

            Overlay.Hide(_root);
            Closed?.Invoke();
        }

        private void ResetToDefaults()
        {
            SettingsService.ResetToDefaults();
            Refresh(SettingsService.Current);
        }

        private void Change(Action<GameSettings> mutate)
        {
            var settings = SettingsService.Current.Clone();
            mutate(settings);
            SettingsService.Update(settings);
            RefreshValueLabels(settings);
        }

        private void ApplyResolution(GameSettings settings)
        {
            var index = _resolution.index;
            if (index < 0 || index >= _resolutions.Count)
                return;

            settings.ResolutionWidth = _resolutions[index].x;
            settings.ResolutionHeight = _resolutions[index].y;
        }

        private void Refresh(GameSettings settings)
        {
            _volume.SetValueWithoutNotify(settings.MasterVolume);
            _fullscreen.SetValueWithoutNotify(settings.Fullscreen);
            _vsync.SetValueWithoutNotify(settings.VSync);
            _uiScale.SetValueWithoutNotify(settings.UiScale);
            _autosave.SetValueWithoutNotify(settings.Autosave);
            _resolution.SetValueWithoutNotify(FormatResolution(CurrentResolution(settings)));
            RefreshValueLabels(settings);
        }

        private void RefreshValueLabels(GameSettings settings)
        {
            _volumeValue.text = Mathf.RoundToInt(settings.MasterVolume * Percent) + "%";
            _uiScaleValue.text = Mathf.RoundToInt(settings.UiScale * Percent) + "%";
        }

        private static Vector2Int CurrentResolution(GameSettings settings)
        {
            return settings.ResolutionWidth > 0 && settings.ResolutionHeight > 0
                ? new Vector2Int(settings.ResolutionWidth, settings.ResolutionHeight)
                : new Vector2Int(Screen.currentResolution.width, Screen.currentResolution.height);
        }

        private static List<Vector2Int> AvailableResolutions()
        {
            var list = Screen.resolutions
                .Select(r => new Vector2Int(r.width, r.height))
                .Append(new Vector2Int(Screen.currentResolution.width, Screen.currentResolution.height))
                .Distinct()
                .OrderByDescending(r => r.x)
                .ThenByDescending(r => r.y)
                .ToList();
            return list;
        }

        private static string FormatResolution(Vector2Int resolution) => resolution.x + ResolutionSeparator + resolution.y;
    }
}
