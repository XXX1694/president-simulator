using System.Collections.Generic;
using NUnit.Framework;
using PresidentSimulator.Globe;
using PresidentSimulator.Simulation;
using PresidentSimulator.World;
using UnityEngine;

namespace PresidentSimulator.Tests
{
    public sealed class ArmyDisplayRulesTests
    {
        private const float Tolerance = 0.01f;
        private static readonly Vector2Int Range = new(1, 5);
        private static readonly Vector2 Capital = new(66f, 43f);

        private static readonly GeoPolygon Land = new("Land", new[]
        {
            new Vector2(60f, 38f), new Vector2(72f, 38f), new Vector2(72f, 48f), new Vector2(60f, 48f)
        });

        [Test]
        public void Vehicles_GrowWithArmyWithinRange()
        {
            Assert.That(ArmyDisplayRules.Vehicles(0f, 20f, Range), Is.EqualTo(1));
            Assert.That(ArmyDisplayRules.Vehicles(50f, 20f, Range), Is.EqualTo(3));
            Assert.That(ArmyDisplayRules.Vehicles(100f, 20f, Range), Is.EqualTo(5));
        }

        [Test]
        public void Patrols_AppearAtFortyAndSeventy()
        {
            var thresholds = new Vector2(40f, 70f);

            Assert.That(ArmyDisplayRules.Patrols(39f, thresholds), Is.EqualTo(0));
            Assert.That(ArmyDisplayRules.Patrols(40f, thresholds), Is.EqualTo(1));
            Assert.That(ArmyDisplayRules.Patrols(85f, thresholds), Is.EqualTo(2));
        }

        [Test]
        public void Direction_PointsTowardTarget()
        {
            var east = ArmyDisplayRules.Direction(Capital, new Vector2(70f, 43f));
            var south = ArmyDisplayRules.Direction(Capital, new Vector2(66f, 40f));

            Assert.That(east.x, Is.EqualTo(1f).Within(Tolerance));
            Assert.That(south.y, Is.EqualTo(-1f).Within(Tolerance));
        }

        [Test]
        public void Slot_SpreadsVehiclesAcrossTheFacing()
        {
            var north = Vector2.up;
            var left = ArmyDisplayRules.Slot(Capital, north, 0, 3, 1f, 0f);
            var middle = ArmyDisplayRules.Slot(Capital, north, 1, 3, 1f, 0f);
            var ahead = ArmyDisplayRules.Slot(Capital, north, 1, 3, 1f, 2f);

            Assert.That(middle, Is.EqualTo(Capital));
            Assert.That(left.y, Is.EqualTo(Capital.y).Within(Tolerance));
            Assert.That(GeoScatter.Distance(left, Capital), Is.EqualTo(1f).Within(Tolerance));
            Assert.That(ahead.y, Is.EqualTo(Capital.y + 2f).Within(Tolerance));
        }

        [Test]
        public void Orbit_KeepsRadiusAroundCenter()
        {
            for (var bearing = 0f; bearing < 360f; bearing += 45f)
                Assert.That(GeoScatter.Distance(ArmyDisplayRules.Orbit(Capital, 1.5f, bearing), Capital), Is.EqualTo(1.5f).Within(Tolerance * 5f));

            Assert.That(ArmyDisplayRules.Orbit(Capital, 1.5f, 180f).y, Is.EqualTo(Capital.y - 1.5f).Within(Tolerance));
        }

        [Test]
        public void TryClosest_PicksCandidateNearestToAim()
        {
            var candidates = new List<Vector2> { new(61f, 40f), new(70f, 46f), new(66f, 39f) };

            Assert.That(ArmyDisplayRules.TryClosest(candidates, new Vector2(72f, 47f), out var closest), Is.True);
            Assert.That(closest, Is.EqualTo(new Vector2(70f, 46f)));
            Assert.That(ArmyDisplayRules.TryClosest(new List<Vector2>(), Capital, out _), Is.False);
        }

        [Test]
        public void BaseSite_PrefersSouthOfCapital_AndAvoidsBlockedZones()
        {
            var free = ArmyDisplayRules.BaseSite(Land, Capital, 1.5f, 12, 0.3f, null);
            var blocked = new List<GeoZone> { GeoZone.Circle(free, 0.5f) };
            var moved = ArmyDisplayRules.BaseSite(Land, Capital, 1.5f, 12, 0.3f, blocked);

            Assert.That(free.y, Is.EqualTo(Capital.y - 1.5f).Within(Tolerance));
            Assert.That(Land.Contains(moved), Is.True);
            Assert.That(GeoScatter.IsFree(moved, blocked), Is.True);
        }

        [Test]
        public void March_EasesFromStartToEnd()
        {
            Assert.That(ArmyDisplayRules.March(0f, 4f), Is.EqualTo(0f));
            Assert.That(ArmyDisplayRules.March(2f, 4f), Is.EqualTo(0.5f).Within(Tolerance));
            Assert.That(ArmyDisplayRules.March(9f, 4f), Is.EqualTo(1f));
        }

        [Test]
        public void Look_FollowsArmyTechDeploymentAndParade()
        {
            var props = new ArmyProps();
            var state = new GameState { CountryId = "KAZ", Army = 75f, Month = 6, LastParadeMonth = 6, DeployedCountryId = "KGZ" };
            state.ResearchedTechIds.Add(props.DronesTechId);

            var look = ArmyLook.From(state, props);

            Assert.That(look.Vehicles, Is.EqualTo(4));
            Assert.That(look.Patrols, Is.EqualTo(2));
            Assert.That(look.Drones, Is.True);
            Assert.That(look.AirDefense, Is.False);
            Assert.That(look.Deployed, Is.True);
            Assert.That(look.Parade, Is.True);

            state.Month = 7;
            state.DeployedCountryId = string.Empty;
            var later = ArmyLook.From(state, props);

            Assert.That(later.Parade, Is.False);
            Assert.That(later.Deployed, Is.False);
            Assert.That(later.Equals(look), Is.False);
            Assert.That(ArmyLook.From(state, props).Equals(later), Is.True);
        }
    }
}
