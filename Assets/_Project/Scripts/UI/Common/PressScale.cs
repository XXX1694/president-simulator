using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace PresidentSimulator.UI
{
    public sealed class PressScale : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
    {
        private const float HoverScale = 1.025f;
        private const float PressedScale = 0.97f;
        private const float Speed = 14f;

        private Selectable _selectable;
        private bool _hovered;
        private bool _pressed;
        private float _scale = 1f;

        private void Awake() => _selectable = GetComponent<Selectable>();

        private void OnDisable()
        {
            _hovered = false;
            _pressed = false;
            _scale = 1f;
            transform.localScale = Vector3.one;
        }

        private void Update()
        {
            var active = _selectable == null || _selectable.interactable;
            var target = !active ? 1f : _pressed ? PressedScale : _hovered ? HoverScale : 1f;
            if (Mathf.Approximately(_scale, target))
                return;

            _scale = Mathf.MoveTowards(_scale, target, Time.unscaledDeltaTime * Speed * Mathf.Abs(target - _scale) + 0.0005f);
            transform.localScale = Vector3.one * _scale;
        }

        public void OnPointerEnter(PointerEventData eventData) => _hovered = true;

        public void OnPointerExit(PointerEventData eventData) => _hovered = false;

        public void OnPointerDown(PointerEventData eventData) => _pressed = true;

        public void OnPointerUp(PointerEventData eventData) => _pressed = false;
    }
}
