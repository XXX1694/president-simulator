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

        [Header("Army check")]
        [SerializeField, Min(0f)] private float _requiredArmy;
        [SerializeField] private double _failTreasuryBillions;
        [SerializeField] private float _failApproval;
        [SerializeField] private float _failArmy;
        [SerializeField] private int _failRelation;

        public EventChoice(string label, double treasuryBillions, float approval, float army, float gdpPercent, string relationCountryId, int relation, float requiredArmy = 0f, float failApproval = 0f, float failArmy = 0f)
        {
            _label = label;
            _treasuryBillions = treasuryBillions;
            _approval = approval;
            _army = army;
            _gdpPercent = gdpPercent;
            _relationCountryId = relationCountryId;
            _relation = relation;
            _requiredArmy = requiredArmy;
            _failApproval = failApproval;
            _failArmy = failArmy;
        }

        public string Label => _label;
        public string RelationCountryId => _relationCountryId;
        public float RequiredArmy => _requiredArmy;
        public bool NeedsArmy => _requiredArmy > 0f;
        public EventEffect Success => new(_treasuryBillions, _approval, _army, _gdpPercent, _relation);
        public EventEffect Failure => new(_failTreasuryBillions, _failApproval, _failArmy, 0f, _failRelation);
    }
}
