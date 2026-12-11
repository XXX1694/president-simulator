namespace PresidentSimulator.Globe
{
    public readonly struct GlobeCue
    {
        public GlobeCue(GlobeCueKind kind, string countryId)
        {
            Kind = kind;
            CountryId = countryId;
        }

        public GlobeCueKind Kind { get; }
        public string CountryId { get; }

        public bool IsArc => Kind is GlobeCueKind.Aid or GlobeCueKind.Trade or GlobeCueKind.Security or GlobeCueKind.Pressure;

        public bool WaitsForMap => Kind is not (GlobeCueKind.Victory or GlobeCueKind.Defeat);
    }
}
