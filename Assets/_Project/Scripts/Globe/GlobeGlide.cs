using UnityEngine;

namespace PresidentSimulator.Globe
{
    public sealed class GlobeGlide
    {
        private const float TurnShare = 0.75f;

        private readonly Vector2 _fromFocus;
        private readonly Vector2 _toFocus;
        private readonly float _fromHeight;
        private readonly float _toHeight;
        private readonly float _fromLateral;
        private readonly float _toLateral;
        private readonly float _seconds;
        private float _elapsed;

        public GlobeGlide(Vector2 fromFocus, Vector2 toFocus, float fromDistance, float toDistance, float fromLateral, float toLateral, float seconds)
        {
            _fromFocus = fromFocus;
            _toFocus = toFocus;
            _fromHeight = Mathf.Max(fromDistance - 1f, Mathf.Epsilon);
            _toHeight = Mathf.Max(toDistance - 1f, Mathf.Epsilon);
            _fromLateral = fromLateral;
            _toLateral = toLateral;
            _seconds = Mathf.Max(seconds, Mathf.Epsilon);
            Advance(0f);
        }

        public Vector2 Focus { get; private set; }
        public float Distance { get; private set; }
        public float Lateral { get; private set; }
        public bool Done => _elapsed >= _seconds;

        public static float Ease(float t)
        {
            t = Mathf.Clamp01(t);
            return t * t * t * (t * (t * 6f - 15f) + 10f);
        }

        public void Advance(float deltaSeconds)
        {
            _elapsed = Mathf.Min(_elapsed + Mathf.Max(deltaSeconds, 0f), _seconds);
            var t = _elapsed / _seconds;
            var turn = Ease(t / TurnShare);
            var zoom = Ease(t);
            Focus = Vector2.Lerp(_fromFocus, _toFocus, turn);
            Distance = 1f + _fromHeight * Mathf.Pow(_toHeight / _fromHeight, zoom);
            Lateral = Mathf.Lerp(_fromLateral, _toLateral, zoom);
        }
    }
}
