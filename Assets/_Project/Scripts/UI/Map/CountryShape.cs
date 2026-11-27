using PresidentSimulator.World;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

namespace PresidentSimulator.UI.Map
{
    public sealed class CountryShape : GeoShape, ICanvasRaycastFilter, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
    {
        [SerializeField] private CountryDefinition _country;
        [SerializeField] private UiPalette _palette;
        [SerializeField] private TMP_Text _label;
        [SerializeField] private bool _isPlayer;
        [SerializeField, Min(0f)] private float _borderWidth = 2f;
        [SerializeField, Min(0f)] private float _playerBorderWidth = 4f;

        private MapView _mapView;
        private bool _hovered;
        private bool _selected;

        public CountryDefinition Country => _country;

        protected override GeoPolygon Polygon => _country != null ? _country.Outline : null;

        public void Setup(CountryDefinition country, UiPalette palette, TMP_Text label, bool isPlayer)
        {
            _country = country;
            _palette = palette;
            _label = label;
            _isPlayer = isPlayer;
            RefreshColors();
        }

        protected override void Awake()
        {
            base.Awake();
            _mapView = GetComponentInParent<MapView>();
            RefreshColors();
        }

        public void SetSelected(bool selected)
        {
            _selected = selected;
            RefreshColors();
        }

        public bool IsRaycastLocationValid(Vector2 screenPoint, Camera eventCamera)
        {
            if (_mapView == null || !_mapView.Interactive)
                return false;

            return RectTransformUtility.ScreenPointToLocalPointInRectangle(rectTransform, screenPoint, eventCamera, out var local)
                && ContainsGeo(Projection.ToGeo(local));
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            _hovered = true;
            RefreshColors();
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            _hovered = false;
            RefreshColors();
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (eventData.button == PointerEventData.InputButton.Left && _mapView != null)
                _mapView.SelectFromMap(this);
        }

        private void RefreshColors()
        {
            if (_country == null || _palette == null)
                return;

            var tint = _selected ? _palette.SelectedTint : _hovered ? _palette.HoverTint : 0f;
            var fill = Color.Lerp(_country.MapColor, Color.white, tint);
            var outline = _selected ? _palette.Selection : _isPlayer ? _palette.Gold : _palette.Border;
            SetColors(fill, outline, _isPlayer || _selected ? _playerBorderWidth : _borderWidth);
            if (_label != null)
                _label.color = _selected ? Color.white : _isPlayer ? _palette.GoldBright : _palette.Text;
        }
    }
}
