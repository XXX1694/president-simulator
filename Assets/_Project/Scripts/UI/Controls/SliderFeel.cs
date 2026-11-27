using PresidentSimulator.Audio;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace PresidentSimulator.UI
{
    public sealed class SliderFeel : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
    {
        private const float HoverEmphasis = 0.45f;

        [SerializeField] private Slider _slider;
        [SerializeField] private RectTransform _knob;
        [SerializeField] private Graphic _glow;
        [SerializeField] private CanvasGroup _group;
        [SerializeField, Min(1f)] private float _dragScale = 1.22f;
        [SerializeField, Range(0f, 1f)] private float _glowAlpha = 0.55f;
        [SerializeField, Range(0f, 1f)] private float _disabledAlpha = 0.45f;
        [SerializeField, Min(0.01f)] private float _speed = 9f;
        [SerializeField, Min(1)] private int _tickSteps = 20;
        [SerializeField, Min(0f)] private float _tickInterval = 0.04f;
        [SerializeField, Min(0.1f)] private float _lowPitch = 0.9f;
        [SerializeField, Min(0.1f)] private float _highPitch = 1.3f;

        private bool _hovered;
        private bool _dragged;
        private float _emphasis;
        private int _lastStep;
        private float _lastTick;

        private void Awake() => _slider.onValueChanged.AddListener(_ => Tick());

        private void OnEnable()
        {
            _hovered = false;
            _dragged = false;
            _emphasis = 0f;
            _lastStep = Step;
            Apply();
        }

        private void Update()
        {
            var active = _slider.IsInteractable();
            _group.alpha = active ? 1f : _disabledAlpha;
            var target = !active ? 0f : _dragged ? 1f : _hovered ? HoverEmphasis : 0f;
            if (Mathf.Approximately(_emphasis, target))
                return;

            _emphasis = Mathf.MoveTowards(_emphasis, target, Time.unscaledDeltaTime * _speed);
            Apply();
        }

        public void OnPointerEnter(PointerEventData eventData) => _hovered = true;

        public void OnPointerExit(PointerEventData eventData) => _hovered = false;

        public void OnPointerDown(PointerEventData eventData) => _dragged = true;

        public void OnPointerUp(PointerEventData eventData) => _dragged = false;

        private int Step => Mathf.RoundToInt(_slider.normalizedValue * _tickSteps);

        private void Tick()
        {
            var step = Step;
            if (step == _lastStep)
                return;

            _lastStep = step;
            if (Time.unscaledTime - _lastTick < _tickInterval)
                return;

            _lastTick = Time.unscaledTime;
            AudioDirector.Play(SoundId.Tick, Mathf.Lerp(_lowPitch, _highPitch, _slider.normalizedValue));
        }

        private void Apply()
        {
            _knob.localScale = Vector3.one * Mathf.Lerp(1f, _dragScale, _emphasis);
            var color = _glow.color;
            color.a = _glowAlpha * _emphasis;
            _glow.color = color;
        }
    }
}
