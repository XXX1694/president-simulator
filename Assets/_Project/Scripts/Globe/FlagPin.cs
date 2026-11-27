using UnityEngine;

namespace PresidentSimulator.Globe
{
    public sealed class FlagPin : MonoBehaviour
    {
        private static readonly int ColorId = Shader.PropertyToID("_BaseColor");
        private static readonly int BoostId = Shader.PropertyToID("_Boost");

        [SerializeField] private Transform _body;
        [SerializeField] private MeshRenderer _pulse;
        [SerializeField, Min(0f)] private float _introDelay;
        [SerializeField, Min(0.01f)] private float _introDuration = 0.6f;
        [SerializeField, Min(0f)] private float _overshoot = 1.9f;
        [SerializeField, Min(1f)] private float _highlightScale = 1.25f;
        [SerializeField, Min(0.01f)] private float _highlightSpeed = 9f;

        private MaterialPropertyBlock _block;
        private Vector3 _pulseSize;
        private bool _measured;
        private float _introTime;
        private float _highlight;
        private bool _highlighted;
        private float _zoomScale = 1f;

        private void OnEnable()
        {
            _introTime = -_introDelay;
            Apply();
        }

        private void Update()
        {
            var target = _highlighted ? 1f : 0f;
            if (_introTime >= _introDuration && Mathf.Approximately(_highlight, target))
                return;

            _introTime = Mathf.Min(_introTime + Time.unscaledDeltaTime, _introDuration);
            _highlight = Mathf.MoveTowards(_highlight, target, Time.unscaledDeltaTime * _highlightSpeed);
            Apply();
        }

        public void Show(Color tone, bool highlighted)
        {
            _highlighted = highlighted;
            _block ??= new MaterialPropertyBlock();
            _pulse.GetPropertyBlock(_block);
            _block.SetColor(ColorId, new Color(tone.r, tone.g, tone.b, 1f));
            _block.SetFloat(BoostId, highlighted ? 1f : 0f);
            _pulse.SetPropertyBlock(_block);
        }

        public void SetZoomScale(float scale)
        {
            if (Mathf.Approximately(_zoomScale, scale))
                return;

            _zoomScale = scale;
            Apply();
        }

        private void Apply()
        {
            if (!_measured)
            {
                _pulseSize = _pulse.transform.localScale;
                _measured = true;
            }

            var intro = Grow(Mathf.Clamp01(_introTime / _introDuration));
            _body.localScale = Vector3.one * (intro * _zoomScale * Mathf.Lerp(1f, _highlightScale, Mathf.SmoothStep(0f, 1f, _highlight)));
            _pulse.transform.localScale = _pulseSize * (Mathf.Clamp01(intro) * _zoomScale);
        }

        private float Grow(float progress)
        {
            var back = progress - 1f;
            return 1f + (_overshoot + 1f) * back * back * back + _overshoot * back * back;
        }
    }
}
