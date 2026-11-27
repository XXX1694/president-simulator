using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace PresidentSimulator.UI
{
    public sealed class HudIcon : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        [SerializeField] private RectTransform _body;
        [SerializeField] private Graphic _ring;
        [SerializeField] private CanvasGroup _label;
        [SerializeField] private RectTransform _labelRect;
        [SerializeField] private Vector2 _labelSlide = new(-10f, 0f);
        [SerializeField] private Color _ringIdle = Color.gray;
        [SerializeField] private Color _ringSelected = Color.white;
        [SerializeField, Min(1f)] private float _hoverScale = 1.14f;
        [SerializeField, Min(0.01f)] private float _speed = 10f;

        private Vector2 _labelHome;
        private bool _measured;
        private bool _hovered;
        private bool _selected;
        private float _hover;

        private void OnEnable()
        {
            Measure();
            _hovered = false;
            _hover = 0f;
            Apply();
        }

        private void Update()
        {
            var target = _hovered ? 1f : 0f;
            if (Mathf.Approximately(_hover, target))
                return;

            _hover = Mathf.MoveTowards(_hover, target, Time.unscaledDeltaTime * _speed);
            Apply();
        }

        public void SetSelected(bool selected)
        {
            _selected = selected;
            _ring.color = selected ? _ringSelected : _ringIdle;
        }

        public void OnPointerEnter(PointerEventData eventData) => _hovered = true;

        public void OnPointerExit(PointerEventData eventData) => _hovered = false;

        private void Measure()
        {
            if (_measured)
                return;

            _measured = true;
            _labelHome = _labelRect.anchoredPosition;
            _ring.color = _selected ? _ringSelected : _ringIdle;
        }

        private void Apply()
        {
            var eased = Mathf.SmoothStep(0f, 1f, _hover);
            _body.localScale = Vector3.one * Mathf.Lerp(1f, _hoverScale, eased);
            _label.alpha = eased;
            _labelRect.anchoredPosition = _labelHome + _labelSlide * (1f - eased);
        }
    }
}
