using UnityEngine;

namespace PresidentSimulator.Globe
{
    public sealed class GlobeOverlay : MonoBehaviour
    {
        private static readonly int WaveCenterId = Shader.PropertyToID("_WaveCenter");
        private static readonly int WaveColorId = Shader.PropertyToID("_WaveColor");
        private static readonly int WaveAngleId = Shader.PropertyToID("_WaveAngle");
        private static readonly int WaveWidthId = Shader.PropertyToID("_WaveWidth");
        private static readonly int RippleCenterId = Shader.PropertyToID("_RippleCenter");
        private static readonly int RippleColorId = Shader.PropertyToID("_RippleColor");
        private static readonly int RippleReachId = Shader.PropertyToID("_RippleReach");
        private static readonly int RipplePhaseId = Shader.PropertyToID("_RipplePhase");
        private static readonly int RippleStaticId = Shader.PropertyToID("_RippleStatic");
        private const float WaveFadePower = 1.5f;
        private const float MinWaveSeconds = 0.01f;

        [SerializeField] private MeshRenderer _renderer;
        [SerializeField, Min(0.01f)] private float _ripplePeriod = 1.9f;
        [SerializeField, Min(0f)] private float _rippleReachDegrees = 3.4f;
        [SerializeField, Min(0f)] private float _waveFadeIn = 0.08f;

        private MaterialPropertyBlock _block;
        private Vector3 _waveCenter;
        private Color _waveColor;
        private float _waveSeconds;
        private float _waveReach;
        private float _waveWidth;
        private float _waveElapsed;
        private bool _waveActive;
        private Vector3 _rippleCenter;
        private Color _rippleColor;
        private bool _rippleActive;
        private bool _rippleStill;

        private void Awake() => _renderer.enabled = false;

        private void Update()
        {
            if (_waveActive)
            {
                _waveElapsed += Time.unscaledDeltaTime;
                _waveActive = _waveElapsed < _waveSeconds;
            }

            var visible = _waveActive || _rippleActive;
            if (_renderer.enabled != visible)
                _renderer.enabled = visible;

            if (visible)
                Apply();
        }

        public void PlayWave(Vector3 center, Color color, float seconds, float reachDegrees, float widthDegrees)
        {
            _waveCenter = center.normalized;
            _waveColor = color;
            _waveSeconds = Mathf.Max(seconds, MinWaveSeconds);
            _waveReach = reachDegrees * Mathf.Deg2Rad;
            _waveWidth = widthDegrees * Mathf.Deg2Rad;
            _waveElapsed = 0f;
            _waveActive = true;
        }

        public void SetRipple(bool active, Vector3 center, Color color, bool still)
        {
            _rippleActive = active;
            _rippleCenter = center.normalized;
            _rippleColor = color;
            _rippleStill = still;
        }

        private void Apply()
        {
            _block ??= new MaterialPropertyBlock();
            var progress = Mathf.Clamp01(_waveElapsed / _waveSeconds);
            var eased = 1f - (1f - progress) * (1f - progress) * (1f - progress);
            var waveAlpha = _waveActive ? _waveColor.a * Mathf.Pow(1f - progress, WaveFadePower) * Mathf.Clamp01(progress / _waveFadeIn) : 0f;
            _block.SetVector(WaveCenterId, _waveCenter);
            _block.SetColor(WaveColorId, new Color(_waveColor.r, _waveColor.g, _waveColor.b, waveAlpha));
            _block.SetFloat(WaveAngleId, _waveReach * eased);
            _block.SetFloat(WaveWidthId, _waveWidth);
            _block.SetVector(RippleCenterId, _rippleCenter);
            _block.SetColor(RippleColorId, _rippleActive ? _rippleColor : Color.clear);
            _block.SetFloat(RippleReachId, _rippleReachDegrees * Mathf.Deg2Rad);
            _block.SetFloat(RipplePhaseId, Mathf.Repeat(Time.unscaledTime / _ripplePeriod, 1f));
            _block.SetFloat(RippleStaticId, _rippleStill ? 1f : 0f);
            _renderer.SetPropertyBlock(_block);
        }
    }
}
