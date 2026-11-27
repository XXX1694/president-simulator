using System;
using System.Collections.Generic;
using PresidentSimulator.World;
using UnityEngine;
using UnityEngine.UIElements;

namespace PresidentSimulator.UI
{
    [UxmlElement]
    public partial class MapView : VisualElement
    {
        private const string UssClassName = "map-view";
        private const string LabelClassName = "map-view__label";
        private const string PlayerLabelClassName = "map-view__label--player";
        private const string SelectedLabelClassName = "map-view__label--selected";
        private const string DraggingClassName = "map-view--dragging";
        private const float MinZoom = 1f;
        private const float MaxZoom = 4f;
        private const float WheelZoomStep = 1.12f;
        private const float DragThreshold = 4f;
        private const float BorderWidth = 1.2f;
        private const float PlayerBorderWidth = 2.6f;
        private const float SelectionBorderWidth = 2.6f;
        private const float CoastWidth = 1f;
        private const float GridWidth = 1f;
        private const float CapitalRadius = 4f;
        private const float CapitalRingWidth = 1.5f;
        private const float HoverTint = 0.16f;
        private const float SelectedTint = 0.28f;
        private const float FullCircleDegrees = 360f;

        private static readonly CustomStyleProperty<Color> WaterColorProperty = new("--map-water");
        private static readonly CustomStyleProperty<Color> CoastColorProperty = new("--map-coast");
        private static readonly CustomStyleProperty<Color> GridColorProperty = new("--map-grid");
        private static readonly CustomStyleProperty<Color> BorderColorProperty = new("--map-border");
        private static readonly CustomStyleProperty<Color> PlayerBorderColorProperty = new("--map-player-border");
        private static readonly CustomStyleProperty<Color> SelectionColorProperty = new("--map-selection");
        private static readonly CustomStyleProperty<Color> CapitalColorProperty = new("--map-capital");

        private readonly Dictionary<CountryDefinition, Label> _labels = new();
        private readonly List<CountryDefinition> _drawOrder = new();

        private MapDefinition _map;
        private CountryDefinition _player;
        private CountryDefinition _hovered;
        private CountryDefinition _selected;
        private Vector2 _center;
        private float _zoom = MinZoom;
        private float _referenceCos = 1f;
        private bool _pointerDown;
        private bool _dragging;
        private Vector2 _pointerStart;
        private Vector2 _lastPointer;

        private Color _waterColor = new(0.05f, 0.09f, 0.15f);
        private Color _coastColor = new(0.3f, 0.4f, 0.5f);
        private Color _gridColor = new(1f, 1f, 1f, 0.05f);
        private Color _borderColor = new(0.05f, 0.08f, 0.12f);
        private Color _playerBorderColor = new(0.83f, 0.69f, 0.22f);
        private Color _selectionColor = Color.white;
        private Color _capitalColor = new(0.91f, 0.89f, 0.85f);

        public MapView()
        {
            AddToClassList(UssClassName);
            generateVisualContent += Draw;
            RegisterCallback<CustomStyleResolvedEvent>(OnCustomStyleResolved);
            RegisterCallback<GeometryChangedEvent>(_ => Refresh());
            RegisterCallback<PointerDownEvent>(OnPointerDown);
            RegisterCallback<PointerMoveEvent>(OnPointerMove);
            RegisterCallback<PointerUpEvent>(OnPointerUp);
            RegisterCallback<PointerCaptureOutEvent>(_ => EndDrag());
            RegisterCallback<PointerLeaveEvent>(_ => SetHovered(null));
            RegisterCallback<WheelEvent>(OnWheel);
        }

        public event Action<CountryDefinition> CountrySelected;

        [UxmlAttribute]
        public bool Interactive { get; set; } = true;

        public CountryDefinition Selected => _selected;

        private float Scale
        {
            get
            {
                if (_map == null)
                    return 0f;

                var size = contentRect.size;
                var bounds = _map.Bounds;
                if (size.x <= 0f || size.y <= 0f)
                    return 0f;

                var fit = Mathf.Max(size.x / (bounds.width * _referenceCos), size.y / bounds.height);
                return fit * _zoom;
            }
        }

        public void Show(MapDefinition map, CountryDefinition player, Vector2 focus, float zoom)
        {
            _map = map;
            _player = player;
            _referenceCos = Mathf.Cos(map.Bounds.center.y * Mathf.Deg2Rad);
            _center = focus;
            _zoom = Mathf.Clamp(zoom, MinZoom, MaxZoom);
            pickingMode = Interactive ? PickingMode.Position : PickingMode.Ignore;
            BuildDrawOrder();
            CreateLabels();
            Refresh();
        }

        public void Select(CountryDefinition country)
        {
            _selected = country;
            foreach (var (definition, label) in _labels)
                label.EnableInClassList(SelectedLabelClassName, definition == country);
            MarkDirtyRepaint();
        }

