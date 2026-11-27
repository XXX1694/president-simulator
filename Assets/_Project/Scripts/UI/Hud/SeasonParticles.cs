using UnityEngine;
using UnityEngine.UI;

namespace PresidentSimulator.UI
{
    public sealed class SeasonParticles : MonoBehaviour
    {
        private const float FullTurn = 360f;
        private const float MinPace = 0.6f;
        private const float MaxPace = 1.4f;

        [SerializeField] private RectTransform _area;
        [SerializeField] private Image[] _motes = System.Array.Empty<Image>();
        [SerializeField, Min(0.01f)] private float _fadeSpeed = 2f;

        private SeasonDefinition _style;
        private Vector2[] _positions;
        private float[] _phases;
        private float[] _paces;
        private float _alpha;

        public void Play(SeasonDefinition style)
        {
            _style = style;
            _alpha = 0f;
            Prepare();
            for (var i = 0; i < _motes.Length; i++)
            {
                var active = i < style.ParticleCount;
                _motes[i].gameObject.SetActive(active);
                if (!active)
                    continue;

                _motes[i].sprite = style.Particle;
                _positions[i] = new Vector2(Random.Range(-HalfSize.x, HalfSize.x), Random.Range(-HalfSize.y, HalfSize.y));
                _phases[i] = Random.value * FullTurn;
                _paces[i] = Random.Range(MinPace, MaxPace);
                var size = Random.Range(style.Size.x, style.Size.y);
                _motes[i].rectTransform.sizeDelta = new Vector2(size, size);
            }
        }

        private void Update()
        {
            if (_style == null)
                return;

            var delta = Time.unscaledDeltaTime;
            _alpha = Mathf.MoveTowards(_alpha, MotionPreference.Reduced ? 0f : 1f, delta * _fadeSpeed);
            var half = HalfSize;
            for (var i = 0; i < _style.ParticleCount && i < _motes.Length; i++)
            {
                _phases[i] += delta * _style.SwaySpeed * _paces[i];
                var position = _positions[i] + _style.Drift * (delta * _paces[i]);
                position.x = Mathf.Repeat(position.x + half.x, half.x * 2f) - half.x;
                position.y = Mathf.Repeat(position.y + half.y, half.y * 2f) - half.y;
                _positions[i] = position;

                var rect = _motes[i].rectTransform;
                rect.anchoredPosition = position + new Vector2(Mathf.Sin(_phases[i]) * _style.Sway, 0f);
                rect.localRotation = Quaternion.Euler(0f, 0f, _phases[i] * _style.Spin);
                var color = _style.ParticleColor;
                color.a *= _alpha * Mathf.Lerp(0.45f, 1f, Mathf.Abs(Mathf.Sin(_phases[i] * 0.5f)));
                _motes[i].color = color;
            }
        }

        private Vector2 HalfSize => _area.rect.size * 0.5f;

        private void Prepare()
        {
            if (_positions != null)
                return;

            _positions = new Vector2[_motes.Length];
            _phases = new float[_motes.Length];
            _paces = new float[_motes.Length];
        }
    }
}
