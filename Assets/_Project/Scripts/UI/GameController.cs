using System;
using PresidentSimulator.Core;
using PresidentSimulator.Save;
using PresidentSimulator.Settings;
using PresidentSimulator.Simulation;
using PresidentSimulator.UI.Views;
using PresidentSimulator.World;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

namespace PresidentSimulator.UI
{
    [RequireComponent(typeof(UIDocument))]
    public sealed class GameController : MonoBehaviour
    {
        [SerializeField] private UIDocument _document;
        [SerializeField] private MapDefinition _map;
        [SerializeField] private BalanceConfig _balance;
        [SerializeField] private InputActionAsset _input;
        [SerializeField, Min(0f)] private float _keyboardPanSpeed = 700f;
        [SerializeField, Min(1f)] private float _keyboardZoomPerSecond = 2f;
        [SerializeField, Min(1f)] private float _startZoom = 1.1f;

        private SaveSystem _saves;
        private TurnResolver _resolver;
        private GameState _state;
        private CountryDefinition _player;

        private InputAction _menuAction;
        private InputAction _endTurnAction;
        private InputAction _panAction;
        private InputAction _zoomAction;

        private MapView _mapView;
        private TopBarView _topBar;
        private PolicyPanelView _policy;
        private CountryPanelView _countryPanel;
        private ReportToastView _toast;
        private PauseMenuView _pause;
        private SettingsPanelView _settings;
        private ConfirmDialogView _confirm;
        private EndScreenView _end;
        private ScreenFade _fade;
        private int _modalClosedFrame = -1;

        public GameState State => _state;

        private bool IsModalOpen => _pause.IsOpen || _settings.IsOpen || _confirm.IsOpen || _end.IsOpen;

        private void Awake()
        {
            _saves = SaveSystem.CreateDefault();
            _resolver = new TurnResolver(_balance);
            _menuAction = _input.FindAction(InputActionNames.Menu, true);
            _endTurnAction = _input.FindAction(InputActionNames.EndTurn, true);
            _panAction = _input.FindAction(InputActionNames.Pan, true);
            _zoomAction = _input.FindAction(InputActionNames.Zoom, true);
            PanelScaler.Attach(_document);
        }

        private void OnEnable()
        {
            _menuAction.performed += OnMenuAction;
            _endTurnAction.performed += OnEndTurnAction;
            _input.FindActionMap(InputActionNames.GameMap, true).Enable();
        }

        private void OnDisable()
        {
            _menuAction.performed -= OnMenuAction;
            _endTurnAction.performed -= OnEndTurnAction;
        }

        private void Start()
        {
            BindViews(_document.rootVisualElement);
            BeginSession();
            _fade.FadeIn();
        }

        private void Update()
        {
            if (_mapView == null || IsModalOpen)
                return;

            var pan = _panAction.ReadValue<Vector2>();
            if (pan != Vector2.zero)
                _mapView.Pan(new Vector2(-pan.x, pan.y) * (_keyboardPanSpeed * Time.unscaledDeltaTime));

            var zoom = _zoomAction.ReadValue<float>();
            if (!Mathf.Approximately(zoom, 0f))
                _mapView.ZoomBy(Mathf.Pow(_keyboardZoomPerSecond, zoom * Time.unscaledDeltaTime));
        }

        public void EndMonth()
        {
            if (_state == null || _state.IsOver)
                return;

            var report = _resolver.Advance(_state);
            if (_state.IsOver)
            {
                _saves.Delete();
                RefreshAll();
                _toast.Hide();
                _end.Show(_state, GameCalendar.Format(_balance.StartYear, _state.Month - 1));
                return;
            }

            if (SettingsService.Current.Autosave)
                _saves.Save(_state);

            RefreshAll();
            _toast.ShowReport(report, GameCalendar.Format(_balance.StartYear, _state.Month));
        }

