using UnityEngine;

namespace PresidentSimulator.Audio
{
    public sealed class SceneMusic : MonoBehaviour
    {
        [SerializeField] private AudioClip _clip;

        private void Start() => AudioDirector.PlayMusic(_clip);
    }
}
