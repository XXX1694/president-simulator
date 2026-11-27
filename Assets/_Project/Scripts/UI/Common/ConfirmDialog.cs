using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PresidentSimulator.UI
{
    public sealed class ConfirmDialog : MonoBehaviour
    {
        [SerializeField] private ModalWindow _window;
        [SerializeField] private TMP_Text _title;
        [SerializeField] private TMP_Text _message;
        [SerializeField] private TMP_Text _confirmLabel;
        [SerializeField] private Button _confirm;
        [SerializeField] private Button _cancel;

        private Action _onConfirm;

        public bool IsOpen => _window.IsOpen;

        private void Awake()
        {
            _confirm.onClick.AddListener(Confirm);
            _cancel.onClick.AddListener(Hide);
        }

        public void Show(string title, string message, string confirmText, Action onConfirm)
        {
            _title.text = title;
            _message.text = message;
            _confirmLabel.text = confirmText;
            _onConfirm = onConfirm;
            _window.Show();
        }

        public void Hide()
        {
            _onConfirm = null;
            _window.Hide();
        }

        private void Confirm()
        {
            var action = _onConfirm;
            Hide();
            action?.Invoke();
        }
    }
}
