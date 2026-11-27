using System;
using System.Collections.Generic;
using PresidentSimulator.World;
using UnityEngine;
using UnityEngine.EventSystems;

namespace PresidentSimulator.UI.Map
{
    public sealed class MapView : MonoBehaviour, IDragHandler, IScrollHandler, IPointerClickHandler
    {
        private const float WheelZoomStep = 1.12f;

        [SerializeField] private RectTransform _viewport;
        [SerializeField] private RectTransform _content;
        [SerializeField] private MapDefinition _map;
        [SerializeField, Min(1f)] private float _pixelsPerDegree = 100f;
        [SerializeField, Min(1f)] private float _maxZoom = 4f;
        [SerializeField] private bool _interactive = true;
        [SerializeField] private List<CountryShape> _countries = new();

        private float _zoom = 1f;
        private CountryShape _selected;

        public event Action<CountryDefinition> CountrySelected;

        public bool Interactive => _interactive;
        public CountryDefinition Selected => _selected != null ? _selected.Country : null;

        private MapProjection Projection => new(_map.Bounds, _pixelsPerDegree);

        private float FitScale
        {
            get
            {
                var view = _viewport.rect.size;
                var size = Projection.Size;
                return Mathf.Max(view.x / size.x, view.y / size.y);
            }
        }

        private void Update()
        {
            if (!Mathf.Approximately(_content.localScale.x, FitScale * _zoom))
                ApplyTransform();
        }

        public void Focus(Vector2 geo, float zoom)
        {
            _zoom = Mathf.Clamp(zoom, 1f, _maxZoom);
            var scale = FitScale * _zoom;
            _content.localScale = Vector3.one * scale;
            _content.anchoredPosition = -Projection.ToLocal(geo) * scale;
            ApplyTransform();
        }

        public void Pan(Vector2 delta)
        {
            _content.anchoredPosition += delta;
            ApplyTransform();
        }

        public void ZoomBy(float factor) => ZoomAround(factor, Vector2.zero);

        public void Select(CountryDefinition country)
        {
            if (_selected != null)
                _selected.SetSelected(false);

            _selected = _countries.Find(shape => shape.Country == country);
            if (_selected != null)
                _selected.SetSelected(true);
        }

        public void SelectFromMap(CountryShape shape)
        {
            Select(shape.Country);
            CountrySelected?.Invoke(shape.Country);
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (_interactive)
                Pan(eventData.delta / _viewport.lossyScale.x);
        }

        public void OnScroll(PointerEventData eventData)
        {
            if (!_interactive)
                return;

            RectTransformUtility.ScreenPointToLocalPointInRectangle(_viewport, eventData.position, eventData.pressEventCamera, out var pivot);
            var factor = eventData.scrollDelta.y > 0f ? WheelZoomStep : 1f / WheelZoomStep;
            ZoomAround(factor, pivot - _viewport.rect.center);
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (!_interactive || eventData.dragging || eventData.button != PointerEventData.InputButton.Left)
                return;

            Select(null);
            CountrySelected?.Invoke(null);
        }

        private void ZoomAround(float factor, Vector2 pivot)
        {
            var oldScale = _content.localScale.x;
            _zoom = Mathf.Clamp(_zoom * factor, 1f, _maxZoom);
            var newScale = FitScale * _zoom;
            var anchor = (pivot - _content.anchoredPosition) / oldScale;
            _content.localScale = Vector3.one * newScale;
            _content.anchoredPosition = pivot - anchor * newScale;
            ApplyTransform();
        }

        private void ApplyTransform()
        {
            var scale = FitScale * _zoom;
            _content.localScale = Vector3.one * scale;
            var limit = Vector2.Max(Vector2.zero, (Projection.Size * scale - _viewport.rect.size) * 0.5f);
            var position = _content.anchoredPosition;
            _content.anchoredPosition = new Vector2(Mathf.Clamp(position.x, -limit.x, limit.x), Mathf.Clamp(position.y, -limit.y, limit.y));
        }
    }
}
