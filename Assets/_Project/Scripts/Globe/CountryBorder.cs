using UnityEngine;

namespace PresidentSimulator.Globe
{
    public sealed class CountryBorder : MonoBehaviour
    {
        private static readonly int CoreId = Shader.PropertyToID("_Core");
        private static readonly int GlowId = Shader.PropertyToID("_Glow");
        private static readonly int GlowColorId = Shader.PropertyToID("_GlowColor");
        private static readonly int GlowTintId = Shader.PropertyToID("_GlowTint");
        private static readonly int CasingId = Shader.PropertyToID("_Casing");
        private const int HighlightOrder = 3;

        [SerializeField] private LineRenderer _line;
        [SerializeField, Min(0f)] private float _width = 0.0052f;
        [SerializeField, Range(0.02f, 1f)] private float _core = 0.4f;
        [SerializeField, Min(0f)] private float _glowWidth = 0.013f;
        [SerializeField, Range(0.02f, 1f)] private float _glowCore = 0.15f;
        [SerializeField, Range(0f, 1f)] private float _glow = 0.5f;
        [SerializeField, Range(0f, 1f)] private float _flashGlow = 0.85f;
        [SerializeField, Range(0f, 1f)] private float _alarmGlow = 1f;
        [SerializeField, Range(0f, 1f)] private float _alarmCore = 0.35f;
        [SerializeField, Range(0f, 0.6f)] private float _casing = 0.32f;
        [SerializeField, Range(0f, 0.6f)] private float _glowCasing = 0.1f;

        private MaterialPropertyBlock _block;
        private BorderEmphasis _emphasis;
        private Color _color;
        private Color _flashColor;
        private float _flash;
        private Color _alarmColor;
        private float _alarm;
        private float _zoomScale = 1f;

        public void Show(Color color, BorderEmphasis emphasis)
        {
            _emphasis = emphasis;
            _color = color;
            Apply();
        }

        public void SetFlash(Color color, float amount)
        {
            _flashColor = color;
            _flash = Mathf.Clamp01(amount);
            Apply();
        }

        public void SetAlarm(Color color, float amount)
        {
            _alarmColor = color;
            _alarm = Mathf.Clamp01(amount);
            Apply();
        }

        public void SetZoomScale(float scale)
        {
            if (Mathf.Approximately(_zoomScale, scale))
                return;

            _zoomScale = scale;
            ApplyWidth();
        }

        private bool Glows => _emphasis != BorderEmphasis.None || _flash > 0f || _alarm > 0f;

        private void Apply()
        {
            var color = Color.Lerp(Color.Lerp(_color, _alarmColor, _alarm * _alarmCore), _flashColor, _flash);
            _line.startColor = color;
            _line.endColor = color;
            _line.sortingOrder = _flash > 0f || _alarm > 0f ? HighlightOrder : (int)_emphasis;
            var glow = _emphasis != BorderEmphasis.None ? _glow : 0f;
            glow = Mathf.Max(glow, _flashGlow * _flash, _alarmGlow * _alarm);
            _block ??= new MaterialPropertyBlock();
            _line.GetPropertyBlock(_block);
            _block.SetFloat(CoreId, Glows ? _glowCore : _core);
            _block.SetFloat(GlowId, glow);
            _block.SetColor(GlowColorId, _alarmColor);
            _block.SetFloat(GlowTintId, _alarm);
            _block.SetFloat(CasingId, Glows ? _glowCasing : _casing);
            _line.SetPropertyBlock(_block);
            ApplyWidth();
        }

        private void ApplyWidth() => _line.widthMultiplier = (Glows ? _glowWidth : _width) * _zoomScale;
    }
}
