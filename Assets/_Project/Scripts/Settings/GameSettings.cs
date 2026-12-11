using System;
using UnityEngine;

namespace PresidentSimulator.Settings
{
    [Serializable]
    public sealed class GameSettings
    {
        public const float MinUiScale = 0.8f;
        public const float MaxUiScale = 1f;

        [field: SerializeField] public float MasterVolume { get; set; } = 0.8f;
        [field: SerializeField] public float MusicVolume { get; set; } = 0.6f;
        [field: SerializeField] public bool Fullscreen { get; set; } = true;
        [field: SerializeField] public int ResolutionWidth { get; set; }
        [field: SerializeField] public int ResolutionHeight { get; set; }
        [field: SerializeField] public bool VSync { get; set; } = true;
        [field: SerializeField] public float UiScale { get; set; } = 1f;
        [field: SerializeField] public bool Autosave { get; set; } = true;
        [field: SerializeField] public bool ReducedMotion { get; set; }
        [field: SerializeField] public bool GlobeProps { get; set; } = true;
        [field: SerializeField] public string KeyBindings { get; set; } = string.Empty;

        public GameSettings Clone() => (GameSettings)MemberwiseClone();

        public void Sanitize()
        {
            MasterVolume = Mathf.Clamp01(MasterVolume);
            MusicVolume = Mathf.Clamp01(MusicVolume);
            UiScale = Mathf.Clamp(UiScale, MinUiScale, MaxUiScale);
            ResolutionWidth = Mathf.Max(0, ResolutionWidth);
            ResolutionHeight = Mathf.Max(0, ResolutionHeight);
            KeyBindings ??= string.Empty;
        }
    }
}
