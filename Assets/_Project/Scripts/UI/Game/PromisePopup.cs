using System;
using System.Collections.Generic;
using PresidentSimulator.Controls;
using PresidentSimulator.Promises;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace PresidentSimulator.UI
{
    public sealed class PromisePopup : MonoBehaviour
    {
        [SerializeField] private ModalWindow _window;
        [SerializeField] private InputActionAsset _input;
        [SerializeField] private Button[] _choices = Array.Empty<Button>();
        [SerializeField] private TMP_Text[] _labels = Array.Empty<TMP_Text>();

        private List<PromiseDefinition> _offers = new();

        public event Action<PromiseDefinition> Chosen;

        public bool IsOpen => _window.IsOpen;

        private void Awake()
        {
            for (var i = 0; i < _choices.Length; i++)
            {
                var index = i;
                _choices[i].onClick.AddListener(() => Choose(index));
            }
        }

        public void Show(List<PromiseDefinition> offers)
        {
            _offers = offers;
            for (var i = 0; i < _choices.Length; i++)
            {
                var available = i < offers.Count;
                _choices[i].gameObject.SetActive(available);
                if (available)
                    _labels[i].text = $"{KeyHint.Compose(offers[i].Title, ControlBindings.Display(_input, ControlAction.Choice1 + i))}\n<size=80%><alpha=#CC>на выборах {Format.SignedInt(Mathf.RoundToInt(offers[i].Bonus))} или {Format.SignedInt(-Mathf.RoundToInt(offers[i].Penalty))}";
            }

            _window.Show();
        }

        public void Press(int index)
        {
            if (index >= 0 && index < _choices.Length)
                UiSubmit.TryPress(_choices[index]);
        }

        private void Choose(int index)
        {
            if (index >= _offers.Count || !_window.AcceptsInput)
                return;

            var promise = _offers[index];
            _window.Hide();
            Chosen?.Invoke(promise);
        }
    }
}
