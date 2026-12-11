using PresidentSimulator.Controls;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

namespace PresidentSimulator.UI
{
    public sealed class KeyHintLabel : MonoBehaviour
    {
        [SerializeField] private TMP_Text _text;
        [SerializeField] private InputActionAsset _input;
        [SerializeField] private ControlAction _control;
        [SerializeField] private string _title;
        [SerializeField] private bool _stacked;

        private void OnEnable()
        {
            ControlBindings.Changed += Refresh;
            Refresh();
        }

        private void OnDisable() => ControlBindings.Changed -= Refresh;

        private void Refresh()
        {
            var key = ControlBindings.Display(_input, _control);
            _text.text = _stacked ? KeyHint.ComposeStacked(_title, key) : KeyHint.Compose(_title, key);
        }
    }
}
