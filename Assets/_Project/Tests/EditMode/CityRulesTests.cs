using System.Collections.Generic;
using NUnit.Framework;
using PresidentSimulator.Globe;
using UnityEngine;

namespace PresidentSimulator.Tests
{
    public sealed class CityRulesTests
    {
        private const double Small = 12d;
        private const double Medium = 260d;
        private const double Large = 4300d;
        private static readonly Vector2 Astana = new(71.45f, 51.17f);

        private readonly CityProfile _profile = new();

        [Test]
        public void BuildingCount_GrowsWithGdp()
        {
            var small = CityRules.BuildingCount(Small, _profile);
            var medium = CityRules.BuildingCount(Medium, _profile);
            var large = CityRules.BuildingCount(Large, _profile);

            Assert.That(small, Is.EqualTo(_profile.Buildings.x).Within(1));
            Assert.That(medium, Is.GreaterThan(small));
            Assert.That(large, Is.GreaterThan(medium));
            Assert.That(large, Is.LessThanOrEqualTo(_profile.Buildings.y));
        }

        [Test]
        public void Growth_IsClampedAtBothEnds()
        {
            Assert.That(CityRules.Growth(0d, _profile), Is.EqualTo(0f));
            Assert.That(CityRules.Growth(1e6d, _profile), Is.EqualTo(1f));
            Assert.That(CityRules.Tallest(1e6d, _profile), Is.EqualTo(_profile.Tallest.y).Within(1e-6f));
        }

        [Test]
        public void Plan_IsDeterministicPerSeed()
        {
            var first = CityRules.Plan(Medium, CityRules.Seed("KAZ"), _profile);
            var second = CityRules.Plan(Medium, CityRules.Seed("KAZ"), _profile);
            var other = CityRules.Plan(Medium, CityRules.Seed("UZB"), _profile);

            Assert.That(second.Count, Is.EqualTo(first.Count));
            for (var i = 0; i < first.Count; i++)
                Assert.That(second[i].Position, Is.EqualTo(first[i].Position));
            Assert.That(other[0].Position, Is.Not.EqualTo(first[0].Position));
        }

        [Test]
        public void Plan_KeepsPinClearAndStaysInsideRadius()
        {
            foreach (var gdp in new[] { Small, Medium, Large })
            {
                var radius = CityRules.Radius(gdp, _profile);
                foreach (var building in CityRules.Plan(gdp, CityRules.Seed("IND"), _profile))
                {
                    Assert.That(building.Position.magnitude, Is.GreaterThanOrEqualTo(_profile.KeepOut));
                    Assert.That(building.Reach, Is.LessThanOrEqualTo(radius + 1e-6f));
                    Assert.That(building.Height, Is.InRange(_profile.Lowest, _profile.Tallest.y));
                }
            }
        }

        [Test]
        public void Plan_KeepsViewOfPinOpen()
        {
            var front = 0;
            foreach (var id in new[] { "TKM", "IRN", "AFG", "PAK", "IND" })
            {
                foreach (var gdp in new[] { Small, Medium, Large })
                {
                    foreach (var building in CityRules.Plan(gdp, CityRules.Seed(id), _profile))
                    {
                        if (!CityRules.InFrontOfPin(building.Position, building.Size, _profile))
                            continue;

                        front++;
                        Assert.That(building.Height, Is.EqualTo(_profile.Lowest), id);
                        Assert.That(building.Tower, Is.False, id);
                    }
                }
            }

            Assert.That(front, Is.GreaterThan(0));
        }

        [Test]
        public void InFrontOfPin_CoversOnlyTheLaneTowardsTheCamera()
        {
            var size = Vector2.one * _profile.Footprint.x;
            Assert.That(CityRules.InFrontOfPin(new Vector2(0f, -_profile.KeepOut * 2f), size, _profile), Is.True);
            Assert.That(CityRules.InFrontOfPin(new Vector2(0f, _profile.KeepOut * 2f), size, _profile), Is.False);
            Assert.That(CityRules.InFrontOfPin(new Vector2(_profile.FrontLane + size.x, -_profile.KeepOut * 2f), size, _profile), Is.False);
        }

        [Test]
        public void Plan_BuildingsDoNotOverlap()
        {
            var plan = CityRules.Plan(Large, CityRules.Seed("TUR"), _profile);
            Assert.That(plan.Count, Is.GreaterThanOrEqualTo(CityRules.BuildingCount(Large, _profile) * 3 / 4));
            for (var i = 0; i < plan.Count; i++)
            {
                for (var j = i + 1; j < plan.Count; j++)
                {
                    var delta = plan[i].Position - plan[j].Position;
                    var gap = (plan[i].Size + plan[j].Size) * 0.5f;
                    Assert.That(Mathf.Abs(delta.x) >= gap.x || Mathf.Abs(delta.y) >= gap.y, $"{i} overlaps {j}");
                }
            }
        }

        [Test]
        public void Clip_RemovesBuildingsUnderLabels()
        {
            var plan = CityRules.Plan(Large, CityRules.Seed("KAZ"), _profile);
            var label = new GeoZone(Astana + new Vector2(0f, -1f), 3f, 0.9f);
            var clipped = CityRules.Clip(new List<BuildingSpec>(plan), Astana, new[] { label });

            Assert.That(clipped.Count, Is.LessThan(plan.Count));
            foreach (var building in clipped)
                Assert.That(label.Contains(CityRules.ToGeo(Astana, building.Position)), Is.False);
        }

        [Test]
        public void Economy_FallsBackToPopulation()
        {
            Assert.That(CityRules.Economy(500f, 100d, 10f, 6f), Is.EqualTo(500d));
            Assert.That(CityRules.Economy(0f, 100d, 10f, 6f), Is.EqualTo(100d));
            Assert.That(CityRules.Economy(0f, 0d, 10f, 6f), Is.EqualTo(60d).Within(1e-6d));
        }
    }
}
