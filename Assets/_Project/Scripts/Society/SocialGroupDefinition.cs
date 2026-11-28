using UnityEngine;

namespace PresidentSimulator.Society
{
    [CreateAssetMenu(menuName = "President Simulator/Social Group", fileName = "SocialGroup")]
    public sealed class SocialGroupDefinition : ScriptableObject
    {
        [SerializeField] private string _id;
        [SerializeField] private string _title;
        [SerializeField, Range(0f, 1f)] private float _share = 0.2f;

        [Header("Approval points per percentage point")]
        [SerializeField] private float _socialSpending;
        [SerializeField] private float _taxes;
        [SerializeField] private float _defenseSpending;
        [SerializeField] private float _investment;
        [SerializeField] private float _growth;
        [SerializeField] private float _inflation;
        [SerializeField] private float _unemployment;

        [Header("Country effects")]
        [SerializeField] private GroupInfluence _support = new(0f, 0f, 0f, 0f);
        [SerializeField] private GroupInfluence _discontent = new(0f, 0f, 0f, 0f);

        public string Id => _id;
        public string Title => _title;
        public float Share => _share;
        public GroupInfluence Support => _support;
        public GroupInfluence Discontent => _discontent;

        public float Lean(SocietyLevers levers)
        {
            return _socialSpending * levers.Social
                + _taxes * levers.Taxes
                + _defenseSpending * levers.Defense
                + _investment * levers.Investment
                + _growth * levers.Growth
                + _inflation * levers.Inflation
                + _unemployment * levers.Unemployment;
        }
    }
}
