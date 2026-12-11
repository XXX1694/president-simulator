using System;
using System.Collections.Generic;
using UnityEngine;

namespace PresidentSimulator.Globe
{
    public static class CityRules
    {
        private const float GoldenAngle = 137.50776f;
        private const float HeightJitter = 0.35f;
        private const float AngleJitter = 25f;

        public static float Growth(double gdpBillions, CityProfile profile)
        {
            if (gdpBillions <= profile.SmallGdpBillions)
                return 0f;

            var span = Math.Log(profile.LargeGdpBillions / profile.SmallGdpBillions);
            return Mathf.Clamp01((float)(Math.Log(gdpBillions / profile.SmallGdpBillions) / span));
        }

        public static int BuildingCount(double gdpBillions, CityProfile profile)
        {
            var growth = Growth(gdpBillions, profile);
            return Mathf.RoundToInt(Mathf.Lerp(profile.Buildings.x, profile.Buildings.y, growth));
        }

        public static float Radius(double gdpBillions, CityProfile profile) => Mathf.Lerp(profile.Radius.x, profile.Radius.y, Growth(gdpBillions, profile));

        public static float Tallest(double gdpBillions, CityProfile profile) => Mathf.Lerp(profile.Tallest.x, profile.Tallest.y, Growth(gdpBillions, profile));

        public static double Economy(float overrideBillions, double startBillions, float populationMillions, float billionsPerMillion)
        {
            if (overrideBillions > 0f)
                return overrideBillions;

            return startBillions > 0d ? startBillions : Mathf.Max(populationMillions, 0f) * billionsPerMillion;
        }

        public static int Seed(string id)
        {
            var hash = 17;
            if (id == null)
                return hash;

            foreach (var c in id)
                hash = unchecked(hash * 31 + c);
            return hash;
        }

        public static List<BuildingSpec> Plan(double gdpBillions, int seed, CityProfile profile)
        {
            var random = new System.Random(seed);
            var count = BuildingCount(gdpBillions, profile);
            var radius = Radius(gdpBillions, profile);
            var tallest = Tallest(gdpBillions, profile);
            var buildings = new List<BuildingSpec>(count);
            for (var i = 0; i < count; i++)
            {
                var spot = (i + 0.5f) / count;
                for (var attempt = 0; attempt < profile.AttemptsPerBuilding; attempt++)
                {
                    var building = Candidate(i, spot, attempt, random, radius, tallest, profile);
                    if (Fits(building, buildings, radius, profile))
                    {
                        buildings.Add(building);
                        break;
                    }
                }
            }

            return buildings;
        }

        public static List<BuildingSpec> Clip(List<BuildingSpec> buildings, Vector2 center, IReadOnlyList<GeoZone> blocked)
        {
            buildings.RemoveAll(building => !GeoScatter.IsFree(ToGeo(center, building.Position), blocked));
            return buildings;
        }

        public static Vector2 ToGeo(Vector2 center, Vector2 offset) => GeoScatter.Offset(center, offset.x * Mathf.Rad2Deg, offset.y * Mathf.Rad2Deg);

        public static bool InFrontOfPin(Vector2 position, Vector2 size, CityProfile profile) => position.y < 0f && Mathf.Abs(position.x) < profile.FrontLane + size.x * 0.5f;

        private static BuildingSpec Candidate(int index, float spot, int attempt, System.Random random, float radius, float tallest, CityProfile profile)
        {
            var size = new Vector2(Next(random, profile.Footprint.x, profile.Footprint.y), Next(random, profile.Footprint.x, profile.Footprint.y));
            var inner = profile.KeepOut + size.magnitude * 0.5f;
            var outer = Mathf.Max(inner, radius - size.magnitude * 0.5f);
            var spread = Mathf.Clamp01(spot + attempt * (1f - spot) / profile.AttemptsPerBuilding);
            var distance = Mathf.Lerp(inner, outer, Mathf.Sqrt(spread));
            var angle = (index * GoldenAngle + Next(random, -AngleJitter, AngleJitter)) * Mathf.Deg2Rad;
            var position = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * distance;
            var centrality = 1f - Mathf.InverseLerp(inner, radius, distance);
            var height = Mathf.Lerp(profile.Lowest, tallest, centrality * centrality) * (1f - HeightJitter * (float)random.NextDouble());
            var tower = random.NextDouble() < profile.TowerChance * centrality;
            if (InFrontOfPin(position, size, profile))
                return new BuildingSpec(position, size, profile.Lowest, false);

            return new BuildingSpec(position, size, Mathf.Max(height, profile.Lowest), tower);
        }

        private static bool Fits(BuildingSpec building, List<BuildingSpec> placed, float radius, CityProfile profile)
        {
            if (building.Position.magnitude < profile.KeepOut || building.Reach > radius)
                return false;

            foreach (var other in placed)
            {
                var gap = (building.Size + other.Size) * 0.5f + Vector2.one * profile.Gap;
                var delta = building.Position - other.Position;
                if (Mathf.Abs(delta.x) < gap.x && Mathf.Abs(delta.y) < gap.y)
                    return false;
            }

            return true;
        }

        private static float Next(System.Random random, float min, float max) => Mathf.Lerp(min, max, (float)random.NextDouble());
    }
}
