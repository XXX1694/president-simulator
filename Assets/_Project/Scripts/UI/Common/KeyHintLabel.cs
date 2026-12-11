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

        private void OnEnable()
        {
            ControlBindings.Changed += Refresh;
            Refresh();
        }

        private void OnDisable() => ControlBindings.Changed -= Refresh;

        private void Refresh() => _text.text = KeyHint.Compose(_title, ControlBindings.Display(_input, _control));
    }
}
