using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace PresidentSimulator.UI
{
    [RequireComponent(typeof(CanvasGroup))]
    public sealed class ModalWindow : MonoBehaviour
    {
        private const float HiddenScale = 0.95f;
        private const float InputGuardSeconds = 0.4f;

        [SerializeField] private CanvasGroup _group;
        [SerializeField] private RectTransform _card;
        [SerializeField] private Selectable _defaultSelection;
        [SerializeField, Min(0.01f)] private float _fadeSeconds = 0.18f;

        private int _animationId;
        private float _shownAt;

        public event Action Closed;
        public event Action Opened;

        public bool IsOpen { get; private set; }

        public bool AcceptsInput => IsOpen && Time.unscaledTime - _shownAt >= InputGuardSeconds;

        private void Awake()
        {
            if (!IsOpen)
                SetVisible(false, 0f);
        }

        public void Show()
        {
            if (IsOpen)
                return;

            IsOpen = true;
            _shownAt = Time.unscaledTime;
            gameObject.SetActive(true);
            transform.SetAsLastSibling();
            _ = Animate(true);
            Focus();
            Opened?.Invoke();
        }

        public void Hide()
        {
            if (!IsOpen)
                return;

            IsOpen = false;
            _ = Animate(false);
            Closed?.Invoke();
        }

        public void Focus()
        {
            if (EventSystem.current != null)
                EventSystem.current.SetSelectedGameObject(_defaultSelection != null ? _defaultSelection.gameObject : null);
        }

        private async Awaitable Animate(bool show)
        {
            var id = ++_animationId;
            _group.interactable = show;
            _group.blocksRaycasts = show;
            var start = _group.alpha;
            var target = show ? 1f : 0f;
            var elapsed = 0f;
            while (elapsed < _fadeSeconds)
            {
                elapsed += Time.unscaledDeltaTime;
                SetVisible(true, Mathf.Lerp(start, target, UiEase.OutCubic(elapsed / _fadeSeconds)));
                await Awaitable.NextFrameAsync();
                if (id != _animationId || this == null)
                    return;
            }

            SetVisible(show, target);
        }

        private void SetVisible(bool active, float alpha)
        {
            _group.alpha = alpha;
            _group.interactable = active && IsOpen;
            _group.blocksRaycasts = active && IsOpen;
            if (_card != null)
                _card.localScale = Vector3.one * Mathf.Lerp(HiddenScale, 1f, alpha);
            if (!active)
                gameObject.SetActive(false);
        }
    }
}
