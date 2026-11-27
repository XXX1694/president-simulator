using System;
using UnityEngine;

namespace PresidentSimulator.Events
{
    [Serializable]
    public sealed class EventChoice
    {
        [SerializeField] private string _label;
        [SerializeField] private double _treasuryBillions;
        [SerializeField] private float _approval;
        [SerializeField] private float _army;
        [SerializeField] private float _gdpPercent;
        [SerializeField] private string _relationCountryId;
        [SerializeField] private int _relation;

        public EventChoice(string label, double treasuryBillions, float approval, float army, float gdpPercent, string relationCountryId, int relation)
        {
            _label = label;
            _treasuryBillions = treasuryBillions;
            _approval = approval;
            _army = army;
            _gdpPercent = gdpPercent;
            _relationCountryId = relationCountryId;
            _relation = relation;
        }

        public string Label => _label;
        public double TreasuryBillions => _treasuryBillions;
        public float Approval => _approval;
        public float Army => _army;
        public float GdpPercent => _gdpPercent;
        public string RelationCountryId => _relationCountryId;
        public int Relation => _relation;
    }
}
