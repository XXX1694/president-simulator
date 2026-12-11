using PresidentSimulator.World;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

namespace PresidentSimulator.Globe
{
    public sealed class GlobeCountry : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
    {
        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");

        [SerializeField] private CountryDefinition _country;
        [SerializeField] private MeshRenderer _surface;
        [SerializeField] private CountryBorder _border;
        [SerializeField] private TMP_Text _label;
        [SerializeField] private FlagPin _pin;
        [SerializeField] private Material _labelStyle;
        [SerializeField] private Color _labelColor = Color.white;
        [SerializeField] private Color _playerLabelColor = Color.yellow;
        [SerializeField, Min(1f)] private float _playerLabelScale = 1.5f;
        [SerializeField] private Color _playerFill = new(0.18f, 0.7f, 0.78f);
        [SerializeField] private Color _friendlyFill = new(0.4f, 0.7f, 0.42f);
        [SerializeField] private Color _neutralFill = new(0.79f, 0.64f, 0.38f);
        [SerializeField] private Color _hostileFill = new(0.71f, 0.28f, 0.24f);
        [SerializeField] private Color _distantFill = new(0.55f, 0.58f, 0.55f);
        [SerializeField, Range(0f, 1f)] private float _distantAlphaScale = 0.45f;
        [SerializeField, Min(0.01f)] private float _labelFadeSpeed = 6f;
        [SerializeField] private bool _isPlayer;
        [SerializeField, Range(0f, 1f)] private float _fillAlpha = 0.45f;
        [SerializeField, Range(0f, 1f)] private float _hoverAlpha = 0.65f;
        [SerializeField, Range(0f, 1f)] private float _selectedAlpha = 0.75f;
        [SerializeField] private Color _borderColor = new(0.1f, 0.12f, 0.1f, 0.9f);
        [SerializeField] private Color _playerBorderColor = new(0.79f, 0.64f, 0.35f);
        [SerializeField] private Color _selectedBorderColor = new(0.93f, 0.9f, 0.84f);
        [SerializeField, Min(1f)] private float _liftScale = 1.006f;
        [SerializeField, Min(0.01f)] private float _animationSpeed = 12f;

        private GlobeView _globe;
        private MaterialPropertyBlock _block;
        private bool _hovered;
        private bool _selected;
        private float _lift;
        private Color _fill;
        private float _alphaScale = 1f;
        private bool _hasFill;
        private float _labelAlpha = 1f;
        private float _labelTarget = 1f;
        private Material _labelMaterial;
        private bool _fillVisible = true;
        private bool _labelsEnabled = true;
        private bool _labelWanted = true;

        public CountryDefinition Country => _country;
        public bool IsPlayer => _isPlayer;
        public Color Tone => _hasFill ? _fill : _country.MapColor;

        private void Awake()
        {
            _globe = GetComponentInParent<GlobeView>();
            _block = new MaterialPropertyBlock();
            StyleLabel();
            Refresh();
        }

        private void OnDestroy()
        {
            if (_labelMaterial != null)
                Destroy(_labelMaterial);
        }

        private void Update()
        {
            FadeLabel();
            var target = _hovered || _selected ? 1f : 0f;
            if (Mathf.Approximately(_lift, target))
                return;

            _lift = Mathf.MoveTowards(_lift, target, Time.unscaledDeltaTime * _animationSpeed);
            transform.localScale = Vector3.one * Mathf.Lerp(1f, _liftScale, _lift);
        }

        public void SetPlayer(bool isPlayer)
        {
            _isPlayer = isPlayer;
            _label.color = isPlayer ? _playerLabelColor : _labelColor;
            _label.transform.localScale = Vector3.one * (isPlayer ? _playerLabelScale : 1f);
            Refresh();
        }

        public void ShowRelation(int? relation)
        {
            _hasFill = true;
            _alphaScale = _isPlayer || relation.HasValue ? 1f : _distantAlphaScale;
            _fill = _isPlayer ? _playerFill : relation.HasValue ? RelationColor(relation.Value) : _distantFill;
            Refresh();
        }

        public void SetLabelVisible(bool visible)
        {
            _labelWanted = visible;
            _labelTarget = visible && _labelsEnabled ? 1f : 0f;
        }

        public void SetLabelsEnabled(bool enabled)
        {
            _labelsEnabled = enabled;
            SetLabelVisible(_labelWanted);
        }

        public void SetFillVisible(bool visible)
        {
            _fillVisible = visible;
            Refresh();
        }

        public void SetPinVisible(bool visible)
        {
            if (_pin != null)
                _pin.gameObject.SetActive(visible);
        }

        public void SetSelected(bool selected)
        {
            _selected = selected;
            Refresh();
        }

        public void SetBorderFlash(Color color, float amount)
        {
            if (_border != null)
                _border.SetFlash(color, amount);
        }

        public void SetBorderAlarm(Color color, float amount)
        {
            if (_border != null)
                _border.SetAlarm(color, amount);
        }

        public void SetZoomScale(float pinScale, float borderScale)
        {
            if (_pin != null)
                _pin.SetZoomScale(pinScale);

            if (_border != null)
                _border.SetZoomScale(borderScale);
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            if (!IsInteractive)
                return;

            _hovered = true;
            Refresh();
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            _hovered = false;
            Refresh();
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (IsInteractive && !eventData.dragging && eventData.button == PointerEventData.InputButton.Left)
                _globe.SelectFromGlobe(this);
        }

        private void StyleLabel()
        {
            if (_labelStyle == null || _label == null)
                return;

            _labelMaterial = new Material(_labelStyle);
            _labelMaterial.SetTexture(ShaderUtilities.ID_MainTex, _label.font.atlasTexture);
            _label.extraPadding = true;
            _label.fontMaterial = _labelMaterial;
        }

        private void FadeLabel()
        {
            if (Mathf.Approximately(_labelAlpha, _labelTarget))
                return;

            _labelAlpha = Mathf.MoveTowards(_labelAlpha, _labelTarget, Time.unscaledDeltaTime * _labelFadeSpeed);
            _label.alpha = _labelAlpha;
        }

        private Color RelationColor(int relation)
        {
            const float range = 100f;
            return relation >= 0
                ? Color.Lerp(_neutralFill, _friendlyFill, relation / range)
                : Color.Lerp(_neutralFill, _hostileFill, -relation / range);
        }

        private bool IsInteractive => _globe != null && _globe.Interactive;

        private void Refresh()
        {
            if (_country == null || _surface == null || _block == null)
                return;

            var color = Tone;
            color.a = (_selected ? _selectedAlpha : _hovered ? _hoverAlpha : _fillAlpha) * (_selected || _hovered ? 1f : _fillVisible ? _alphaScale : 0f);
            _surface.GetPropertyBlock(_block);
            _block.SetColor(BaseColorId, color);
            _surface.SetPropertyBlock(_block);
            if (_pin != null)
                _pin.Show(color, _hovered || _selected);

            if (_border == null)
                return;

            if (_selected)
                _border.Show(_selectedBorderColor, BorderEmphasis.Selected);
            else if (_isPlayer)
                _border.Show(_playerBorderColor, BorderEmphasis.Player);
            else
                _border.Show(_borderColor, BorderEmphasis.None);
        }
    }
}
