using System.Collections.Generic;
using NUnit.Framework;
using PresidentSimulator.Globe;
using UnityEngine;

namespace PresidentSimulator.Tests
{
    public sealed class FlightPlannerTests
    {
        private const float Lift = 0.008f;
        private const float Cruise = 0.03f;

        private static readonly Airport Astana = new("KAZ", new Vector2(71.45f, 51.17f), new[] { "UZB", "KGZ" });
        private static readonly Airport Tashkent = new("UZB", new Vector2(69.24f, 41.3f), new[] { "KAZ" });
        private static readonly Airport Bishkek = new("KGZ", new Vector2(74.6f, 42.87f), new[] { "KAZ" });
        private static readonly Airport Delhi = new("IND", new Vector2(77.21f, 28.61f), new[] { "PAK" });
        private static readonly Airport Ankara = new("TUR", new Vector2(32.85f, 39.93f), new[] { "CHN" });
        private static readonly Airport Beijing = new("CHN", new Vector2(116.4f, 39.9f), new[] { "TUR" });

        private readonly FlightWeights _weights = new();

        [Test]
        public void Plan_UsesOnlyNeighborPairs()
        {
            var planner = new FlightPlanner();
            planner.Plan(new List<Airport> { Astana, Tashkent, Delhi }, null, null, _weights);

            Assert.That(planner.Routes.Count, Is.EqualTo(2));
            foreach (var route in planner.Routes)
                Assert.That(route.From != 2 && route.To != 2, Is.True);
        }

        [Test]
        public void Plan_FavoursPlayerPartners()
        {
            var partners = new HashSet<string> { "UZB" };
            var withPartner = FlightPlanner.Weight(Astana, Tashkent, "KAZ", partners, _weights);
            var withPlayer = FlightPlanner.Weight(Astana, Bishkek, "KAZ", partners, _weights);
            var plain = FlightPlanner.Weight(Astana, Bishkek, null, partners, _weights);

            Assert.That(withPartner, Is.GreaterThan(withPlayer));
            Assert.That(withPlayer, Is.GreaterThan(plain));
        }

        [Test]
        public void Plan_SkipsRoutesBeyondRange()
        {
            Assert.That(GeoScatter.Distance(Beijing.Position, Ankara.Position), Is.GreaterThan(_weights.MaxDegrees));
            Assert.That(FlightPlanner.Weight(Ankara, Beijing, null, null, _weights), Is.EqualTo(0f));
        }

        [Test]
        public void TryPick_FollowsWeights()
        {
            var planner = new FlightPlanner();
            planner.Plan(new List<Airport> { Astana, Tashkent, Bishkek }, "KAZ", new HashSet<string> { "UZB" }, _weights);

            Assert.That(planner.TryPick(0d, out var first), Is.True);
            Assert.That(planner.TryPick(0.9999d, out var last), Is.True);
            Assert.That(first.From, Is.EqualTo(0));
            Assert.That(last.To, Is.EqualTo(0));
            Assert.That(new FlightPlanner().TryPick(0.5d, out _), Is.False);
        }

        [Test]
        public void Flight_TakesOffClimbsAndLands()
        {
            var start = PropPath.Flight(Astana.Position, Tashkent.Position, 0f, Lift, Cruise);
            var middle = PropPath.Flight(Astana.Position, Tashkent.Position, 0.5f, Lift, Cruise);
            var end = PropPath.Flight(Astana.Position, Tashkent.Position, 1f, Lift, Cruise);

            Assert.That(start.magnitude, Is.EqualTo(1f + Lift).Within(1e-5f));
            Assert.That(middle.magnitude, Is.EqualTo(1f + Lift + Cruise).Within(1e-5f));
            Assert.That(Vector3.Angle(end, GlobeMath.ToSphere(Tashkent.Position, 1f)), Is.LessThan(0.01f));
        }

        [Test]
        public void Appear_FadesAtEndsOnly()
        {
            Assert.That(PropPath.Appear(0f, 0.1f), Is.EqualTo(0f));
            Assert.That(PropPath.Appear(0.5f, 0.1f), Is.EqualTo(1f));
            Assert.That(PropPath.Appear(1f, 0.1f), Is.EqualTo(0f));
        }

        [Test]
        public void Heading_PointsNorthAndUp()
        {
            var rotation = PropPath.Heading(Astana.Position, 0f);
            var up = GlobeMath.ToSphere(Astana.Position, 1f);

            Assert.That(Vector3.Dot(rotation * Vector3.up, up), Is.EqualTo(1f).Within(1e-4f));
            Assert.That((rotation * Vector3.forward).y, Is.GreaterThan(0f));
        }
    }
}
