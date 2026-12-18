using UnityEngine;

namespace PresidentSimulator.Globe
{
    public sealed class CitySite
    {
        public CitySite(GlobeCountry country, MeshFilter filter, MeshRenderer renderer, MeshFilter shadow, double economy)
        {
            Country = country;
            Filter = filter;
            Renderer = renderer;
            Shadow = shadow;
            BaseEconomy = economy;
        }

        public GlobeCountry Country { get; }
        public MeshFilter Filter { get; }
        public MeshRenderer Renderer { get; }
        public MeshFilter Shadow { get; }
        public double BaseEconomy { get; }
        public int Buildings { get; set; } = -1;

        public string Id => Country.Country.Id;
    }
}