        public void Pan(Vector2 localDelta)
        {
            var scale = Scale;
            if (scale <= 0f)
                return;

            _center.x -= localDelta.x / (scale * _referenceCos);
            _center.y += localDelta.y / scale;
            Refresh();
        }

        public void ZoomBy(float factor) => ZoomAt(factor, contentRect.size * 0.5f);

        public void ZoomAt(float factor, Vector2 pivot)
        {
            if (Scale <= 0f)
                return;

            var anchor = LocalToGeo(pivot);
            _zoom = Mathf.Clamp(_zoom * factor, MinZoom, MaxZoom);
            var scale = Scale;
            var half = contentRect.size * 0.5f;
            _center.x = anchor.x - (pivot.x - half.x) / (scale * _referenceCos);
            _center.y = anchor.y + (pivot.y - half.y) / scale;
            Refresh();
        }

        private void BuildDrawOrder()
        {
            _drawOrder.Clear();
            foreach (var country in _map.Countries)
            {
                if (country != null && country != _player)
                    _drawOrder.Add(country);
            }

            if (_player != null)
                _drawOrder.Add(_player);
        }

        private void CreateLabels()
        {
            foreach (var label in _labels.Values)
                label.RemoveFromHierarchy();
            _labels.Clear();

            foreach (var country in _drawOrder)
            {
                var label = new Label(country.DisplayName.ToUpperInvariant()) { pickingMode = PickingMode.Ignore };
                label.AddToClassList(LabelClassName);
                label.EnableInClassList(PlayerLabelClassName, country == _player);
                _labels.Add(country, label);
                Add(label);
            }
        }

        private void Refresh()
        {
            if (_map == null)
                return;

            ClampCenter();
            foreach (var (country, label) in _labels)
            {
                var position = GeoToLocal(country.LabelPosition);
                label.style.left = position.x;
                label.style.top = position.y;
            }

            MarkDirtyRepaint();
        }

        private void ClampCenter()
        {
            var scale = Scale;
            if (scale <= 0f)
                return;

            var bounds = _map.Bounds;
            var halfLon = contentRect.width * 0.5f / (scale * _referenceCos);
            var halfLat = contentRect.height * 0.5f / scale;
            _center.x = ClampAxis(_center.x, bounds.xMin, bounds.xMax, halfLon);
            _center.y = ClampAxis(_center.y, bounds.yMin, bounds.yMax, halfLat);
        }

        private static float ClampAxis(float value, float min, float max, float halfExtent)
        {
            return max - min <= halfExtent * 2f ? (min + max) * 0.5f : Mathf.Clamp(value, min + halfExtent, max - halfExtent);
        }

        private Vector2 GeoToLocal(Vector2 geo)
        {
            var scale = Scale;
            var half = contentRect.size * 0.5f;
            return new Vector2(
                (geo.x - _center.x) * _referenceCos * scale + half.x,
                (_center.y - geo.y) * scale + half.y);
        }

        private Vector2 LocalToGeo(Vector2 local)
        {
            var scale = Scale;
            var half = contentRect.size * 0.5f;
            return new Vector2(
                _center.x + (local.x - half.x) / (scale * _referenceCos),
                _center.y - (local.y - half.y) / scale);
        }

        private CountryDefinition CountryAt(Vector2 local)
        {
            if (_map == null || Scale <= 0f)
                return null;

            var geo = LocalToGeo(local);
            for (var i = _drawOrder.Count - 1; i >= 0; i--)
            {
                var country = _drawOrder[i];
                if (country.Outline != null && country.Outline.Contains(geo))
                    return country;
            }

            return null;
        }

        private void SetHovered(CountryDefinition country)
        {
            if (_hovered == country)
                return;

            _hovered = country;
            MarkDirtyRepaint();
        }

        private void OnPointerDown(PointerDownEvent evt)
        {
            if (!Interactive)
                return;

            _pointerDown = true;
            _dragging = false;
            _pointerStart = evt.localPosition;
            _lastPointer = _pointerStart;
            this.CapturePointer(evt.pointerId);
        }

        private void OnPointerMove(PointerMoveEvent evt)
        {
            if (!Interactive)
                return;

            Vector2 position = evt.localPosition;
            if (!_pointerDown)
            {
                SetHovered(CountryAt(position));
                return;
            }

            if (!_dragging && (position - _pointerStart).magnitude > DragThreshold)
            {
                _dragging = true;
                AddToClassList(DraggingClassName);
            }

            if (_dragging)
                Pan(position - _lastPointer);
            _lastPointer = position;
        }

        private void OnPointerUp(PointerUpEvent evt)
        {
            if (!_pointerDown)
                return;

            var wasDragging = _dragging;
            this.ReleasePointer(evt.pointerId);
            EndDrag();

            if (wasDragging || evt.button != (int)MouseButton.LeftMouse)
                return;

            var country = CountryAt(evt.localPosition);
            Select(country);
            CountrySelected?.Invoke(country);
        }

