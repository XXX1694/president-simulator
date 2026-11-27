using UnityEngine;

namespace PresidentSimulator.UI
{
    public sealed class PopIn : MonoBehaviour
    {
        [SerializeField, Min(0f)] private float _delay;
        [SerializeField, Min(0.01f)] private float _duration = 0.4f;
        [SerializeField, Min(0f)] private float _overshoot = 1.8f;

        private float _elapsed;

        private void OnEnable()
        {
            _elapsed = MotionPreference.Reduced ? _duration : -_delay;
            transform.localScale = MotionPreference.Reduced ? Vector3.one : Vector3.zero;
        }

        private void Update()
        {
            if (_elapsed >= _duration)
                return;

            _elapsed = Mathf.Min(_elapsed + Time.unscaledDeltaTime, _duration);
            var back = Mathf.Clamp01(_elapsed / _duration) - 1f;
            transform.localScale = Vector3.one * (1f + (_overshoot + 1f) * back * back * back + _overshoot * back * back);
        }
    }
}
