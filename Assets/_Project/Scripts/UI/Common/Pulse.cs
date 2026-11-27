using UnityEngine;
using UnityEngine.UI;

namespace PresidentSimulator.UI
{
    public sealed class Pulse : MonoBehaviour
    {
        [SerializeField] private Graphic _graphic;
        [SerializeField, Range(0f, 1f)] private float _minAlpha = 0.15f;
        [SerializeField, Range(0f, 1f)] private float _maxAlpha = 0.6f;
        [SerializeField, Min(1f)] private float _maxScale = 1.06f;
        [SerializeField, Min(0.01f)] private float _period = 2.4f;

        private void Update()
        {
            var wave = MotionPreference.Reduced ? 0.5f : 0.5f - 0.5f * Mathf.Cos(Time.unscaledTime / _period * Mathf.PI * 2f);
            var color = _graphic.color;
            color.a = Mathf.Lerp(_minAlpha, _maxAlpha, wave);
            _graphic.color = color;
            _graphic.rectTransform.localScale = Vector3.one * Mathf.Lerp(1f, _maxScale, wave);
        }
    }
}
