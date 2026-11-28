using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PresidentSimulator.UI
{
    public sealed class AlertRow : MonoBehaviour
    {
        [SerializeField] private Graphic _dot;
        [SerializeField] private TMP_Text _text;
        [SerializeField] private Button _button;

        public event Action Clicked;

        private void Awake() => _button.onClick.AddListener(() => Clicked?.Invoke());

        public void Show(string text, Color color)
        {
            _text.text = text;
            _dot.color = color;
            gameObject.SetActive(true);
        }

        public void Hide() => gameObject.SetActive(false);
    }
}
