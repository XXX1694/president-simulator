using UnityEngine;

namespace PresidentSimulator.Promises
{
    [CreateAssetMenu(menuName = "President Simulator/Promise", fileName = "Promise")]
    public sealed class PromiseDefinition : ScriptableObject
    {
        [SerializeField] private string _id;
        [SerializeField] private string _title;
        [SerializeField] private PromiseKind _kind;
        [SerializeField, Min(0f)] private float _target = 1f;
        [SerializeField, Min(0f)] private float _bonus = 6f;
        [SerializeField, Min(0f)] private float _penalty = 5f;

        public string Id => _id;
        public string Title => _title;
        public PromiseKind Kind => _kind;
        public float Target => _target;
        public float Bonus => _bonus;
        public float Penalty => _penalty;
    }
}
