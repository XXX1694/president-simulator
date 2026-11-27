using PresidentSimulator.Audio;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace PresidentSimulator.UI
{
    public sealed class ToggleFeel : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        [SerializeField] private Toggle _toggle;
        [SerializeField] private CanvasGroup _group;
        [SerializeField] private Graphic _track;
        [SerializeField] private RectTransform _thumb;
        [SerializeField] private Graphic _thumbGraphic;
        [SerializeField] private Graphic _glow;
        [SerializeField] private Color _trackOff = Color.black;
        [SerializeField] private Color _trackOn = Color.yellow;
        [SerializeField] private Color _thumbOff = Color.gray;
        [SerializeField] private Color _thumbOn = Color.white;
        [SerializeField, Min(0f)] private float _travel = 12f;
        [SerializeField, Range(0f, 1f)] private float _offScale = 1f;
        [SerializeField, Min(0.01f)] private float _duration = 0.18f;
        [SerializeField, Min(0f)] private float _stretch = 0.22f;
        [SerializeField, Min(0f)] private float _overshoot = 1.7f;
        [SerializeField, Min(1f)] private float _hoverScale = 1.1f;
        [SerializeField, Range(0f, 1f)] private float _glowAlpha = 0.5f;
        [SerializeField, Range(0f, 1f)] private float _disabledAlpha = 0.45f;
        [SerializeField, Min(0.01f)] private float _hoverSpeed = 9f;

        private float _progress;
        private float _hover;
        private bool _hovered;

        private void Awake() => _toggle.onValueChanged.AddListener(on => AudioDirector.Play(on ? SoundId.SwitchOn : SoundId.SwitchOff));

        private void OnEnable()
        {
            _progress = Target;
            _hovered = false;
            _hover = 0f;
            Apply();
        }

        private void Update()
        {
            var active = _toggle.IsInteractable();
            _group.alpha = active ? 1f : _disabledAlpha;
            var hoverTarget = _hovered && active ? 1f : 0f;
            if (Mathf.Approximately(_progress, Target) && Mathf.Approximately(_hover, hoverTarget))
                return;

            _progress = Mathf.MoveTowards(_progress, Target, Time.unscaledDeltaTime / _duration);
            _hover = Mathf.MoveTowards(_hover, hoverTarget, Time.unscaledDeltaTime * _hoverSpeed);
            Apply();
        }

        public void OnPointerEnter(PointerEventData eventData) => _hovered = true;

        public void OnPointerExit(PointerEventData eventData) => _hovered = false;

        private float Target => _toggle.isOn ? 1f : 0f;

        private void Apply()
        {
            var eased = Mathf.SmoothStep(0f, 1f, _progress);
            var size = Mathf.Max(0f, Mathf.LerpUnclamped(_offScale, 1f, Pop(_progress))) * Mathf.Lerp(1f, _hoverScale, _hover);
            _track.color = Color.Lerp(_trackOff, _trackOn, eased);
            _thumb.anchoredPosition = new Vector2(Mathf.Lerp(-_travel, _travel, eased), 0f);
            _thumb.localScale = new Vector3(size * (1f + _stretch * Mathf.Sin(_progress * Mathf.PI)), size, 1f);
            _thumbGraphic.color = Color.Lerp(_thumbOff, _thumbOn, eased);
            var glow = _glow.color;
            glow.a = _glowAlpha * _hover;
            _glow.color = glow;
        }

        private float Pop(float progress)
        {
            var back = progress - 1f;
            return 1f + (_overshoot + 1f) * back * back * back + _overshoot * back * back;
        }
    }
}
