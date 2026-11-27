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
        [SerializeField] private MapDefinition _map;
        [SerializeField] private BalanceConfig _balance;
        [SerializeField] private InputActionAsset _input;
        [SerializeField] private GlobeView _globe;
        [SerializeField] private Button _newGame;
        [SerializeField] private Button _continue;
        [SerializeField] private Button _settingsButton;
        [SerializeField] private Button _exit;
        [SerializeField] private TMP_Text _continueDetail;
        [SerializeField] private TMP_Text _version;
        [SerializeField] private SettingsPanel _settings;
        [SerializeField] private ConfirmDialog _confirm;
        [SerializeField] private ScreenFader _fader;
        [SerializeField, Min(1.1f)] private float _cameraDistance = 4.2f;

        private SaveSystem _saves;
        private InputAction _menuAction;

        private void Awake()
        {
            _saves = SaveSystem.CreateDefault();
            _menuAction = _input.FindAction(InputActionNames.Menu, true);
            _newGame.onClick.AddListener(OnNewGame);
            _continue.onClick.AddListener(() => StartGame(LaunchMode.Continue));
            _settingsButton.onClick.AddListener(_settings.Show);
            _exit.onClick.AddListener(ApplicationExit.Quit);
            _settings.Closed += FocusDefault;
        }

        private void OnEnable()
        {
            _menuAction.performed += OnMenuAction;
            _menuAction.Enable();
        }

        private void OnDisable() => _menuAction.performed -= OnMenuAction;

        private void Start()
        {
            var player = _map.FindPlayableCountry();
            _globe.Focus(player.LabelPosition, _cameraDistance);
            _version.text = "Версия " + Application.version + " · прототип";
            RefreshContinue();
            FocusDefault();
        }

        private void RefreshContinue()
        {
            var hasSave = _saves.TryLoad(out var state);
            _continue.interactable = hasSave;
            _continueDetail.text = hasSave ? GameCalendar.Format(_balance.StartYear, state.Month) : "Сохранённой игры нет";
        }

        private void FocusDefault()
        {
            if (EventSystem.current != null)
                EventSystem.current.SetSelectedGameObject(_newGame.gameObject);
        }

        private void OnNewGame()
        {
            if (!_saves.HasSave)
            {
                StartGame(LaunchMode.NewGame);
                return;
            }

            _confirm.Show(
                "Начать новый срок?",
                "Текущая партия будет перезаписана.",
                "Начать заново",
                () => StartGame(LaunchMode.NewGame));
        }

        private void StartGame(LaunchMode mode)
        {
            GameSession.LaunchMode = mode;
            _ = _fader.FadeOutAndLoadAsync(SceneNames.Game);
        }

        private void OnMenuAction(InputAction.CallbackContext context)
        {
            if (_confirm.IsOpen)
            {
                _confirm.Hide();
                FocusDefault();
                return;
            }

            if (_settings.IsOpen)
                _settings.Hide();
        }
    }
}
