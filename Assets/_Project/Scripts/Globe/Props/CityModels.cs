using System.Collections.Generic;
using UnityEngine;

namespace PresidentSimulator.Globe
{
    public sealed class CityModels
    {
        private readonly List<PropModel> _towers;
        private readonly List<PropModel> _blocks;
        private readonly List<PropModel> _houses;

        private CityModels(List<PropModel> towers, List<PropModel> blocks, List<PropModel> houses)
        {
            _towers = towers;
            _blocks = blocks;
            _houses = houses;
        }

        public bool Ready => _towers.Count > 0 && _blocks.Count > 0 && _houses.Count > 0;

        public IReadOnlyList<PropModel> Of(BuildingKind kind) => kind switch
        {
            BuildingKind.Tower => _towers,
            BuildingKind.Block => _blocks,
            _ => _houses
        };

        public static CityModels Load(PropModelSet set) => new(Read(set.Towers), Read(set.Blocks), Read(set.Houses));

        private static List<PropModel> Read(IReadOnlyList<TextAsset> assets)
        {
            var models = new List<PropModel>(assets.Count);
            foreach (var asset in assets)
            {
                var model = PropModel.Read(asset);
                if (model != null)
                    models.Add(model);
            }

            return models;
        }
    }
}
