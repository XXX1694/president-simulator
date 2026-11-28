using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PresidentSimulator.UI
{
    public sealed class AttentionRow : MonoBehaviour
    {
        [SerializeField] private Graphic _stripe;
        [SerializeField] private TMP_Text _text;
        [SerializeField] private Button _link;
        [SerializeField] private TMP_Text _linkLabel;

        public event Action Clicked;

        private void Awake() => _link.onClick.AddListener(() => Clicked?.Invoke());

        public void Show(string text, Color color, string action)
        {
            _text.text = text;
            _stripe.color = color;
            _linkLabel.text = action;
            _link.gameObject.SetActive(!string.IsNullOrEmpty(action));
            gameObject.SetActive(true);
        }

        public void Hide() => gameObject.SetActive(false);
    }
}
