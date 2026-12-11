using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PresidentSimulator.UI
{
    public sealed class KeyBindingRow : MonoBehaviour
    {
        [SerializeField] private TMP_Text _title;
        [SerializeField] private Button _button;
        [SerializeField] private TMP_Text _key;

        public event Action Clicked;

        private void Awake() => _button.onClick.AddListener(() => Clicked?.Invoke());

        public void Show(string title, string key)
        {
            _title.text = title;
            _key.text = key;
        }
    }
}