        private void BindViews(VisualElement root)
        {
            _fade = new ScreenFade(root.Q<VisualElement>("screen-fade"));
            _mapView = root.Q<MapView>("map");
            _topBar = new TopBarView(root, _balance);
            _policy = new PolicyPanelView(root.Q<VisualElement>("policy-panel"), _balance);
            _countryPanel = new CountryPanelView(root.Q<VisualElement>("country-panel"));
            _toast = new ReportToastView(root.Q<VisualElement>("toast"));
            _pause = new PauseMenuView(root.Q<VisualElement>("pause"));
            _settings = new SettingsPanelView(root.Q<VisualElement>("settings"));
            _confirm = new ConfirmDialogView(root.Q<VisualElement>("confirm"));
            _end = new EndScreenView(root.Q<VisualElement>("end"));

            var endTurn = root.Q<Button>("end-turn");
            endTurn.focusable = false;
            endTurn.clicked += EndMonth;
            var menu = root.Q<Button>("menu-button");
            menu.focusable = false;
            menu.clicked += _pause.Show;

            _mapView.CountrySelected += OnCountrySelected;
            _policy.PolicyChanged += RefreshForecast;
            _countryPanel.CloseRequested += CloseCountryPanel;
            _pause.SaveRequested += SaveManually;
            _pause.SettingsRequested += _settings.Show;
            _pause.MainMenuRequested += ConfirmExitToMenu;
            _pause.Closed += OnModalClosed;
            _settings.Closed += OnModalClosed;
            _settings.Closed += _pause.FocusDefault;
            _end.NewTermRequested += StartNewTerm;
            _end.MainMenuRequested += () => _ = _fade.FadeOutAndLoadAsync(SceneNames.MainMenu);
        }

        private void BeginSession()
        {
            var wantsContinue = GameSession.LaunchMode == LaunchMode.Continue;
            GameSession.LaunchMode = LaunchMode.Continue;

            if (wantsContinue && _saves.TryLoad(out var saved) && _map.FindCountry(saved.CountryId) != null)
            {
                saved.Policy.Sanitize(_balance);
                StartSession(saved);
                return;
            }

            StartNewTerm();
        }

        private void StartNewTerm()
        {
            var country = _map.FindPlayableCountry();
            var state = NewGameFactory.Create(country, _balance, Environment.TickCount);
            _saves.Save(state);
            _end.Hide();
            OnModalClosed();
            StartSession(state);
        }

        private void StartSession(GameState state)
        {
            _state = state;
            _player = _map.FindCountry(state.CountryId);
            _mapView.Show(_map, _player, _player.LabelPosition, _startZoom);
            _mapView.Select(null);
            _countryPanel.Hide();
            _policy.Bind(_state.Policy);
            RefreshAll();
        }

        private void RefreshAll()
        {
            _topBar.Bind(_state, _player);
            RefreshForecast();
            if (_countryPanel.IsOpen && _mapView.Selected != null)
                ShowCountry(_mapView.Selected);
        }

        private void RefreshForecast()
        {
            _policy.ShowForecast(_resolver.Forecast(_state), _state);
        }

        private void OnCountrySelected(CountryDefinition country)
        {
            if (country == null)
            {
                _countryPanel.Hide();
                return;
            }

            ShowCountry(country);
        }

        private void ShowCountry(CountryDefinition country)
        {
            _countryPanel.Show(country, country == _player);
        }

        private void CloseCountryPanel()
        {
            _countryPanel.Hide();
            _mapView.Select(null);
        }

        private void SaveManually()
        {
            _saves.Save(_state);
            _toast.Show("Game saved", GameCalendar.Format(_balance.StartYear, _state.Month));
        }

        private void ConfirmExitToMenu()
        {
            _confirm.Show(
                "Leave to main menu?",
                "Your term will be saved and you can continue later.",
                "Save and leave",
                ExitToMenu);
        }

        private void ExitToMenu()
        {
            if (!_state.IsOver)
                _saves.Save(_state);
            _ = _fade.FadeOutAndLoadAsync(SceneNames.MainMenu);
        }

        private void OnModalClosed() => _modalClosedFrame = Time.frameCount;

        private void OnMenuAction(InputAction.CallbackContext context)
        {
            if (_end.IsOpen)
                return;

            if (_confirm.IsOpen)
            {
                _confirm.Hide();
                _pause.FocusDefault();
                return;
            }

            if (_settings.IsOpen)
            {
                _settings.Hide();
                return;
            }

            if (_pause.IsOpen)
            {
                _pause.Hide();
                return;
            }

            if (_countryPanel.IsOpen)
            {
                CloseCountryPanel();
                return;
            }

            _pause.Show();
        }

        private void OnEndTurnAction(InputAction.CallbackContext context)
        {
            if (IsModalOpen || _modalClosedFrame == Time.frameCount)
                return;

            EndMonth();
        }
    }
}
