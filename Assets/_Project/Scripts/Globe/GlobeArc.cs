using UnityEngine;

namespace PresidentSimulator.Globe
{
    public sealed class GlobeArc : MonoBehaviour
    {
        private static readonly int ColorId = Shader.PropertyToID("_BaseColor");
        private static readonly int OpacityId = Shader.PropertyToID("_Opacity");
        private static readonly int BodyId = Shader.PropertyToID("_Body");
        private static readonly int RevealId = Shader.PropertyToID("_Reveal");
        private static readonly int HeadId = Shader.PropertyToID("_Head");
        private static readonly int FlowId = Shader.PropertyToID("_Flow");
        private const float Hidden = -1f;

        [SerializeField] private LineRenderer _line;
        [SerializeField, Min(0.01f)] private float _travelSeconds = 1.3f;
        [SerializeField, Min(0f)] private float _holdSeconds = 0.9f;
        [SerializeField, Min(0.01f)] private float _fadeSeconds = 0.7f;
        [SerializeField, Range(0f, 1f)] private float _body = 0.5f;
        [SerializeField, Range(0f, 1f)] private float _stillBody = 0.85f;

        private MaterialPropertyBlock _block;
        private Vector3[] _points;
        private float _elapsed;
        private bool _playing;
        private bool _still;
        private float _width;
        private float _zoomScale = 1f;

        public string CountryId { get; private set; }
        public GlobeCueKind Kind { get; private set; }
        public bool Playing => _playing;
        public float TravelSeconds => _travelSeconds;

        private void Update()
        {
            if (!_playing)
                return;

            _elapsed += Time.unscaledDeltaTime;
            if (_elapsed >= Duration)
            {
                Release();
                return;
            }

            if (!_still)
                Animate();
        }

        public void Draw(Vector2 from, Vector2 to, float lift, float height, int pointCount, float width)
        {
            if (_points == null || _points.Length != pointCount)
                _points = new Vector3[pointCount];

            GlobeMath.Arc(from, to, lift, height, _points);
            _line.positionCount = pointCount;
            _line.SetPositions(_points);
            _width = width;
            ApplyWidth();
            gameObject.SetActive(true);
        }

        public void Play(GlobeCueKind kind, string countryId, Color color, bool still)
        {
            Kind = kind;
            CountryId = countryId;
            _elapsed = 0f;
            _playing = true;
            _still = still;
            if (still)
                Apply(color, 1f, _stillBody, 1f, Hidden, 0f);
            else
            {
                Apply(color, 1f, _body, 0f, Hidden, 0f);
                Animate();
            }
        }

        public void Hold(GlobeCueKind kind, string countryId, Color color, float opacity, float flow)
        {
            Kind = kind;
            CountryId = countryId;
            _playing = false;
            Apply(color, opacity, 1f, 1f, Hidden, flow);
        }

        public void Release()
        {
            _playing = false;
            CountryId = null;
            gameObject.SetActive(false);
        }

        public void SetZoomScale(float scale)
        {
            _zoomScale = scale;
            ApplyWidth();
        }

        private float Duration => _still ? _travelSeconds + _holdSeconds : _travelSeconds + _holdSeconds + _fadeSeconds;

        private void Animate()
        {
            var travel = Mathf.Clamp01(_elapsed / _travelSeconds);
            var head = Mathf.SmoothStep(0f, 1f, travel) + Mathf.Max(0f, _elapsed - _travelSeconds) / _travelSeconds;
            var fade = 1f - Mathf.Clamp01((_elapsed - _travelSeconds - _holdSeconds) / _fadeSeconds);
            _block.SetFloat(HeadId, head);
            _block.SetFloat(RevealId, Mathf.Clamp01(head));
            _block.SetFloat(OpacityId, fade * fade);
            _line.SetPropertyBlock(_block);
        }

        private void Apply(Color color, float opacity, float body, float reveal, float head, float flow)
        {
            _block ??= new MaterialPropertyBlock();
            _line.GetPropertyBlock(_block);
            _block.SetColor(ColorId, color);
            _block.SetFloat(OpacityId, opacity);
            _block.SetFloat(BodyId, body);
            _block.SetFloat(RevealId, reveal);
            _block.SetFloat(HeadId, head);
            _block.SetFloat(FlowId, flow);
            _line.SetPropertyBlock(_block);
        }

        private void ApplyWidth() => _line.widthMultiplier = _width * _zoomScale;
    }
}
