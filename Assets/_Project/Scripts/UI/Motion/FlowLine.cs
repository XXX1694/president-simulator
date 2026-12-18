using UnityEngine;
using UnityEngine.UI;

namespace PresidentSimulator.UI
{
    public sealed class FlowLine : MonoBehaviour
    {
        [SerializeField] private RectTransform _track;
        [SerializeField] private Image _spark;
        [SerializeField, Min(0.1f)] private float _period = 1.3f;
        [SerializeField, Range(0f, 1f)] private float _phase;

        private Color _color = Color.white;

        public void Show(Color color)
        {
            _color = color;
            gameObject.SetActive(!MotionPreference.Reduced);
        }

        public void Hide() => gameObject.SetActive(false);

        private void Update()
        {
            var t = UiEase.Loop(Time.unscaledTime + _phase * _period, _period);
            var height = _track.rect.height;
            ((RectTransform)_spark.transform).anchoredPosition = new Vector2(0f, height * (0.5f - t));
            var color = _color;
            color.a = Mathf.Sin(t * Mathf.PI);
            _spark.color = color;
        }
    }
}
