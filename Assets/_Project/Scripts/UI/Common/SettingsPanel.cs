using System;
using System.Collections.Generic;
using System.Linq;
using PresidentSimulator.Settings;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PresidentSimulator.UI
{
    public sealed class SettingsPanel : MonoBehaviour
    {
        private const float Percent = 100f;
        private const string ResolutionSeparator = " x ";

        [SerializeField] private ModalWindow _window;
        [SerializeField] private Slider _volume;
        [SerializeField] private TMP_Text _volumeValue;
        [SerializeField] private Slider _music;
        [SerializeField] private TMP_Text _musicValue;
        [SerializeField] private Toggle _fullscreen;
        [SerializeField] private TMP_Dropdown _resolution;
        [SerializeField] private Toggle _vsync;
        [SerializeField] private Slider _uiScale;
        [SerializeField] private TMP_Text _uiScaleValue;
        [SerializeField] private Toggle _autosave;
        [SerializeField] private Toggle _reducedMotion;
        [SerializeField] private Toggle _globeProps;
        [SerializeField] private Button _defaults;
        [SerializeField] private Button _back;
        [SerializeField] private Button _generalTab;
        [SerializeField] private Button _controlsTab;
        [SerializeField] private Graphic _generalMark;
        [SerializeField] private Graphic _controlsMark;
        [SerializeField] private GameObject _generalPage;
        [SerializeField] private ControlsPage _controlsPage;

        private List<Vector2Int> _resolutions = new();

        public event Action Closed
        {
            add => _window.Closed += value;
            remove => _window.Closed -= value;
        }

        public bool IsOpen => _window.IsOpen;

        private void Awake()
        {
            _resolutions = AvailableResolutions();
            _resolution.ClearOptions();
            _resolution.AddOptions(_resolutions.Select(FormatResolution).ToList());
            _uiScale.minValue = GameSettings.MinUiScale;
            _uiScale.maxValue = GameSettings.MaxUiScale;

            _volume.onValueChanged.AddListener(v => Change(s => s.MasterVolume = v));
            _music.onValueChanged.AddListener(v => Change(s => s.MusicVolume = v));
            _fullscreen.onValueChanged.AddListener(v => Change(s => s.Fullscreen = v));
            _resolution.onValueChanged.AddListener(i => Change(s => ApplyResolution(s, i)));
            _vsync.onValueChanged.AddListener(v => Change(s => s.VSync = v));
            _uiScale.onValueChanged.AddListener(v => Change(s => s.UiScale = v));
            _autosave.onValueChanged.AddListener(v => Change(s => s.Autosave = v));
            _reducedMotion.onValueChanged.AddListener(v => Change(s => s.ReducedMotion = v));
            _globeProps.onValueChanged.AddListener(v => Change(s => s.GlobeProps = v));
            _defaults.onClick.AddListener(ResetToDefaults);
            _back.onClick.AddListener(Hide);
            _generalTab.onClick.AddListener(() => ShowPage(false));
            _controlsTab.onClick.AddListener(() => ShowPage(true));
        }

        public void Show()
        {
            Refresh(SettingsService.Current);
            ShowPage(false);
            _window.Show();
        }

        private bool ControlsShown => _controlsPage.gameObject.activeSelf;

        private void ShowPage(bool controls)
        {
            _generalPage.SetActive(!controls);
            _controlsPage.gameObject.SetActive(controls);
            _generalMark.enabled = !controls;
            _controlsMark.enabled = controls;
        }

        public void Hide() => _window.Hide();

        private void ResetToDefaults()
        {
            if (ControlsShown)
            {
                _controlsPage.ResetKeys();
                return;
            }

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

        private void ApplyResolution(GameSettings settings, int index)
        {
            if (index < 0 || index >= _resolutions.Count)
                return;

            settings.ResolutionWidth = _resolutions[index].x;
            settings.ResolutionHeight = _resolutions[index].y;
        }

        private void Refresh(GameSettings settings)
        {
            _volume.SetValueWithoutNotify(settings.MasterVolume);
            _music.SetValueWithoutNotify(settings.MusicVolume);
            _fullscreen.SetIsOnWithoutNotify(settings.Fullscreen);
            _vsync.SetIsOnWithoutNotify(settings.VSync);
            _uiScale.SetValueWithoutNotify(settings.UiScale);
            _autosave.SetIsOnWithoutNotify(settings.Autosave);
            _reducedMotion.SetIsOnWithoutNotify(settings.ReducedMotion);
            _globeProps.SetIsOnWithoutNotify(settings.GlobeProps);
            _resolution.SetValueWithoutNotify(Mathf.Max(0, _resolutions.IndexOf(CurrentResolution(settings))));
            RefreshValueLabels(settings);
        }

        private void RefreshValueLabels(GameSettings settings)
        {
            _volumeValue.text = Mathf.RoundToInt(settings.MasterVolume * Percent) + "%";
            _musicValue.text = Mathf.RoundToInt(settings.MusicVolume * Percent) + "%";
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
            return Screen.resolutions
                .Select(r => new Vector2Int(r.width, r.height))
                .Append(new Vector2Int(Screen.currentResolution.width, Screen.currentResolution.height))
                .Distinct()
                .OrderByDescending(r => r.x)
                .ThenByDescending(r => r.y)
                .ToList();
        }

        private static string FormatResolution(Vector2Int resolution) => resolution.x + ResolutionSeparator + resolution.y;
    }
}
