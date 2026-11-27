using UnityEngine;

namespace PresidentSimulator.Globe
{
    public sealed class CountryBorder : MonoBehaviour
    {
        private static readonly int CoreId = Shader.PropertyToID("_Core");
        private static readonly int GlowId = Shader.PropertyToID("_Glow");

        [SerializeField] private LineRenderer _line;
        [SerializeField, Min(0f)] private float _width = 0.0042f;
        [SerializeField, Range(0.02f, 1f)] private float _core = 0.34f;
        [SerializeField, Min(0f)] private float _glowWidth = 0.013f;
        [SerializeField, Range(0.02f, 1f)] private float _glowCore = 0.15f;
        [SerializeField, Range(0f, 1f)] private float _glow = 0.5f;

        private MaterialPropertyBlock _block;
        private BorderEmphasis _emphasis;
        private float _zoomScale = 1f;

        public void Show(Color color, BorderEmphasis emphasis)
        {
            _emphasis = emphasis;
            _line.startColor = color;
            _line.endColor = color;
            _line.sortingOrder = (int)emphasis;
            _block ??= new MaterialPropertyBlock();
            _line.GetPropertyBlock(_block);
            _block.SetFloat(CoreId, Glows ? _glowCore : _core);
            _block.SetFloat(GlowId, Glows ? _glow : 0f);
            _line.SetPropertyBlock(_block);
            ApplyWidth();
        }

        public void SetZoomScale(float scale)
        {
            if (Mathf.Approximately(_zoomScale, scale))
                return;

            _zoomScale = scale;
            ApplyWidth();
        }

        private bool Glows => _emphasis != BorderEmphasis.None;

        private void ApplyWidth() => _line.widthMultiplier = (Glows ? _glowWidth : _width) * _zoomScale;
    }
}
