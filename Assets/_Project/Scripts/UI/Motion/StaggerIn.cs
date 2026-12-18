using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace PresidentSimulator.UI
{
    public sealed class StaggerIn : MonoBehaviour
    {
        [SerializeField, Min(0f)] private float _step = 0.045f;
        [SerializeField, Min(0.01f)] private float _duration = 0.32f;
        [SerializeField, Range(0.5f, 1f)] private float _startScale = 0.94f;
        [SerializeField, Min(0f)] private float _overshoot = 1.2f;

        private readonly List<(RectTransform Item, CanvasGroup Group)> _items = new();
        private float _elapsed = float.PositiveInfinity;
        private Drawer _drawer;
        private ModalWindow _window;

        private void Awake()
        {
            _drawer = GetComponent<Drawer>();
            _window = GetComponentInParent<ModalWindow>(true);
            if (_drawer != null)
                _drawer.Changed += OnDrawerChanged;
            if (_window != null)
                _window.Opened += Play;
        }

        private void OnDestroy()
        {
            if (_drawer != null)
                _drawer.Changed -= OnDrawerChanged;
            if (_window != null)
                _window.Opened -= Play;
        }

        private void OnEnable()
        {
            if (_drawer == null && _window == null)
                Play();
        }

        private void OnDisable() => Finish();

        public void Play()
        {
            Collect();
            if (MotionPreference.Reduced)
            {
                Finish();
                return;
            }

            _elapsed = 0f;
            Apply();
        }

        private void Update()
        {
            if (float.IsPositiveInfinity(_elapsed))
                return;

            _elapsed += Time.unscaledDeltaTime;
            Apply();
            if (_elapsed >= _step * _items.Count + _duration)
                Finish();
        }

        private void OnDrawerChanged()
        {
            if (_drawer.IsOpen)
                Play();
        }

        private void Collect()
        {
            _items.Clear();
            foreach (RectTransform child in transform)
            {
                if (!child.gameObject.activeSelf || (child.TryGetComponent<LayoutElement>(out var layout) && layout.ignoreLayout))
                    continue;

                if (!child.TryGetComponent<CanvasGroup>(out var group))
                    group = child.gameObject.AddComponent<CanvasGroup>();
                _items.Add((child, group));
            }
        }

        private void Apply()
        {
            for (var i = 0; i < _items.Count; i++)
            {
                var t = UiEase.Stagger(_elapsed, i, _step, _duration);
                _items[i].Group.alpha = UiEase.OutCubic(t);
                _items[i].Item.localScale = Vector3.one * Mathf.LerpUnclamped(_startScale, 1f, UiEase.OutBack(t, _overshoot));
            }
        }

        private void Finish()
        {
            _elapsed = float.PositiveInfinity;
            foreach (var (item, group) in _items)
            {
                if (item == null)
                    continue;

                group.alpha = 1f;
                item.localScale = Vector3.one;
            }
        }
    }
}
