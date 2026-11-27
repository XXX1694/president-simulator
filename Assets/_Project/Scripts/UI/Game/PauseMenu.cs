using System;
using UnityEngine;
using UnityEngine.UI;

namespace PresidentSimulator.UI
{
    public sealed class PauseMenu : MonoBehaviour
    {
        [SerializeField] private ModalWindow _window;
        [SerializeField] private Button _resume;
        [SerializeField] private Button _save;
        [SerializeField] private Button _settings;
        [SerializeField] private Button _mainMenu;

        public event Action SaveRequested;
        public event Action SettingsRequested;
        public event Action MainMenuRequested;

        public event Action Closed
        {
            add => _window.Closed += value;
            remove => _window.Closed -= value;
        }

        public bool IsOpen => _window.IsOpen;

        private void Awake()
        {
            _resume.onClick.AddListener(Hide);
            _save.onClick.AddListener(() => SaveRequested?.Invoke());
            _settings.onClick.AddListener(() => SettingsRequested?.Invoke());
            _mainMenu.onClick.AddListener(() => MainMenuRequested?.Invoke());
        }

        public void Show() => _window.Show();

        public void Hide() => _window.Hide();

        public void FocusDefault() => _window.Focus();
    }
}
