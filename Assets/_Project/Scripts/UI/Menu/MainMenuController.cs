using System;
using PresidentSimulator.Audio;
using PresidentSimulator.Controls;
using PresidentSimulator.Core;
using PresidentSimulator.Save;
using PresidentSimulator.Simulation;
using PresidentSimulator.Globe;
using PresidentSimulator.World;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace PresidentSimulator.UI
{
    public sealed class MainMenuController : MonoBehaviour
    {
        private const string CurrentSaveLost = "Текущая партия будет стёрта.";
        private const string OtherVersionSaveLost = "Сохранение из другой версии игры будет стёрто.";
        private const string NewerVersionSaveKept = "Сохранение из более новой версии игры останется в отдельном файле.";

        [SerializeField] private MapDefinition _map;
        [SerializeField] private BalanceConfig _balance;
        [SerializeField] private InputActionAsset _input;
        [SerializeField] private GlobeView _globe;
        [SerializeField] private Button _newGameButton;
        [SerializeField] private Button _continue;
        [SerializeField] private Button _settingsButton;
        [SerializeField] private Button _exit;
        [SerializeField] private TMP_Text _continueDetail;
        [SerializeField] private TMP_Text _version;
        [SerializeField] private SettingsPanel _settings;
        [SerializeField] private ConfirmDialog _confirm;
        [SerializeField] private NewGameScreen _newGame;
        [SerializeField] private ScreenFader _fader;
        [SerializeField] private CanvasGroup _menuGroup;
        [SerializeField] private LeaderCard _leader;
        [SerializeField, Min(0.01f)] private float _menuFadeSpeed = 6f;
        [SerializeField, Min(1.1f)] private float _cameraDistance = 4.2f;
        [SerializeField] private CanvasGroup _screenGroup;
        [SerializeField, Min(1.1f)] private float _gameDistance = 2.2f;
        [SerializeField, Min(0.1f)] private float _zoomSeconds = 2.2f;
        [SerializeField, Min(0.01f)] private float _screenFadeSpeed = 2.5f;

        private SaveSystem _saves;
        private InputAction _menuAction;
        private InputAction _confirmAction;
        private InputAction[] _choiceActions = Array.Empty<InputAction>();
        private bool _entering;

        private void Awake()
        {
            _saves = SaveSystem.CreateDefault();
            ControlBindings.EnsureLoaded(_input);
            _menuAction = _input.FindAction(InputActionNames.Menu, true);
            _confirmAction = _input.FindAction(InputActionNames.Confirm, true);
            _choiceActions = new[]
            {
                _input.FindAction(InputActionNames.Choice1, true),
                _input.FindAction(InputActionNames.Choice2, true),
                _input.FindAction(InputActionNames.Choice3, true)
            };
            _newGameButton.onClick.AddListener(OnNewGame);
            _newGame.Started += OnCountryChosen;
            _newGame.CountryPicked += OnCountryPicked;
            _newGame.Closed += FocusDefault;
            _newGame.Closed += ShowCurrentLeader;
            _continue.onClick.AddListener(ContinueGame);
            _settingsButton.onClick.AddListener(_settings.Show);
            _exit.onClick.AddListener(ApplicationExit.Quit);
            _settings.Closed += FocusDefault;
        }

        private void OnEnable()
        {
            _menuAction.performed += OnMenuAction;
            _confirmAction.performed += OnConfirmAction;
            foreach (var action in _choiceActions)
                action.performed += OnChoiceAction;
            _input.FindActionMap(InputActionNames.GameMap, true).Enable();
        }

        private void OnDisable()
        {
            _menuAction.performed -= OnMenuAction;
            _confirmAction.performed -= OnConfirmAction;
            foreach (var action in _choiceActions)
                action.performed -= OnChoiceAction;
        }

        private void Start()
        {
            var player = _map.FindPlayableCountry();
            _globe.Focus(player.LabelPosition, _cameraDistance);
            _version.text = "v" + Application.version;
            RefreshContinue();
            ShowCurrentLeader();
            FocusDefault();
        }

        private void Update()
        {
            if (_entering)
            {
                _screenGroup.alpha = Mathf.MoveTowards(_screenGroup.alpha, 0f, Time.unscaledDeltaTime * _screenFadeSpeed);
                return;
            }

            var covered = _settings.IsOpen || _newGame.IsOpen || _confirm.IsOpen;
            var target = covered ? 0f : 1f;
            if (Mathf.Approximately(_menuGroup.alpha, target))
                return;

            _menuGroup.alpha = Mathf.MoveTowards(_menuGroup.alpha, target, Time.unscaledDeltaTime * _menuFadeSpeed);
            _menuGroup.blocksRaycasts = !covered;
        }

        private void ShowCurrentLeader()
        {
            _leader.Show(TryLoadPlayable(out _, out var saved) ? saved : _map.FindPlayableCountry());
        }

        private void RefreshContinue()
        {
            var hasSave = TryLoadPlayable(out var state, out _);
            _continue.interactable = hasSave;
            _continueDetail.text = hasSave ? GameCalendar.Format(_balance.StartYear, state.Month) : string.Empty;
        }

        private bool TryLoadPlayable(out GameState state, out CountryDefinition country)
        {
            country = _saves.TryLoad(out state) ? _map.FindCountry(state.CountryId) : null;
            return country != null;
        }

        private void FocusDefault()
        {
            if (EventSystem.current != null)
                EventSystem.current.SetSelectedGameObject(_newGameButton.gameObject);
        }

        private void OnNewGame()
        {
            if (!_saves.HasFile)
            {
                _newGame.Show();
                return;
            }

            _confirm.Show(
                "Начать новый срок?",
                NewGameWarning(),
                "Начать",
                _newGame.Show);
        }

        private string NewGameWarning()
        {
            if (_saves.HasSave)
                return CurrentSaveLost;

            return _saves.HasNewerVersionFile ? NewerVersionSaveKept : OtherVersionSaveLost;
        }

        private void OnCountryPicked(CountryDefinition country)
        {
            _globe.SetPlayer(country);
            _globe.FlyTo(country.LabelPosition);
            _leader.Show(country);
        }

        private void OnCountryChosen(CountryDefinition country, Difficulty difficulty)
        {
            GameSession.CountryId = country.Id;
            GameSession.Difficulty = difficulty;
            StartGame(LaunchMode.NewGame, country);
        }

        private void ContinueGame()
        {
            TryLoadPlayable(out _, out var country);
            StartGame(LaunchMode.Continue, country);
        }

        private void StartGame(LaunchMode mode, CountryDefinition country)
        {
            if (_entering)
                return;

            AudioDirector.Play(SoundId.Confirm);
            GameSession.LaunchMode = mode;
            if (country == null || MotionPreference.Reduced)
            {
                _ = _fader.FadeOutAndLoadAsync(SceneNames.Game);
                return;
            }

            _ = EnterAsync(country);
        }

        private async Awaitable EnterAsync(CountryDefinition country)
        {
            _entering = true;
            _screenGroup.interactable = false;
            _screenGroup.blocksRaycasts = false;
            _globe.SetPlayer(country);
            _globe.Glide(country.LabelPosition, _gameDistance, 0f, _zoomSeconds);
            var loading = SceneLoader.Prepare(SceneNames.Game);
            while (_globe.Gliding)
            {
                await Awaitable.NextFrameAsync();
                if (this == null)
                    return;
            }

            await SceneLoader.ActivateAsync(loading);
        }

        private void OnConfirmAction(InputAction.CallbackContext context)
        {
            if (_entering)
                return;

            if (UiSubmit.TrySubmitSelected())
                return;

            if (_confirm.IsOpen)
                _confirm.Confirm();
            else if (_newGame.IsOpen)
                _newGame.Begin();
            else if (_settings.IsOpen)
                _settings.Hide();
            else
                FocusDefault();
        }

        private void OnChoiceAction(InputAction.CallbackContext context)
        {
            if (_entering)
                return;

            if (_newGame.IsOpen && !_confirm.IsOpen && !_settings.IsOpen)
                _newGame.PressDifficulty(Array.IndexOf(_choiceActions, context.action));
        }

        private void OnMenuAction(InputAction.CallbackContext context)
        {
            if (_entering)
                return;

            if (_confirm.IsOpen)
            {
                _confirm.Hide();
                FocusDefault();
                return;
            }

            if (_newGame.IsOpen)
            {
                _newGame.Hide();
                return;
            }

            if (_settings.IsOpen)
                _settings.Hide();
        }
    }
}
