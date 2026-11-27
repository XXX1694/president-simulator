using System;
using PresidentSimulator.Simulation;
using PresidentSimulator.World;
using UnityEngine;

namespace PresidentSimulator.UI
{
    public sealed class DiplomacyOverview : MonoBehaviour
    {
        [SerializeField] private DiplomacyRow[] _rows = Array.Empty<DiplomacyRow>();

        public event Action<CountryDefinition> Picked;

        private void Awake()
        {
            foreach (var row in _rows)
                row.Picked += country => Picked?.Invoke(country);
        }

        public void Bind(GameState state, MapDefinition map)
        {
            var used = 0;
            foreach (var relation in state.Relations)
            {
                var country = map.FindCountry(relation.CountryId);
                if (country == null || used >= _rows.Length)
                    continue;

                _rows[used++].Show(country, relation);
            }

            for (var i = used; i < _rows.Length; i++)
                _rows[i].Hide();
        }
    }
}
