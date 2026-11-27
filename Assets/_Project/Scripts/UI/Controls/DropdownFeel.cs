using PresidentSimulator.Audio;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace PresidentSimulator.UI
{
    public sealed class DropdownFeel : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        private const float HalfTurn = 180f;

        [SerializeField] private TMP_Dropdown _dropdown;
        [SerializeField] private RectTransform _arrow;
        [SerializeField] private Graphic _rim;
        [SerializeField] private Color _rimNormal = Color.gray;
        [SerializeField] private Color _rimActive = Color.white;
        [SerializeField, Min(0.01f)] private float _speed = 9f;

        private bool _expanded;
        private bool _hovered;
        private float _turn;
        private float _active;

        private void Awake() => _dropdown.onValueChanged.AddListener(_ => AudioDirector.Play(SoundId.Confirm));

        private void OnEnable()
        {
            _expanded = false;
            _hovered = false;
            _turn = 0f;
            _active = 0f;
            Apply();
        }

        private void Update()
        {
            var expanded = _dropdown.IsExpanded;
            if (expanded != _expanded)
            {
                _expanded = expanded;
                AudioDirector.Play(expanded ? SoundId.Select : SoundId.Back);
            }

            var turnTarget = expanded ? 1f : 0f;
            var activeTarget = expanded || _hovered ? 1f : 0f;
            if (Mathf.Approximately(_turn, turnTarget) && Mathf.Approximately(_active, activeTarget))
                return;

            _turn = Mathf.MoveTowards(_turn, turnTarget, Time.unscaledDeltaTime * _speed);
            _active = Mathf.MoveTowards(_active, activeTarget, Time.unscaledDeltaTime * _speed);
            Apply();
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            _hovered = true;
            AudioDirector.Play(SoundId.Hover);
        }

        public void OnPointerExit(PointerEventData eventData) => _hovered = false;

        private void Apply()
        {
            _arrow.localRotation = Quaternion.Euler(0f, 0f, HalfTurn * Mathf.SmoothStep(0f, 1f, _turn));
            _rim.color = Color.Lerp(_rimNormal, _rimActive, _active);
        }
    }
}
