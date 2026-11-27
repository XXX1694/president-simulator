using System;
using UnityEngine.UIElements;

namespace PresidentSimulator.UI.Views
{
    public sealed class PauseMenuView
    {
        private readonly VisualElement _root;
        private readonly Button _resume;

        public PauseMenuView(VisualElement root)
        {
            _root = root;
            _resume = root.Q<Button>("pause-resume");
            _resume.clicked += Hide;
            root.Q<Button>("pause-save").clicked += () => SaveRequested?.Invoke();
            root.Q<Button>("pause-settings").clicked += () => SettingsRequested?.Invoke();
            root.Q<Button>("pause-main-menu").clicked += () => MainMenuRequested?.Invoke();
        }

        public event Action SaveRequested;
        public event Action SettingsRequested;
        public event Action MainMenuRequested;
        public event Action Closed;

        public bool IsOpen => Overlay.IsShown(_root);

        public void Show()
        {
            Overlay.Show(_root);
            _resume.Focus();
        }

        public void Hide()
        {
            if (!IsOpen)
                return;

            Overlay.Hide(_root);
            Closed?.Invoke();
        }

        public void FocusDefault() => _resume.Focus();
    }
}
