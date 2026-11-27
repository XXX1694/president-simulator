using UnityEngine;
using UnityEngine.UI;

namespace PresidentSimulator.Audio
{
    public sealed class ButtonSounds : MonoBehaviour
    {
        [SerializeField] private SoundId _sound = SoundId.Click;

        private void Awake()
        {
            foreach (var button in GetComponentsInChildren<Button>(true))
                button.onClick.AddListener(Play);
            foreach (var toggle in GetComponentsInChildren<Toggle>(true))
                toggle.onValueChanged.AddListener(_ => Play());
        }

        private void Play() => AudioDirector.Play(_sound);
    }
}
