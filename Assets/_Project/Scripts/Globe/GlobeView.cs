using System;
using System.Collections.Generic;
using PresidentSimulator.Settings;
using PresidentSimulator.World;
using UnityEngine;
using UnityEngine.EventSystems;

namespace PresidentSimulator.Globe
{
    public sealed class GlobeView : MonoBehaviour, IDragHandler, IScrollHandler, IPointerClickHandler
    {
        private const float WheelZoomStep = 1.12f;
        private const float MaxLatitude = 75f;

        [SerializeField] private Camera _camera;
        [SerializeField] private List<GlobeCountry> _countries = new();
        [SerializeField] private GlobeEffects _effects;
        [SerializeField] private bool _interactive = true;
        [SerializeField, Min(1.1f)] private float _minDistance = 1.4f;
        [SerializeField, Min(1.1f)] private float _maxDistance = 4.5f;
        [SerializeField, Min(0f)] private float _dragDegreesPerPixel = 0.12f;
        [SerializeField, Min(0.01f)] private float _smoothTime = 0.18f;
        [SerializeField] private float _idleSpinDegreesPerSecond;
        [SerializeField] private Vector2 _viewOffset = new(0f, -6f);
        [SerializeField] private float _lateralOffset;
        [SerializeField, Range(0f, 40f)] private float _maxTiltDegrees = 24f;
        [SerializeField, Min(0f)] private float _labelVisibility = 0.085f;
        [SerializeField, Min(0.01f)] private float _referenceHeight = 1.2f;
        [SerializeField, Range(0f, 1f)] private float _pinZoomExponent = 0.5f;
        [SerializeField] private Vector2 _pinScaleRange = new(0.75f, 1.45f);
        [SerializeField, Range(0f, 1f)] private float _borderZoomExponent = 0.75f;
        [SerializeField] private Vector2 _borderScaleRange = new(0.6f, 1.9f);

        private Vector2 _focus;
        private Vector2 _focusVelocity;
        private Vector2 _currentFocus;
        private float _distance = 3f;
        private float _distanceVelocity;
        private float _currentDistance = 3f;
        private GlobeCountry _selected;
        private bool _spinPaused;
        private float _scaledHeight = float.NegativeInfinity;
        private GlobeGlide _glide;

        public event Action<CountryDefinition> CountrySelected;

        public bool Interactive => _interactive;
        public GlobeEffects Effects => _effects;
        public IReadOnlyList<GlobeCountry> Countries => _countries;
        public CountryDefinition Selected => _selected != null ? _selected.Country : null;
        public bool Gliding => _glide != null;

        private void LateUpdate()
        {
            if (!_spinPaused && !SettingsService.Current.ReducedMotion)
                _focus.x += _idleSpinDegreesPerSecond * Time.unscaledDeltaTime;
            if (_glide != null)
                StepGlide();
            else
                Follow();
            PlaceCamera(_currentFocus, _currentDistance);
            UpdateLabels();
            UpdateZoomScale();
        }

        public void Focus(Vector2 geo, float distance)
        {
            _distance = Mathf.Clamp(distance, _minDistance, _maxDistance);
            _focus = geo + ViewOffset(_distance);
            _currentFocus = _focus;
            _currentDistance = _distance;
            PlaceCamera(_currentFocus, _currentDistance);
        }

        public void FlyTo(Vector2 geo)
        {
            _spinPaused = true;
            var target = geo + ViewOffset(_distance);
            target.x = _focus.x + Mathf.DeltaAngle(_focus.x, target.x);
            _focus = target;
        }

        public void FlyTo(Vector2 geo, float distance)
        {
            _distance = Mathf.Clamp(distance, _minDistance, _maxDistance);
            FlyTo(geo);
        }

        private Vector2 ViewOffset(float distance) => GlobeMath.ViewOffset(_viewOffset, distance - 1f, _referenceHeight);

        public void Glide(Vector2 geo, float distance, float lateralOffset, float seconds)
        {
            FlyTo(geo, distance);
            _focusVelocity = Vector2.zero;
            _distanceVelocity = 0f;
            _glide = new GlobeGlide(_currentFocus, _focus, _currentDistance, _distance, _lateralOffset, lateralOffset, seconds);
        }

        private void Follow()
        {
            _currentFocus = Vector2.SmoothDamp(_currentFocus, _focus, ref _focusVelocity, _smoothTime, Mathf.Infinity, Time.unscaledDeltaTime);
            _currentDistance = Mathf.SmoothDamp(_currentDistance, _distance, ref _distanceVelocity, _smoothTime, Mathf.Infinity, Time.unscaledDeltaTime);
        }

        private void StepGlide()
        {
            _glide.Advance(Time.unscaledDeltaTime);
            _currentFocus = _glide.Focus;
            _currentDistance = _glide.Distance;
            _lateralOffset = _glide.Lateral;
            if (_glide.Done)
                _glide = null;
        }

