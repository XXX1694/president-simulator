using UnityEngine;

namespace PresidentSimulator.Laws
{
    [CreateAssetMenu(menuName = "President Simulator/Law", fileName = "Law")]
    public sealed class LawDefinition : ScriptableObject
    {
        [SerializeField] private string _id;
        [SerializeField] private string _title;

        [Header("Price")]
        [SerializeField, Range(0f, 0.1f)] private float _costShare;
        [SerializeField, Min(0f)] private float _approvalCost;

        [Header("Lasting effects")]
        [SerializeField] private float _growthBonus;
        [SerializeField] private float _approvalBonus;
        [SerializeField] private float _armyBonus;
        [SerializeField] private float _researchBonus;
        [SerializeField] private float _budgetShare;

        public string Id => _id;
        public string Title => _title;
        public float CostShare => _costShare;
        public float ApprovalCost => _approvalCost;
        public float GrowthBonus => _growthBonus;
        public float ApprovalBonus => _approvalBonus;
        public float ArmyBonus => _armyBonus;
        public float ResearchBonus => _researchBonus;
        public float BudgetShare => _budgetShare;
    }
}
