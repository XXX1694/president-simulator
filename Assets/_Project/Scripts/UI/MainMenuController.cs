using PresidentSimulator.Core;
using PresidentSimulator.Save;
using PresidentSimulator.Simulation;
using PresidentSimulator.UI.Views;
using PresidentSimulator.World;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

namespace PresidentSimulator.UI
{
    [RequireComponent(typeof(UIDocument))]
    public sealed class MainMenuController : MonoBehaviour
    {
        [SerializeField] private UIDocument _document;
        [SerializeField] private MapDefinition _map;
        [SerializeField] private BalanceConfig _balance;
        [SerializeField] private InputActionAsset _input;
        [SerializeField, Min(1f)] private float _backgroundZoom = 1f;

        private SaveSystem _saves;
        private InputAction _menuAction;
        private SettingsPanelView _settings;
        private ConfirmDialogView _confirm;
        private ScreenFade _fade;
        private Button _newGame;
        private Button _continue;
        private Label _continueDetail;

        private void Awake()
        {
            _saves = SaveSystem.CreateDefault();
            _menuAction = _input.FindAction(InputActionNames.Menu, true);
            PanelScaler.Attach(_document);
        }

        private void OnEnable()
        {
            _menuAction.performed += OnMenuAction;
            _menuAction.Enable();
        }

        private void OnDisable()
        {
            _menuAction.performed -= OnMenuAction;
        }

        private void Start()
        {
            var root = _document.rootVisualElement;
            _fade = new ScreenFade(root.Q<VisualElement>("screen-fade"));
            _settings = new SettingsPanelView(root.Q<VisualElement>("settings"));
            _confirm = new ConfirmDialogView(root.Q<VisualElement>("confirm"));
            _newGame = root.Q<Button>("new-game");
            _continue = root.Q<Button>("continue");
            _continueDetail = root.Q<Label>("continue-detail");

            _newGame.clicked += OnNewGame;
            _continue.clicked += () => StartGame(LaunchMode.Continue);
            root.Q<Button>("settings-button").clicked += _settings.Show;
            root.Q<Button>("exit").clicked += ApplicationExit.Quit;
            _settings.Closed += () => _newGame.Focus();
            root.Q<Label>("version").text = "v" + Application.version + " · prototype";

            ShowMapBackground(root.Q<MapView>("menu-map"));
            RefreshContinue();
            _fade.FadeIn();
            _newGame.Focus();
        }

        private void ShowMapBackground(MapView map)
        {
            var player = _map.FindPlayableCountry();
            map.Show(_map, player, player.LabelPosition, _backgroundZoom);
        }

        private void RefreshContinue()
        {
            var hasSave = _saves.TryLoad(out var state);
            _continue.SetEnabled(hasSave);
            _continueDetail.text = hasSave ? GameCalendar.Format(_balance.StartYear, state.Month) : "No saved term";
        }

        private void OnNewGame()
        {
            if (!_saves.HasSave)
            {
                StartGame(LaunchMode.NewGame);
                return;
            }

            _confirm.Show(
                "Start a new term?",
                "Your current campaign will be overwritten.",
                "Start new term",
                () => StartGame(LaunchMode.NewGame));
        }

        private void StartGame(LaunchMode mode)
        {
            GameSession.LaunchMode = mode;
            _ = _fade.FadeOutAndLoadAsync(SceneNames.Game);
        }

        private void OnMenuAction(InputAction.CallbackContext context)
        {
            if (_confirm.IsOpen)
            {
                _confirm.Hide();
                _newGame.Focus();
                return;
            }

            if (_settings.IsOpen)
                _settings.Hide();
        }
    }
}
