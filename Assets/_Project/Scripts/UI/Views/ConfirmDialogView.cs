using System;
using UnityEngine.UIElements;

namespace PresidentSimulator.UI.Views
{
    public sealed class ConfirmDialogView
    {
        private readonly VisualElement _root;
        private readonly Label _title;
        private readonly Label _message;
        private readonly Button _confirm;
        private readonly Button _cancel;
        private Action _onConfirm;

        public ConfirmDialogView(VisualElement root)
        {
            _root = root;
            _title = root.Q<Label>("confirm-title");
            _message = root.Q<Label>("confirm-message");
            _confirm = root.Q<Button>("confirm-ok");
            _cancel = root.Q<Button>("confirm-cancel");
            _confirm.clicked += Confirm;
            _cancel.clicked += Hide;
        }

        public bool IsOpen => Overlay.IsShown(_root);

        public void Show(string title, string message, string confirmText, Action onConfirm)
        {
            _title.text = title;
            _message.text = message;
            _confirm.text = confirmText;
            _onConfirm = onConfirm;
            Overlay.Show(_root);
            _cancel.Focus();
        }

        public void Hide()
        {
            _onConfirm = null;
            Overlay.Hide(_root);
        }

        private void Confirm()
        {
            var action = _onConfirm;
            Hide();
            action?.Invoke();
        }
    }
}
