using UnityEngine;

namespace PresidentSimulator.Globe
{
    public sealed class PropVoyage
    {
        public PropVoyage(Transform body, LineRenderer wake, LanePath lane, float start, int wakePoints)
        {
            Body = body;
            Wake = wake;
            Lane = lane;
            Start = start;
            Points = new Vector3[wakePoints];
        }

        public Transform Body { get; }
        public LineRenderer Wake { get; }
        public LanePath Lane { get; }
        public float Start { get; }
        public Vector3[] Points { get; }
    }
}
