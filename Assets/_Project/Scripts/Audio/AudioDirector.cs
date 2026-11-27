using PresidentSimulator.Settings;
using UnityEngine;

namespace PresidentSimulator.Audio
{
    public sealed class AudioDirector : MonoBehaviour
    {
        private static AudioDirector _instance;

        [SerializeField] private SoundLibrary _library;
        [SerializeField] private AudioSource _music;
        [SerializeField] private AudioSource _effects;
        [SerializeField] private AudioSource _pitched;
        [SerializeField, Min(0.01f)] private float _crossfadeSeconds = 1.2f;

        private int _fadeId;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetInstance() => _instance = null;

        public static void Play(SoundId id)
        {
            if (_instance != null)
                _instance.PlaySound(id);
        }

        public static void Play(SoundId id, float pitch)
        {
            if (_instance != null)
                _instance.PlaySound(id, pitch);
        }

        public static void PlayMusic(AudioClip clip)
        {
            if (_instance != null)
                _ = _instance.SwitchMusic(clip);
        }

        private void Awake()
        {
            if (_instance != null && _instance != this)
            {
                Destroy(gameObject);
                return;
            }

            _instance = this;
            DontDestroyOnLoad(gameObject);
            SettingsService.Changed += ApplyVolume;
            ApplyVolume(SettingsService.Current);
        }

        private void OnDestroy()
        {
            if (_instance != this)
                return;

            SettingsService.Changed -= ApplyVolume;
            _instance = null;
        }

        private void PlaySound(SoundId id)
        {
            var sound = _library.Find(id);
            if (sound?.Clip != null)
                _effects.PlayOneShot(sound.Clip, sound.Volume);
        }

        private void PlaySound(SoundId id, float pitch)
        {
            var sound = _library.Find(id);
            if (sound?.Clip == null)
                return;

            _pitched.pitch = pitch;
            _pitched.PlayOneShot(sound.Clip, sound.Volume);
        }

        private void ApplyVolume(GameSettings settings) => _music.volume = settings.MusicVolume;

        private async Awaitable SwitchMusic(AudioClip clip)
        {
            if (clip == null || _music.clip == clip)
                return;

            var id = ++_fadeId;
            var target = SettingsService.Current.MusicVolume;
            if (_music.isPlaying)
                await Fade(id, _music.volume, 0f);
            if (id != _fadeId || this == null)
                return;

            _music.clip = clip;
            _music.loop = true;
            _music.Play();
            await Fade(id, 0f, target);
        }

        private async Awaitable Fade(int id, float from, float to)
        {
            var elapsed = 0f;
            while (elapsed < _crossfadeSeconds && id == _fadeId && this != null)
            {
                elapsed += Time.unscaledDeltaTime;
                _music.volume = Mathf.Lerp(from, to, elapsed / _crossfadeSeconds);
                await Awaitable.NextFrameAsync();
            }

            if (id == _fadeId && this != null)
                _music.volume = to == 0f ? 0f : SettingsService.Current.MusicVolume;
        }
    }
}
