using PresidentSimulator.Audio;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace PresidentSimulator.UI
{
    public sealed class ButtonFeel : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
    {
        private const float Settle = 0.0005f;

        [SerializeField] private SoundId _clickSound = SoundId.Click;
        [SerializeField] private bool _hoverSound = true;
        [SerializeField, Min(1f)] private float _hoverScale = 1.025f;
        [SerializeField, Range(0.5f, 1f)] private float _pressedScale = 0.97f;
        [SerializeField, Min(0.01f)] private float _speed = 14f;

        private Selectable _selectable;
        private bool _hovered;
        private bool _pressed;
        private float _scale = 1f;

        private void Awake()
        {
            _selectable = GetComponent<Selectable>();
            if (_selectable is Button button)
                button.onClick.AddListener(() => AudioDirector.Play(_clickSound));
        }

        private void OnDisable()
        {
            _hovered = false;
            _pressed = false;
            _scale = 1f;
            transform.localScale = Vector3.one;
        }

        private void Update()
        {
            var target = !IsActive ? 1f : _pressed ? _pressedScale : _hovered ? _hoverScale : 1f;
            if (Mathf.Approximately(_scale, target))
                return;

            _scale = Mathf.MoveTowards(_scale, target, Time.unscaledDeltaTime * _speed * Mathf.Abs(target - _scale) + Settle);
            transform.localScale = Vector3.one * _scale;
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            _hovered = true;
            if (_hoverSound && IsActive)
                AudioDirector.Play(SoundId.Hover);
        }

        public void OnPointerExit(PointerEventData eventData) => _hovered = false;

        public void OnPointerDown(PointerEventData eventData) => _pressed = true;

        public void OnPointerUp(PointerEventData eventData) => _pressed = false;

        private bool IsActive => _selectable == null || _selectable.IsInteractable();
    }
}
