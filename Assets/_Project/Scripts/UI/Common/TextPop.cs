using TMPro;
using UnityEngine;

namespace PresidentSimulator.UI
{
    public sealed class TextPop : MonoBehaviour
    {
        [SerializeField] private TMP_Text _text;
        [SerializeField] private Vector2 _squash = new(1.22f, 0.8f);
        [SerializeField, Min(0.01f)] private float _duration = 0.18f;
        [SerializeField, Min(0f)] private float _overshoot = 1.7f;

        private string _last;
        private float _elapsed = float.MaxValue;

        private void OnEnable()
        {
            _last = _text.text;
            TMPro_EventManager.TEXT_CHANGED_EVENT.Add(OnTextChanged);
        }

        private void OnDisable()
        {
            TMPro_EventManager.TEXT_CHANGED_EVENT.Remove(OnTextChanged);
            _elapsed = float.MaxValue;
            _text.rectTransform.localScale = Vector3.one;
        }

        private void Update()
        {
            if (_elapsed >= _duration)
                return;

            _elapsed += Time.unscaledDeltaTime;
            var back = Mathf.Clamp01(_elapsed / _duration) - 1f;
            var eased = 1f + (_overshoot + 1f) * back * back * back + _overshoot * back * back;
            var scale = _elapsed >= _duration ? Vector2.one : Vector2.LerpUnclamped(_squash, Vector2.one, eased);
            _text.rectTransform.localScale = new Vector3(scale.x, scale.y, 1f);
        }

        private void OnTextChanged(Object changed)
        {
            if (changed != _text || _text.text == _last)
                return;

            _last = _text.text;
            if (!MotionPreference.Reduced)
                _elapsed = 0f;
        }
    }
}
