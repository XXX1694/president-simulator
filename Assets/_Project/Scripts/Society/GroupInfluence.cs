using System;
using UnityEngine;

namespace PresidentSimulator.Society
{
    [Serializable]
    public sealed class GroupInfluence
    {
        [SerializeField] private float _growth;
        [SerializeField] private float _approval;
        [SerializeField] private float _army;
        [SerializeField] private float _research;

        public GroupInfluence(float growth, float approval, float army, float research)
        {
            _growth = growth;
            _approval = approval;
            _army = army;
            _research = research;
        }

        public float Growth => _growth;
        public float Approval => _approval;
        public float Army => _army;
        public float Research => _research;
    }
}
