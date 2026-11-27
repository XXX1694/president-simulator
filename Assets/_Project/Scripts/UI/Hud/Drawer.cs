using System;
using UnityEngine;

namespace PresidentSimulator.UI
{
    [RequireComponent(typeof(RectTransform), typeof(CanvasGroup))]
    public sealed class Drawer : MonoBehaviour
    {
        [SerializeField] private CanvasGroup _group;
        [SerializeField] private Vector2 _hiddenOffset = new(-60f, 0f);
        [SerializeField, Min(0.01f)] private float _duration = 0.28f;
        [SerializeField] private bool _startOpen;
        [SerializeField, Min(0f)] private float _startDelay;

        private RectTransform _rect;
        private Vector2 _home;
        private float _progress;
        private float _delay;
        private bool _ready;

        public event Action Changed;

        public bool IsOpen { get; private set; }

        private void Awake() => Prepare();

        private void Update()
        {
            if (_delay > 0f)
            {
                _delay -= Time.unscaledDeltaTime;
                return;
            }

            var target = IsOpen ? 1f : 0f;
            if (Mathf.Approximately(_progress, target))
                return;

            _progress = MotionPreference.Reduced ? target : Mathf.MoveTowards(_progress, target, Time.unscaledDeltaTime / _duration);
            Apply();
        }

        public void Open() => Set(true);

        public void Close() => Set(false);

        public void Toggle() => Set(!IsOpen);

        private void Set(bool open)
        {
            Prepare();
            if (IsOpen == open)
                return;

            IsOpen = open;
            _group.interactable = open;
            _group.blocksRaycasts = open;
            Changed?.Invoke();
        }

        private void Prepare()
        {
            if (_ready)
                return;

            _ready = true;
            _rect = (RectTransform)transform;
            _home = _rect.anchoredPosition;
            _delay = _startDelay;
            IsOpen = _startOpen;
            _group.interactable = _startOpen;
            _group.blocksRaycasts = _startOpen;
            Apply();
        }

        private void Apply()
        {
            var back = 1f - _progress;
            var eased = 1f - back * back * back;
            _rect.anchoredPosition = _home + _hiddenOffset * (1f - eased);
            _group.alpha = eased;
        }
    }
}
