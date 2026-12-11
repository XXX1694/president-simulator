namespace PresidentSimulator.Globe
{
    public readonly struct FlightRoute
    {
        public FlightRoute(int from, int to, float weight)
        {
            From = from;
            To = to;
            Weight = weight;
        }

        public int From { get; }
        public int To { get; }
        public float Weight { get; }
    }
}
