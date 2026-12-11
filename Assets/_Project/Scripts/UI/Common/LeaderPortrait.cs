using PresidentSimulator.Settings;
using PresidentSimulator.World;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

namespace PresidentSimulator.UI
{
    public sealed class LeaderPortrait : MonoBehaviour
    {
        [SerializeField] private Image _still;
        [SerializeField] private RawImage _moving;
        [SerializeField] private VideoPlayer _player;
        [SerializeField, Min(16)] private int _resolution = 480;
        [SerializeField, Min(0.01f)] private float _fadeSeconds = 0.4f;

        private RenderTexture _texture;
        private CountryDefinition _country;
        private float _alpha;

        public void Show(CountryDefinition country)
        {
            _country = country;
            var hasPortrait = country.Portrait != null;
            _still.sprite = hasPortrait ? country.Portrait : country.Flag;
            _still.preserveAspect = !hasPortrait;
            if (isActiveAndEnabled)
                Restart();
        }

        private void OnEnable()
        {
            SettingsService.Changed += OnSettingsChanged;
            Restart();
        }

        private void OnDisable()
        {
            SettingsService.Changed -= OnSettingsChanged;
            _player.Stop();
            SetAlpha(0f);
        }

        private void OnDestroy()
        {
            if (_texture == null)
                return;

            _texture.Release();
            Destroy(_texture);
        }

        private void Update()
        {
            var target = _player.isPlaying && _player.frame > 0 ? 1f : 0f;
            if (Mathf.Approximately(_alpha, target))
                return;

            SetAlpha(Mathf.MoveTowards(_alpha, target, Time.unscaledDeltaTime / _fadeSeconds));
        }

        private void OnSettingsChanged(GameSettings settings)
        {
            if (settings.ReducedMotion == _player.isPlaying)
                Restart();
        }

        private void Restart()
        {
            SetAlpha(0f);
            _player.Stop();
            if (_country == null || _country.PortraitVideo == null || MotionPreference.Reduced)
                return;

            if (_texture == null)
            {
                _texture = new RenderTexture(_resolution, _resolution, 0) { name = nameof(LeaderPortrait) };
                _player.targetTexture = _texture;
                _moving.texture = _texture;
            }

            _player.clip = _country.PortraitVideo;
            _player.Play();
        }

        private void SetAlpha(float alpha)
        {
            _alpha = alpha;
            var color = _moving.color;
            color.a = alpha;
            _moving.color = color;
        }
    }
}
