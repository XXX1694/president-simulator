using System;
using UnityEngine;

namespace PresidentSimulator.World
{
    [Serializable]
    public sealed class CountryRelation
    {
        [SerializeField] private string _countryId;
        [SerializeField, Range(-100, 100)] private int _value;

        public CountryRelation(string countryId, int value)
        {
            _countryId = countryId;
            _value = value;
        }

        public string CountryId => _countryId;
        public int Value => _value;
    }
}
