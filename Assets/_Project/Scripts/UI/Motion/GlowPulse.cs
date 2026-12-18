using UnityEngine;
using UnityEngine.UI;

namespace PresidentSimulator.UI
{
    public sealed class GlowPulse : MonoBehaviour
    {
        [SerializeField] private Image _image;
        [SerializeField] private Vector2 _alphaRange = new(0.25f, 0.85f);
        [SerializeField, Min(0.1f)] private float _period = 1.8f;

        private Color _color = Color.white;
        private float _strength = 1f;

        public void Show(Color color, float strength = 1f)
        {
            _color = color;
            _strength = strength;
            gameObject.SetActive(true);
            Apply();
        }

        public void Hide() => gameObject.SetActive(false);

        private void Update() => Apply();

        private void Apply()
        {
            var breath = MotionPreference.Reduced ? 0.6f : UiEase.Breath(Time.unscaledTime, _period);
            var color = _color;
            color.a = Mathf.Lerp(_alphaRange.x, _alphaRange.y, breath) * _strength;
            _image.color = color;
        }
    }
}