        private void EndDrag()
        {
            _pointerDown = false;
            _dragging = false;
            RemoveFromClassList(DraggingClassName);
        }

        private void OnWheel(WheelEvent evt)
        {
            if (!Interactive)
                return;

            var factor = evt.delta.y > 0f ? 1f / WheelZoomStep : WheelZoomStep;
            ZoomAt(factor, evt.localMousePosition);
            evt.StopPropagation();
        }

        private void OnCustomStyleResolved(CustomStyleResolvedEvent evt)
        {
            var style = evt.customStyle;
            _waterColor = Resolve(style, WaterColorProperty, _waterColor);
            _coastColor = Resolve(style, CoastColorProperty, _coastColor);
            _gridColor = Resolve(style, GridColorProperty, _gridColor);
            _borderColor = Resolve(style, BorderColorProperty, _borderColor);
            _playerBorderColor = Resolve(style, PlayerBorderColorProperty, _playerBorderColor);
            _selectionColor = Resolve(style, SelectionColorProperty, _selectionColor);
            _capitalColor = Resolve(style, CapitalColorProperty, _capitalColor);
            MarkDirtyRepaint();
        }

        private static Color Resolve(ICustomStyle style, CustomStyleProperty<Color> property, Color fallback)
        {
            return style.TryGetValue(property, out var value) ? value : fallback;
        }

        private void Draw(MeshGenerationContext context)
        {
            if (_map == null || Scale <= 0f)
                return;

            var painter = context.painter2D;
            painter.lineJoin = LineJoin.Round;

            foreach (var country in _drawOrder)
                Fill(painter, country.Outline, FillColorFor(country));

            foreach (var water in _map.Waters)
            {
                Fill(painter, water, _waterColor);
                Stroke(painter, water, _coastColor, CoastWidth);
            }

            foreach (var country in _drawOrder)
                Stroke(painter, country.Outline, _borderColor, BorderWidth);

            if (_selected != null && _selected != _player)
                Stroke(painter, _selected.Outline, _selectionColor, SelectionBorderWidth);
            if (_player != null)
                Stroke(painter, _player.Outline, _player == _selected ? _selectionColor : _playerBorderColor, PlayerBorderWidth);

            DrawGrid(painter);

            foreach (var country in _drawOrder)
                DrawCapital(painter, country);
        }

        private Color FillColorFor(CountryDefinition country)
        {
            var tint = country == _selected ? SelectedTint : country == _hovered ? HoverTint : 0f;
            return Color.Lerp(country.MapColor, Color.white, tint);
        }

        private void Fill(Painter2D painter, GeoPolygon polygon, Color color)
        {
            if (!TracePath(painter, polygon))
                return;

            painter.fillColor = color;
            painter.Fill(FillRule.OddEven);
        }

        private void Stroke(Painter2D painter, GeoPolygon polygon, Color color, float width)
        {
            if (!TracePath(painter, polygon))
                return;

            painter.strokeColor = color;
            painter.lineWidth = width;
            painter.Stroke();
        }

        private bool TracePath(Painter2D painter, GeoPolygon polygon)
        {
            var points = polygon?.Points;
            if (points == null || points.Length < 3)
                return false;

            painter.BeginPath();
            painter.MoveTo(GeoToLocal(points[0]));
            for (var i = 1; i < points.Length; i++)
                painter.LineTo(GeoToLocal(points[i]));
            painter.ClosePath();
            return true;
        }

        private void DrawGrid(Painter2D painter)
        {
            var bounds = _map.Bounds;
            var step = _map.GridStepDegrees;
            if (step <= 0f)
                return;

            painter.strokeColor = _gridColor;
            painter.lineWidth = GridWidth;

            for (var lon = Mathf.Ceil(bounds.xMin / step) * step; lon <= bounds.xMax; lon += step)
                Line(painter, new Vector2(lon, bounds.yMin), new Vector2(lon, bounds.yMax));
            for (var lat = Mathf.Ceil(bounds.yMin / step) * step; lat <= bounds.yMax; lat += step)
                Line(painter, new Vector2(bounds.xMin, lat), new Vector2(bounds.xMax, lat));
        }

        private void Line(Painter2D painter, Vector2 fromGeo, Vector2 toGeo)
        {
            painter.BeginPath();
            painter.MoveTo(GeoToLocal(fromGeo));
            painter.LineTo(GeoToLocal(toGeo));
            painter.Stroke();
        }

        private void DrawCapital(Painter2D painter, CountryDefinition country)
        {
            var center = GeoToLocal(country.CapitalPosition);
            painter.BeginPath();
            painter.Arc(center, CapitalRadius, Angle.Degrees(0f), Angle.Degrees(FullCircleDegrees));
            painter.fillColor = country == _player ? _playerBorderColor : _capitalColor;
            painter.Fill();
            painter.strokeColor = _borderColor;
            painter.lineWidth = CapitalRingWidth;
            painter.Stroke();
        }
    }
}
