using System;
using System.Collections.Generic;
using PresidentSimulator.Alerts;
using PresidentSimulator.Audio;
using PresidentSimulator.Controls;
using PresidentSimulator.Core;
using PresidentSimulator.Diplomacy;
using PresidentSimulator.Events;
using PresidentSimulator.Journal;
using PresidentSimulator.Save;
using PresidentSimulator.Settings;
using PresidentSimulator.Simulation;
using PresidentSimulator.Technology;
using PresidentSimulator.Globe;
using PresidentSimulator.Promises;
using PresidentSimulator.Records;
using PresidentSimulator.Reports;
using PresidentSimulator.World;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace PresidentSimulator.UI
{
    public sealed class GameController : MonoBehaviour
    {
        [SerializeField] private MapDefinition _map;
        [SerializeField] private BalanceConfig _balance;
        [SerializeField] private GameContent _content;
        [SerializeField] private InputActionAsset _input;
        [SerializeField] private GlobeView _globe;
        [SerializeField] private TopBar _topBar;
        [SerializeField] private PolicyPanel _policy;
        [SerializeField] private CountryPanel _countryPanel;
        [SerializeField] private ReportToast _toast;
        [SerializeField] private PauseMenu _pause;
        [SerializeField] private SettingsPanel _settings;
        [SerializeField] private ConfirmDialog _confirm;
        [SerializeField] private EndScreen _end;
        [SerializeField] private NegotiationScreen _negotiation;
        [SerializeField] private EventPopup _eventPopup;
        [SerializeField] private ApprovalPanel _approvalPanel;
        [SerializeField] private GrowthPanel _growthPanel;
        [SerializeField] private PromisePopup _promisePopup;
        [SerializeField] private PromiseTracker _promiseTracker;
        [SerializeField] private TechScreen _techScreen;
        [SerializeField] private Button _techButton;
        [SerializeField] private ResearchWidget _researchWidget;
        [SerializeField] private ScreenFader _fader;
        [SerializeField] private Button _endTurn;
        [SerializeField] private Button _menuButton;
        [SerializeField] private DiplomacyOverview _diplomacy;
        [SerializeField] private SeasonWidget _season;
        [SerializeField] private LeaderCard _leaderCard;
        [SerializeField] private EconomyPanel _economy;
        [SerializeField] private ArmyPanel _army;
        [SerializeField] private LawsPanel _lawsPanel;
        [SerializeField] private IntelPanel _intel;
        [SerializeField] private JournalPanel _journal;
        [SerializeField] private AlertsPanel _alertsPanel;
        [SerializeField] private HudDock _mapDock;
        [SerializeField] private HudDock _sectionDock;
        [SerializeField] private MonthSummaryWindow _summary;
        [SerializeField] private HistoryWindow _history;
        [SerializeField] private Button _historyButton;
        [SerializeField, Min(0f)] private float _keyboardPanSpeed = 500f;
        [SerializeField, Min(1f)] private float _keyboardZoomPerSecond = 2f;
        [SerializeField, Min(1.1f)] private float _startDistance = 2.2f;
        [SerializeField, Min(0f)] private float _endTurnCooldown = 0.35f;
        [SerializeField, Range(0f, 1f)] private float _deployViewShare = 0.7f;

        private const string SaveFailedTitle = "Не удалось сохранить";
        private const string SaveFailedBody = "Диск заполнен или недоступен";

        private SaveSystem _saves;
        private TurnResolver _resolver;
        private GameState _state;
        private CountryDefinition _player;
        private InputAction _menuAction;
        private InputAction _confirmAction;
        private InputAction _endTurnAction;
        private InputAction _panAction;
        private InputAction _zoomAction;
        private InputAction _historyAction;
        private int _modalClosedFrame = -1;
        private MonthTracker _tracker;
        private Action _afterEvent;
        private List<Alert> _alerts = new();
        private MonthSummary _lastSummary;
        private CooldownGate _endTurnGate;

        public GameState State => _state;

        public bool AcceptsHotkeys => _state != null && !IsModalOpen && _modalClosedFrame != Time.frameCount;

        public bool IsModalOpen => _pause.IsOpen || _settings.IsOpen || _confirm.IsOpen || _end.IsOpen || _negotiation.IsOpen || _eventPopup.IsOpen || _techScreen.IsOpen || _promisePopup.IsOpen || _summary.IsOpen || _history.IsOpen;

        private void Awake()
        {
            _saves = SaveSystem.CreateDefault();
            _resolver = new TurnResolver(_balance, _content.Techs, _content.Promises, _content.Laws, _content.Groups);
            _tracker = new MonthTracker(_balance);
            _endTurnGate = new CooldownGate(_endTurnCooldown);
            ControlBindings.EnsureLoaded(_input);
            _menuAction = _input.FindAction(InputActionNames.Menu, true);
            _confirmAction = _input.FindAction(InputActionNames.Confirm, true);
            _endTurnAction = _input.FindAction(InputActionNames.EndTurn, true);
            _panAction = _input.FindAction(InputActionNames.Pan, true);
            _zoomAction = _input.FindAction(InputActionNames.Zoom, true);
            _historyAction = _input.FindAction(InputActionNames.History, true);

            _endTurn.onClick.AddListener(RequestEndMonth);
            _menuButton.onClick.AddListener(_pause.Show);
            _globe.CountrySelected += OnCountrySelected;
            _diplomacy.Picked += OnNeighborPicked;
            _policy.PolicyChanged += RefreshForecast;
            _countryPanel.CloseRequested += CloseCountryPanel;
            _countryPanel.TalksRequested += OpenTalks;
            _negotiation.Changed += OnDiplomacyChanged;
            _negotiation.Closed += OnModalClosed;
            _eventPopup.Chosen += OnEventChosen;
            _summary.Closed += OnSummaryClosed;
            _summary.BreakdownRequested += () => AfterEvent(_approvalPanel.Show);
            _summary.AlertChosen += alert => AfterEvent(() => OpenAlertTarget(alert));
            _alertsPanel.Chosen += OnAlertChosen;
            _toast.ReportClicked += ReopenSummary;
            _promisePopup.Chosen += OnPromiseChosen;
            _techButton.onClick.AddListener(OpenTech);
            _researchWidget.Clicked += OpenTech;
            _countryPanel.Toggled += _researchWidget.SetCovered;
            _historyButton.onClick.AddListener(OpenHistory);
            _history.Closed += OnModalClosed;
            _techScreen.Changed += OnDiplomacyChanged;
            _approvalPanel.Opened += _growthPanel.Hide;
            _growthPanel.Opened += _approvalPanel.Hide;
            _economy.Changed += OnDiplomacyChanged;
            _army.Changed += OnDiplomacyChanged;
            _army.Deployed += OnTroopsDeployed;
            _lawsPanel.Changed += OnDiplomacyChanged;
            _intel.Changed += OnDiplomacyChanged;
            _techScreen.Closed += OnModalClosed;
            _pause.SaveRequested += SaveManually;
            _pause.SettingsRequested += _settings.Show;
            _pause.MainMenuRequested += ConfirmExitToMenu;
            _pause.Closed += OnModalClosed;
            _settings.Closed += OnModalClosed;
            _settings.Closed += FocusPauseIfOpen;
            _end.NewTermRequested += StartNewTerm;
            _end.MainMenuRequested += () => _ = _fader.FadeOutAndLoadAsync(SceneNames.MainMenu);
        }

        private void OnEnable()
        {
            _menuAction.performed += OnMenuAction;
            _confirmAction.performed += OnConfirmAction;
            _endTurnAction.performed += OnEndTurnAction;
            _historyAction.performed += OnHistoryAction;
            _input.FindActionMap(InputActionNames.GameMap, true).Enable();
        }

        private void OnDisable()
        {
            _menuAction.performed -= OnMenuAction;
            _confirmAction.performed -= OnConfirmAction;
            _endTurnAction.performed -= OnEndTurnAction;
            _historyAction.performed -= OnHistoryAction;
        }

        private void Start() => BeginSession();

        private void Update()
        {
            _globe.Effects.Held = IsModalOpen;
            if (IsModalOpen)
                return;

            UiSubmit.ClearSelection();
            var pan = _panAction.ReadValue<Vector2>();
            if (pan != Vector2.zero)
                _globe.Rotate(-pan * (_keyboardPanSpeed * Time.unscaledDeltaTime));

            var zoom = _zoomAction.ReadValue<float>();
            if (!Mathf.Approximately(zoom, 0f))
                _globe.ZoomBy(Mathf.Pow(_keyboardZoomPerSecond, zoom * Time.unscaledDeltaTime));
        }

        public void RequestEndMonth()
        {
            if (_endTurnGate.TryPass(Time.unscaledTime))
                EndMonth();
        }

        public void FocusPlayer()
        {
            if (_player != null)
                _globe.FlyTo(_player.LabelPosition, _startDistance);
        }

        public void ToggleTech()
        {
            if (_techScreen.IsOpen)
                _techScreen.Hide();
            else if (AcceptsHotkeys)
                OpenTech();
        }

        public void EndMonth()
        {
            if (_state == null || _state.IsOver || !string.IsNullOrEmpty(_state.PendingEventId) || PromiseRules.NeedsChoice(_state, _content.Promises))
                return;

            _state.Policy.Sanitize(_balance);
            _tracker.BeforeTurn(_state, _resolver.Budget(_state), _alerts);
            var report = _resolver.Advance(_state);
            if (_state.IsOver)
            {
                _saves.Finish(_state);
                RefreshAll();
                _toast.Hide();
                AudioDirector.Play(_state.Outcome == GameOutcome.Reelected ? SoundId.Victory : SoundId.Defeat);
                _approvalPanel.Hide();
                _growthPanel.Hide();
                _end.Show(_state, GameCalendar.Format(_balance.StartYear, _state.Month - 1), RegisterRecord(), PromiseRules.Find(_content.Promises, _state.PromiseId));
                return;
            }

            _state.PendingEventId = EventRules.Due(_state, _content.Events, _balance)?.Id ?? string.Empty;

            var saved = TryAutosave();
            _mapDock.CloseAll();
            RefreshAll();
            AudioDirector.Play(string.IsNullOrEmpty(report.CompletedTech) ? SoundId.MonthEnd : SoundId.Research);
            _lastSummary = _tracker.AfterTurn(_state, _resolver.ApprovalBreakdown(_state), _alerts, _resolver.Forecast(_state).ApprovalTarget);
            ClearSelection();
            if (_lastSummary.IsSignificant)
            {
                _toast.Hide();
                ShowSummary();
            }
            else
            {
                _toast.ShowReport(report, GameCalendar.Format(_balance.StartYear, _state.Month));
                ShowPendingEvent();
            }

            if (!saved)
                ShowSaveFailed();
        }

        private void ShowSummary()
        {
            var month = _lastSummary.Month;
            _summary.Show(_lastSummary, SummaryTexts.Date(GameCalendar.Format(_balance.StartYear, month), month + 1, _balance.TermLengthMonths));
        }

        private void ReopenSummary()
        {
            if (_lastSummary != null && !IsModalOpen)
                ShowSummary();
        }

        private void OnSummaryClosed()
        {
            OnModalClosed();
            ShowPendingEvent();
        }

        private void AfterEvent(Action action)
        {
            if (string.IsNullOrEmpty(_state.PendingEventId))
                action();
            else
                _afterEvent = action;
        }

        private void OnAlertChosen(Alert alert)
        {
            if (IsModalOpen)
                return;

            _mapDock.CloseAll();
            OpenAlertTarget(alert);
        }

        private void OpenAlertTarget(Alert alert)
        {
            switch (alert.Kind)
            {
                case AlertKind.Resignation:
                case AlertKind.Election:
                case AlertKind.Group:
                    _approvalPanel.Show();
                    break;
                case AlertKind.Debt:
                case AlertKind.Inflation:
                case AlertKind.Unemployment:
                    _sectionDock.Open(_policy);
                    break;
                case AlertKind.Market:
                    _sectionDock.Open(_economy);
                    break;
                case AlertKind.Relation:
                    _sectionDock.Open(_diplomacy);
                    var country = _map.FindCountry(alert.Subject);
                    if (country != null)
                        OnNeighborPicked(country);
                    break;
                case AlertKind.Research:
                    OpenTech();
                    break;
            }
        }

        private void BeginSession()
        {
            var wantsContinue = GameSession.LaunchMode == LaunchMode.Continue;
            GameSession.LaunchMode = LaunchMode.Continue;

            if (wantsContinue && _saves.TryLoad(out var saved) && _map.FindCountry(saved.CountryId) != null)
            {
                saved.Policy.Sanitize(_balance);
                var country = _map.FindCountry(saved.CountryId);
                NewGameFactory.Prepare(saved, country, _balance, _content.Groups);
                NewGameFactory.SyncRelations(saved, country, _map.Countries);
                StartSession(saved);
                return;
            }

            StartNewTerm();
        }

        private void StartNewTerm()
        {
            var country = _map.FindCountry(GameSession.CountryId) ?? _map.FindPlayableCountry();
            var state = NewGameFactory.Create(country, _map.Countries, _balance, Environment.TickCount, GameSession.Difficulty, _content.Groups);
            _saves.Save(state);
            _end.Hide();
            OnModalClosed();
            StartSession(state);
        }

        private void StartSession(GameState state)
        {
            _state = state;
            GameSession.CountryId = state.CountryId;
            GameSession.Difficulty = state.Difficulty;
            _player = _map.FindCountry(state.CountryId);
            _globe.SetPlayer(_player);
            _leaderCard.Show(_player);
            _globe.Focus(_player.LabelPosition, _startDistance);
            _globe.Select(null);
            _countryPanel.Hide();
            _policy.Bind(_state.Policy);
            EventRules.ClearUnknownPending(_state, _content.Events);
            RefreshAll();
            _tracker.Start(_resolver.ApprovalBreakdown(_state), _resolver.Forecast(_state).ApprovalTarget);
            _lastSummary = null;
            _afterEvent = null;
            ClearSelection();
            ShowPendingEvent();
            if (PromiseRules.NeedsChoice(_state, _content.Promises))
                _promisePopup.Show(PromiseRules.Offer(_state, _content.Promises));
        }

        private void OnPromiseChosen(PromiseDefinition promise)
        {
            _state.PromiseId = promise.Id;
            JournalRules.Add(_state, JournalKind.Promise, JournalTexts.Promise(promise.Title));
            AudioDirector.Play(SoundId.Confirm);
            Autosave();
            RefreshAll();
            OnModalClosed();
        }

        private void Autosave()
        {
            if (!TryAutosave())
                ShowSaveFailed();
        }

        private bool TryAutosave() => !SettingsService.Current.Autosave || _saves.Save(_state);

        private void ShowSaveFailed() => _toast.Show(SaveFailedTitle, SaveFailedBody);

        private void ShowPendingEvent()
        {
            var pending = EventRules.Find(_content.Events, _state.PendingEventId);
            if (pending == null)
                return;

            AudioDirector.Play(SoundId.Event);
            _eventPopup.Show(pending, _state, _balance, CountryName, GroupName);
        }

        private void OnEventChosen(EventChoice choice)
        {
            EventRules.Resolve(_state, EventRules.Find(_content.Events, _state.PendingEventId), choice, _balance);
            Autosave();
            RefreshAll();
            OnModalClosed();
            var next = _afterEvent;
            _afterEvent = null;
            next?.Invoke();
        }

        private string CountryName(string id)
        {
            var country = _map.FindCountry(id);
            return country != null ? country.DisplayName : id;
        }

        private string GroupName(string id)
        {
            foreach (var group in _content.Groups)
            {
                if (group != null && group.Id == id)
                    return group.Title;
            }

            return id;
        }

        private void OpenTalks()
        {
            var country = _globe.Selected;
            if (country != null && DiplomacyRules.Find(_state, country.Id) != null)
                _negotiation.Show(_player, country, _state);
        }

        private void OpenTech()
        {
            if (!IsModalOpen)
                _techScreen.Show(_state, _resolver.ResearchBonus(_state));
        }

        private void OpenHistory()
        {
            if (_state == null || IsModalOpen)
                return;

            _mapDock.CloseAll();
            _approvalPanel.Hide();
            _growthPanel.Hide();
            _history.Show(_state);
        }

        private void OnDiplomacyChanged()
        {
            Autosave();
            RefreshAll();
        }

        private void RefreshAll()
        {
            _topBar.Bind(_state, _player);
            var month = Mathf.Min(_state.Month, _balance.TermLengthMonths - 1);
            _season.Bind(month, GameCalendar.Format(_balance.StartYear, month));
            _diplomacy.Bind(_state, _map);
            RefreshForecast();
            _globe.Effects.Observe(_state, _balance);
            if (_countryPanel.IsOpen && _globe.Selected != null)
                ShowCountry(_globe.Selected);
        }

        private void RefreshForecast()
        {
            _policy.ShowForecast(_resolver.Forecast(_state), _state);
            _approvalPanel.Bind(_resolver, _state, _content.Groups);
            _growthPanel.Bind(_resolver, _state);
            var promise = PromiseRules.Find(_content.Promises, _state.PromiseId);
            _promiseTracker.Bind(_state, promise);
            _economy.Bind(_state, _resolver);
            _army.Bind(_state, _resolver);
            _lawsPanel.Bind(_state, _content.Laws);
            _intel.Bind(_state, _map, _content.Events);
            _journal.Bind(_state);
            _alerts = AlertRules.Evaluate(_state, _balance, _content.Techs, promise, CountryName, _content.Groups, _resolver.ElectionForecast(_state));
            _alertsPanel.Bind(_alerts);
            ShowResearch();
            _globe.ShowRelations(RelationOf);
        }

        private void ShowResearch()
        {
            var active = TechRules.Find(_content.Techs, _state.ActiveTechId);
            _topBar.ShowResearch(active != null, active != null ? TechRules.Points(_state, active) / active.Cost : 0f);
            _researchWidget.Bind(_state, _content.Techs, _balance, _resolver.ResearchBonus(_state));
        }

        private int? RelationOf(CountryDefinition country) => DiplomacyRules.Find(_state, country.Id)?.Value;

        private RecordEntry RegisterRecord()
        {
            var book = RecordStore.Load();
            if (book.Register(_state) || _state.Outcome == GameOutcome.Reelected)
                RecordStore.Save(book);
            return book.Find(_state.CountryId, _state.Difficulty);
        }

        private void OnCountrySelected(CountryDefinition country)
        {
            if (country == null)
            {
                _countryPanel.Hide();
                return;
            }

            AudioDirector.Play(SoundId.Select);
            ShowCountry(country);
        }

        private void OnTroopsDeployed(CountryDefinition country)
        {
            AudioDirector.Play(SoundId.Confirm);
            _globe.FlyTo(Vector2.Lerp(_player.CapitalPosition, country.CapitalPosition, _deployViewShare));
        }

        private void OnNeighborPicked(CountryDefinition country)
        {
            _globe.Select(country);
            _globe.FlyTo(country.LabelPosition);
            OnCountrySelected(country);
        }

        private void ShowCountry(CountryDefinition country)
        {
            var relation = DiplomacyRules.Find(_state, country.Id);
            _countryPanel.Show(country, relation != null, relation?.Value ?? 0);
        }

        private void CloseCountryPanel()
        {
            _countryPanel.Hide();
            _globe.Select(null);
        }

        private void SaveManually()
        {
            if (_saves.Save(_state))
                _toast.Show("Игра сохранена", GameCalendar.Format(_balance.StartYear, _state.Month));
            else
                ShowSaveFailed();
        }

        private void ConfirmExitToMenu()
        {
            _confirm.Show(
                "Выйти в меню?",
                "Партия сохранится.",
                "Выйти",
                ExitToMenu);
        }

        private void ExitToMenu()
        {
            if (_state.IsOver || _saves.Save(_state))
                LeaveToMenu();
            else
                _confirm.Show(SaveFailedTitle, "Выйти без сохранения?", "Выйти", LeaveToMenu);
        }

        private void LeaveToMenu() => _ = _fader.FadeOutAndLoadAsync(SceneNames.MainMenu);

        private void FocusPauseIfOpen()
        {
            if (_pause.IsOpen)
                _pause.FocusDefault();
        }

        private void OnModalClosed()
        {
            _modalClosedFrame = Time.frameCount;
            if (!IsModalOpen)
                ClearSelection();
        }

        private static void ClearSelection()
        {
            if (EventSystem.current != null)
                EventSystem.current.SetSelectedGameObject(null);
        }

        private void OnMenuAction(InputAction.CallbackContext context)
        {
            if (_summary.IsOpen)
            {
                _summary.Close();
                return;
            }

            if (_history.IsOpen)
            {
                _history.Hide();
                return;
            }

            if (_end.IsOpen || _eventPopup.IsOpen || _promisePopup.IsOpen)
                return;

            if (_negotiation.IsOpen)
            {
                _negotiation.Hide();
                return;
            }

            if (_techScreen.IsOpen)
            {
                _techScreen.Hide();
                return;
            }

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

            if (_approvalPanel.IsOpen || _growthPanel.IsOpen)
            {
                _approvalPanel.Hide();
                _growthPanel.Hide();
                return;
            }

            if (_countryPanel.IsOpen)
            {
                CloseCountryPanel();
                return;
            }

            if (_sectionDock.AnyOpen || _mapDock.AnyOpen)
            {
                _sectionDock.CloseAll();
                _mapDock.CloseAll();
                AudioDirector.Play(SoundId.Back);
                return;
            }

            _pause.Show();
        }

        private void OnHistoryAction(InputAction.CallbackContext context)
        {
            if (_history.IsOpen)
            {
                if (_history.AcceptsInput)
                    _history.Hide();
                return;
            }

            if (_modalClosedFrame != Time.frameCount)
                OpenHistory();
        }

        private void OnEndTurnAction(InputAction.CallbackContext context)
        {
            if (_summary.IsOpen)
            {
                _summary.Dismiss();
                return;
            }

            if (AcceptsHotkeys)
                RequestEndMonth();
        }

        private void OnConfirmAction(InputAction.CallbackContext context)
        {
            if (IsModalOpen && UiSubmit.TrySubmitSelected())
                return;

            if (_summary.IsOpen)
                _summary.Dismiss();
            else if (_end.IsOpen)
                _end.RequestNewTerm();
            else if (_confirm.IsOpen)
                _confirm.Confirm();
            else if (_settings.IsOpen)
                _settings.Hide();
            else if (_pause.IsOpen)
                _pause.Hide();
            else if (_eventPopup.IsOpen || _promisePopup.IsOpen)
                return;
            else if (_negotiation.IsOpen)
                _negotiation.Hide();
            else if (_techScreen.IsOpen)
                _techScreen.Hide();
            else if (_history.IsOpen)
                _history.Hide();
            else if (AcceptsHotkeys)
                RequestEndMonth();
        }
    }
}
