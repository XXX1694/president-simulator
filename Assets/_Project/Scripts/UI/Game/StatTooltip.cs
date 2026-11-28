using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PresidentSimulator.UI
{
    [RequireComponent(typeof(CanvasGroup))]
    public sealed class StatTooltip : MonoBehaviour
    {
        private const int BottomLeft = 0;

        private static readonly Vector3[] Corners = new Vector3[4];

        [SerializeField] private CanvasGroup _group;
        [SerializeField] private RectTransform _panel;
        [SerializeField] private TMP_Text _title;
        [SerializeField] private TMP_Text _body;
        [SerializeField] private TMP_Text _note;
        [SerializeField, Min(0f)] private float _delaySeconds = 0.3f;
        [SerializeField, Min(0f)] private float _graceSeconds = 0.3f;
        [SerializeField, Min(0.01f)] private float _fadeSeconds = 0.12f;
        [SerializeField, Min(0f)] private float _gap = 8f;
        [SerializeField, Min(0f)] private float _screenMargin = 16f;

        private RectTransform _anchor;
        private float _wait;
        private float _quickUntil;

        private void Awake()
        {
            _group.alpha = 0f;
            enabled = false;
        }

        private void Update()
        {
            if (_wait > 0f)
            {
                _wait -= Time.unscaledDeltaTime;
                if (_wait > 0f)
                    return;

                Place();
            }

            _group.alpha = MotionPreference.Reduced ? 1f : Mathf.MoveTowards(_group.alpha, 1f, Time.unscaledDeltaTime / _fadeSeconds);
        }

        public void Show(RectTransform anchor, string title, string body, string note)
        {
            _anchor = anchor;
            _title.text = title;
            _body.text = body;
            _note.text = note;
            _note.gameObject.SetActive(!string.IsNullOrEmpty(note));
            enabled = true;
            if (Time.unscaledTime > _quickUntil)
            {
                _wait = _delaySeconds;
                return;
            }

            _wait = 0f;
            Place();
        }

        public void Refresh(RectTransform anchor, string body, string note)
        {
            if (_anchor != anchor)
                return;

            _body.text = body;
            _note.text = note;
            _note.gameObject.SetActive(!string.IsNullOrEmpty(note));
            if (_wait <= 0f)
                Place();
        }

        public void Hide(RectTransform anchor)
        {
            if (_anchor != anchor)
                return;

            if (_group.alpha > 0f)
                _quickUntil = Time.unscaledTime + _graceSeconds;
            _anchor = null;
            _group.alpha = 0f;
            enabled = false;
        }

        private void Place()
        {
            LayoutRebuilder.ForceRebuildLayoutImmediate(_panel);
            var parent = (RectTransform)_panel.parent;
            _anchor.GetWorldCorners(Corners);
            var corner = parent.InverseTransformPoint(Corners[BottomLeft]);
            var maxX = parent.rect.xMax - _panel.rect.width - _screenMargin;
            _panel.localPosition = new Vector3(Mathf.Min(corner.x, maxX), corner.y - _gap, 0f);
        }
    }
}
