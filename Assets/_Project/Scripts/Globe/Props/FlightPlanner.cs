using System.Collections.Generic;
using UnityEngine;

namespace PresidentSimulator.Globe
{
    public sealed class FlightPlanner
    {
        private readonly List<FlightRoute> _routes = new();
        private float _total;

        public IReadOnlyList<FlightRoute> Routes => _routes;
        public float TotalWeight => _total;

        public void Plan(IReadOnlyList<Airport> airports, string playerId, ICollection<string> partners, FlightWeights weights)
        {
            _routes.Clear();
            _total = 0f;
            for (var from = 0; from < airports.Count; from++)
            {
                for (var to = 0; to < airports.Count; to++)
                {
                    var weight = Weight(airports[from], airports[to], playerId, partners, weights);
                    if (weight <= 0f)
                        continue;

                    _routes.Add(new FlightRoute(from, to, weight));
                    _total += weight;
                }
            }
        }

        public bool TryPick(double roll, out FlightRoute route)
        {
            route = default;
            if (_routes.Count == 0)
                return false;

            var target = (float)roll * _total;
            foreach (var candidate in _routes)
            {
                route = candidate;
                target -= candidate.Weight;
                if (target < 0f)
                    return true;
            }

            return true;
        }

        public static float Weight(Airport from, Airport to, string playerId, ICollection<string> partners, FlightWeights weights)
        {
            if (from.Id == to.Id || !AreNeighbors(from, to))
                return 0f;

            if (GeoScatter.Distance(from.Position, to.Position) > weights.MaxDegrees)
                return 0f;

            var weight = weights.Neighbor;
            var withPlayer = !string.IsNullOrEmpty(playerId) && (from.Id == playerId || to.Id == playerId);
            if (!withPlayer)
                return weight;

            weight += weights.Player;
            var partner = from.Id == playerId ? to.Id : from.Id;
            if (partners != null && partners.Contains(partner))
                weight += weights.Partner;
            return weight;
        }

        public static float Duration(Vector2 from, Vector2 to, float degreesPerSecond) => GeoScatter.Distance(from, to) / Mathf.Max(degreesPerSecond, 0.01f);

        private static bool AreNeighbors(Airport a, Airport b) => Lists(a.Neighbors, b.Id) || Lists(b.Neighbors, a.Id);

        private static bool Lists(IReadOnlyList<string> ids, string id)
        {
            if (ids == null)
                return false;

            foreach (var item in ids)
            {
                if (item == id)
                    return true;
            }

            return false;
        }
    }
}
