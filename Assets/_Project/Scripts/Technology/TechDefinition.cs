using UnityEngine;

namespace PresidentSimulator.Technology
{
    [CreateAssetMenu(menuName = "President Simulator/Technology", fileName = "Tech")]
    public sealed class TechDefinition : ScriptableObject
    {
        [SerializeField] private string _id;
        [SerializeField] private string _title;
        [SerializeField] private TechBranch _branch;
        [SerializeField, Min(1f)] private float _cost = 12f;
        [SerializeField] private TechDefinition _prerequisite;
        [SerializeField] private Sprite _icon;

        [Header("Effects")]
        [SerializeField] private float _growthBonus;
        [SerializeField] private float _armyBonus;
        [SerializeField] private float _approvalBonus;
        [SerializeField, Range(0f, 1f)] private float _interestReduction;

        public string Id => _id;
        public string Title => _title;
        public TechBranch Branch => _branch;
        public float Cost => _cost;
        public TechDefinition Prerequisite => _prerequisite;
        public Sprite Icon => _icon;
        public float GrowthBonus => _growthBonus;
        public float ArmyBonus => _armyBonus;
        public float ApprovalBonus => _approvalBonus;
        public float InterestReduction => _interestReduction;
    }
}
