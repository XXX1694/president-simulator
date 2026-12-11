using UnityEngine;

namespace PresidentSimulator.Globe
{
    public sealed class PropFlight
    {
        public PropFlight(Transform body, LineRenderer trail, int trailPoints)
        {
            Body = body;
            Trail = trail;
            Points = new Vector3[trailPoints];
        }

        public Transform Body { get; }
        public LineRenderer Trail { get; }
        public Vector3[] Points { get; }
        public Vector2 From { get; private set; }
        public Vector2 To { get; private set; }
        public float Height { get; private set; }
        public float Duration { get; private set; }
        public float Elapsed { get; set; }
        public bool Active { get; private set; }

        public float Progress => Duration > 0f ? Mathf.Clamp01(Elapsed / Duration) : 1f;

        public void Launch(Vector2 from, Vector2 to, float height, float duration, float elapsed)
        {
            From = from;
            To = to;
            Height = height;
            Duration = duration;
            Elapsed = elapsed;
            SetActive(true);
        }

        public void Land() => SetActive(false);

        private void SetActive(bool active)
        {
            Active = active;
            Body.gameObject.SetActive(active);
            Trail.gameObject.SetActive(active);
        }
    }
}
