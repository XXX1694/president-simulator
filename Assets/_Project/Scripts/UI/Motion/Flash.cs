using UnityEngine;
using UnityEngine.UI;

namespace PresidentSimulator.UI
{
    public sealed class Flash : MonoBehaviour
    {
        [SerializeField] private Image _image;
        [SerializeField, Min(0.05f)] private float _duration = 0.6f;
        [SerializeField, Min(1f)] private float _growth = 1.08f;
        [SerializeField, Range(0f, 1f)] private float _startAlpha = 0.75f;

        private float _elapsed = float.PositiveInfinity;
        private Color _color = Color.white;

        private void OnEnable() => Clear();

        public void Play(Color color)
        {
            if (MotionPreference.Reduced)
                return;

            _color = color;
            _elapsed = 0f;
            Apply();
        }

        private void Update()
        {
            if (float.IsPositiveInfinity(_elapsed))
                return;

            _elapsed += Time.unscaledDeltaTime;
            if (_elapsed >= _duration)
            {
                Clear();
                return;
            }

            Apply();
        }

        private void Apply()
        {
            var t = UiEase.OutCubic(_elapsed / _duration);
            var color = _color;
            color.a = _startAlpha * (1f - t);
            _image.color = color;
            transform.localScale = Vector3.one * Mathf.Lerp(1f, _growth, t);
        }

        private void Clear()
        {
            _elapsed = float.PositiveInfinity;
            var color = _image.color;
            color.a = 0f;
            _image.color = color;
            transform.localScale = Vector3.one;
        }
    }
}
