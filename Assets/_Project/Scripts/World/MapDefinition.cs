using System;
using System.Collections.Generic;
using UnityEngine;

namespace PresidentSimulator.World
{
    [CreateAssetMenu(menuName = "President Simulator/Map", fileName = "Map")]
    public sealed class MapDefinition : ScriptableObject
    {
        [SerializeField] private Rect _bounds = new(44f, 35f, 46f, 22f);
        [SerializeField] private float _gridStepDegrees = 5f;
        [SerializeField] private CountryDefinition[] _countries = Array.Empty<CountryDefinition>();
        [SerializeField] private GeoPolygon[] _waters = Array.Empty<GeoPolygon>();

        public Rect Bounds => _bounds;
        public float GridStepDegrees => _gridStepDegrees;
        public IReadOnlyList<CountryDefinition> Countries => _countries;
        public IReadOnlyList<GeoPolygon> Waters => _waters;

        public CountryDefinition FindCountry(string id)
        {
            foreach (var country in _countries)
            {
                if (country != null && country.Id == id)
                    return country;
            }

            return null;
        }

        public List<CountryDefinition> PlayableCountries()
        {
            var playable = new List<CountryDefinition>();
            foreach (var country in _countries)
            {
                if (country != null && country.IsPlayable)
                    playable.Add(country);
            }

            return playable;
        }

        public CountryDefinition FindPlayableCountry()
        {
            foreach (var country in _countries)
            {
                if (country != null && country.IsPlayable)
                    return country;
            }

            return null;
        }
    }
}
