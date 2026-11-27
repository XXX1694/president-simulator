using TMPro;
using UnityEngine;

namespace PresidentSimulator.UI
{
    [RequireComponent(typeof(TMP_Text))]
    public sealed class StatDelta : MonoBehaviour
    {
        [SerializeField] private TMP_Text _text;
        [SerializeField, Min(0.1f)] private float _holdSeconds = 1.8f;
        [SerializeField, Min(0.1f)] private float _fadeSeconds = 0.6f;

        private float _timer;

        private void Awake() => _text.alpha = 0f;

        private void Update()
        {
            if (_timer <= 0f)
                return;

            _timer -= Time.unscaledDeltaTime;
            _text.alpha = Mathf.Clamp01(_timer / _fadeSeconds);
        }

        public void Show(string value, Color color)
        {
            _text.text = value;
            _text.color = color;
            _text.alpha = 1f;
            _timer = _holdSeconds + _fadeSeconds;
        }
    }
}
