using System;
using UnityEngine;

namespace PresidentSimulator.Audio
{
    [CreateAssetMenu(menuName = "President Simulator/Sound Library", fileName = "SoundLibrary")]
    public sealed class SoundLibrary : ScriptableObject
    {
        [SerializeField] private SoundEntry[] _sounds = Array.Empty<SoundEntry>();

        public SoundEntry Find(SoundId id)
        {
            foreach (var sound in _sounds)
            {
                if (sound.Id == id)
                    return sound;
            }

            return null;
        }
    }
}
