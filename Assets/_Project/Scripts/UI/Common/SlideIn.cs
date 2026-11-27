using UnityEngine;

namespace PresidentSimulator.UI
{
    [RequireComponent(typeof(RectTransform))]
    public sealed class SlideIn : MonoBehaviour
    {
        [SerializeField] private Vector2 _offset = new(0f, 80f);
        [SerializeField, Min(0f)] private float _delay;
        [SerializeField, Min(0.01f)] private float _duration = 0.45f;

        private RectTransform _rect;
        private Vector2 _home;
        private bool _hasHome;
        private int _runId;

        private void OnEnable()
        {
            _rect = (RectTransform)transform;
            if (!_hasHome)
            {
                _home = _rect.anchoredPosition;
                _hasHome = true;
            }

            _ = Play(++_runId);
        }

        private void OnDisable()
        {
            _runId++;
            if (_hasHome)
                _rect.anchoredPosition = _home;
        }

        private async Awaitable Play(int id)
        {
            if (MotionPreference.Reduced)
            {
                _rect.anchoredPosition = _home;
                return;
            }

            _rect.anchoredPosition = _home + _offset;
            if (_delay > 0f)
                await Awaitable.WaitForSecondsAsync(_delay);

            var elapsed = 0f;
            while (elapsed < _duration)
            {
                if (id != _runId || this == null)
                    return;

                elapsed += Time.unscaledDeltaTime;
                var t = Mathf.Clamp01(elapsed / _duration);
                var eased = 1f - Mathf.Pow(1f - t, 3f);
                _rect.anchoredPosition = Vector2.LerpUnclamped(_home + _offset, _home, eased);
                await Awaitable.NextFrameAsync();
            }

            if (id == _runId && this != null)
                _rect.anchoredPosition = _home;
        }
    }
}
