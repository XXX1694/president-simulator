using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PresidentSimulator.UI
{
    public sealed class ActionButton : MonoBehaviour
    {
        [SerializeField] private Button _button;
        [SerializeField] private TMP_Text _title;
        [SerializeField] private TMP_Text _detail;
        [SerializeField] private GameObject _mark;
        [SerializeField, Range(0f, 1f)] private float _disabledAlpha = 0.45f;

        public event Action Clicked;

        private void Awake() => _button.onClick.AddListener(() => Clicked?.Invoke());

        public void Show(string title, string detail, bool available, bool done = false)
        {
            _title.text = title;
            _detail.text = detail;
            _button.interactable = available;
            var alpha = available || done ? 1f : _disabledAlpha;
            _title.alpha = alpha;
            _detail.alpha = alpha;
            _mark.SetActive(done);
            gameObject.SetActive(true);
        }

        public void Hide() => gameObject.SetActive(false);
    }
}
