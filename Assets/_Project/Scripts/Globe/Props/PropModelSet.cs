using System;
using System.Collections.Generic;
using UnityEngine;

namespace PresidentSimulator.Globe
{
    [Serializable]
    public sealed class PropModelSet
    {
        [Header("Army")]
        [SerializeField] private TextAsset _tank;
        [SerializeField] private TextAsset _launcher;
        [SerializeField] private TextAsset _jet;
        [SerializeField] private TextAsset _helicopter;
        [SerializeField] private TextAsset _drone;
        [SerializeField] private TextAsset _tent;
        [SerializeField] private TextAsset _hangar;

        [Header("Traffic")]
        [SerializeField] private TextAsset _airliner;
        [SerializeField] private TextAsset[] _ships = Array.Empty<TextAsset>();

        [Header("Cities")]
        [SerializeField] private TextAsset[] _towers = Array.Empty<TextAsset>();
        [SerializeField] private TextAsset[] _blocks = Array.Empty<TextAsset>();
        [SerializeField] private TextAsset[] _houses = Array.Empty<TextAsset>();

        public TextAsset Tank => _tank;
        public TextAsset Launcher => _launcher;
        public TextAsset Jet => _jet;
        public TextAsset Helicopter => _helicopter;
        public TextAsset Drone => _drone;
        public TextAsset Tent => _tent;
        public TextAsset Hangar => _hangar;
        public TextAsset Airliner => _airliner;
        public IReadOnlyList<TextAsset> Ships => _ships;
        public IReadOnlyList<TextAsset> Towers => _towers;
        public IReadOnlyList<TextAsset> Blocks => _blocks;
        public IReadOnlyList<TextAsset> Houses => _houses;

        public IEnumerable<TextAsset> All()
        {
            yield return _tank;
            yield return _launcher;
            yield return _jet;
            yield return _helicopter;
            yield return _drone;
            yield return _tent;
            yield return _hangar;
            yield return _airliner;
            foreach (var group in new[] { _ships, _towers, _blocks, _houses })
            {
                foreach (var asset in group)
                    yield return asset;
            }
        }
    }
}
