using System;
using UnityEngine;

namespace PresidentSimulator.Globe
{
    [Serializable]
    public sealed class CountryProps
    {
        [SerializeField] private string _countryId;
        [SerializeField, Min(0f)] private float _gdpBillions;
        [SerializeField] private bool _oil;
        [SerializeField] private Vector2[] _oilFields = Array.Empty<Vector2>();

        public CountryProps(string countryId, float gdpBillions, bool oil, Vector2[] oilFields)
        {
            _countryId = countryId;
            _gdpBillions = gdpBillions;
            _oil = oil;
            _oilFields = oilFields;
        }

        public string CountryId => _countryId;
        public float GdpBillions => _gdpBillions;
        public bool Oil => _oil;
        public Vector2[] OilFields => _oilFields;
    }
}