        public void SetPlayer(CountryDefinition player)
        {
            foreach (var country in _countries)
                country.SetPlayer(country.Country == player);
        }

        public void Rotate(Vector2 screenDelta)
        {
            var scale = _dragDegreesPerPixel * (_distance - 1f);
            _focus.x -= screenDelta.x * scale;
            _focus.y = Mathf.Clamp(_focus.y - screenDelta.y * scale, -MaxLatitude, MaxLatitude);
        }

        public void ZoomBy(float factor) => _distance = Mathf.Clamp(1f + (_distance - 1f) / factor, _minDistance, _maxDistance);

        public void ZoomAt(Vector2 screenPoint, float factor)
        {
            var before = _distance;
            ZoomBy(factor);
            if (Mathf.Approximately(before, _distance) || !TryGeoAt(screenPoint, out var cursor))
                return;
            if (!TryGeoAt(new Vector2(Screen.width, Screen.height) * 0.5f, out var center))
                return;

            var applied = (before - 1f) / (_distance - 1f);
            _spinPaused = true;
            _focus = GlobeMath.ZoomToward(_focus, center, cursor, applied);
            _focus.y = Mathf.Clamp(_focus.y, -MaxLatitude, MaxLatitude);
        }

        private bool TryGeoAt(Vector2 screenPoint, out Vector2 geo)
        {
            geo = default;
            var ray = _camera.ScreenPointToRay(screenPoint);
            var local = new Ray(transform.InverseTransformPoint(ray.origin), transform.InverseTransformDirection(ray.direction).normalized);
            if (!GlobeMath.HitSphere(local, 1f, out var point))
                return false;

            geo = GlobeMath.ToGeo(point);
            return true;
        }

        public void Select(CountryDefinition country)
        {
            if (_selected != null)
                _selected.SetSelected(false);

            _selected = _countries.Find(item => item.Country == country);
            if (_selected != null)
                _selected.SetSelected(true);
        }

        public void SelectFromGlobe(GlobeCountry country)
        {
            Select(country.Country);
            CountrySelected?.Invoke(country.Country);
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (_interactive)
                Rotate(eventData.delta);
        }

        public void OnScroll(PointerEventData eventData)
        {
            if (_interactive)
                ZoomAt(eventData.position, eventData.scrollDelta.y > 0f ? WheelZoomStep : 1f / WheelZoomStep);
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (!_interactive || eventData.dragging || eventData.button != PointerEventData.InputButton.Left)
                return;

            Select(null);
            CountrySelected?.Invoke(null);
        }

        public void ShowFills(bool visible)
        {
            foreach (var country in _countries)
                country.SetFillVisible(visible);
            if (_effects != null)
                _effects.SetTreatiesVisible(visible);
        }

        public void ShowLabels(bool visible)
        {
            foreach (var country in _countries)
                country.SetLabelsEnabled(visible);
        }

        public void ShowPins(bool visible)
        {
            foreach (var country in _countries)
                country.SetPinVisible(visible);
        }

        public void ShowRelations(System.Func<CountryDefinition, int?> relationOf)
        {
            foreach (var country in _countries)
                country.ShowRelation(relationOf(country.Country));
        }

        private void UpdateLabels()
        {
            var height = _currentDistance - 1f;
            foreach (var country in _countries)
                country.SetLabelVisible(GlobeMath.LabelVisible(country.Country.LabelSize, height, _labelVisibility, country.IsPlayer));
        }

        private void UpdateZoomScale()
        {
            var height = _currentDistance - 1f;
            if (Mathf.Approximately(height, _scaledHeight))
                return;

            _scaledHeight = height;
            var pinScale = GlobeMath.ZoomScale(height, _referenceHeight, _pinZoomExponent, _pinScaleRange);
            var borderScale = GlobeMath.ZoomScale(height, _referenceHeight, _borderZoomExponent, _borderScaleRange);
            foreach (var country in _countries)
                country.SetZoomScale(pinScale, borderScale);
            if (_effects != null)
                _effects.SetZoomScale(borderScale);
        }

        private void PlaceCamera(Vector2 focus, float distance)
        {
            var zoom = Mathf.InverseLerp(_maxDistance, _minDistance, distance);
            var tilt = GlobeMath.Tilt(zoom, _maxTiltDegrees);
            var eye = new Vector2(focus.x, Mathf.Clamp(focus.y - tilt, -MaxLatitude, MaxLatitude));
            var target = transform.TransformPoint(GlobeMath.ToSphere(focus, 1f) * zoom);
            var position = transform.TransformPoint(GlobeMath.ToSphere(eye, distance));
            var rotation = Quaternion.LookRotation(target - position, transform.up);
            _camera.transform.SetPositionAndRotation(position - rotation * Vector3.right * _lateralOffset, rotation);
        }
    }
}
