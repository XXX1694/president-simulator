using System;
using System.Collections.Generic;
using PresidentSimulator.World;
using UnityEngine;

namespace PresidentSimulator.Globe
{
    public static class CityRules
    {
        private const float HeightJitter = 0.35f;
        private const float EdgeJitter = 0.8f;
        private const float SizeJitter = 0.15f;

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

        public static List<BuildingSpec> Plan(double gdpBillions, int seed, CityProfile profile) => Plan(gdpBillions, seed, profile, Vector2.zero, Array.Empty<GeoZone>(), Array.Empty<GeoPolygon>());

        public static List<BuildingSpec> Plan(double gdpBillions, int seed, CityProfile profile, Vector2 center, IReadOnlyList<GeoZone> blocked, IReadOnlyList<GeoPolygon> land)
        {
            var random = new System.Random(seed);
            var count = BuildingCount(gdpBillions, profile);
            var radius = Radius(gdpBillions, profile);
            var tallest = Tallest(gdpBillions, profile);
            var core = new Vector2(0f, profile.CoreShift);
            var lots = Lots(radius, core, random, profile);
            lots.RemoveAll(lot => !IsBuildable(ToGeo(center, lot.Position), blocked, land));
            var taken = Mathf.Min(count, lots.Count);
            var extent = taken > 0 ? lots[taken - 1].Distance : 0f;
            var buildings = new List<BuildingSpec>(taken);
            for (var i = 0; i < taken; i++)
                buildings.Add(Building(lots[i], extent, tallest, random, profile));
            return buildings;
        }

        public static float Share(Vector2 capital, IReadOnlyList<Vector2> others, float radiusDegrees)
        {
            var share = radiusDegrees;
            foreach (var other in others)
            {
                var east = Mathf.DeltaAngle(capital.x, other.x) * Mathf.Cos(capital.y * Mathf.Deg2Rad);
                var distance = new Vector2(east, other.y - capital.y).magnitude;
                if (distance > 0f)
                    share = Mathf.Min(share, distance * 0.5f);
            }

            return share;
        }

        public static Vector2 ToGeo(Vector2 center, Vector2 offset) => GeoScatter.Offset(center, offset.x * Mathf.Rad2Deg, offset.y * Mathf.Rad2Deg);

        public static bool InFrontOfPin(Vector2 position, Vector2 size, CityProfile profile) => position.y < 0f && Mathf.Abs(position.x) < profile.FrontLane + size.x * 0.5f;

        public static bool IsLand(Vector2 geo, IReadOnlyList<GeoPolygon> land)
        {
            if (land.Count == 0)
                return true;

            foreach (var area in land)
            {
                if (area != null && area.Points != null && area.Points.Length >= 3 && area.Contains(geo))
                    return true;
            }

            return false;
        }

        private static bool IsBuildable(Vector2 geo, IReadOnlyList<GeoZone> blocked, IReadOnlyList<GeoPolygon> land) => IsLand(geo, land) && GeoScatter.IsFree(geo, blocked);

        private static List<(Vector2 Position, float Distance)> Lots(float radius, Vector2 core, System.Random random, CityProfile profile)
        {
            var lots = new List<(Vector2 Position, float Distance)>();
            var half = profile.Cell * 0.5f;
            var span = Mathf.CeilToInt(radius / profile.Cell);
            for (var x = -span; x <= span; x++)
            {
                for (var y = -span; y <= span; y++)
                {
                    var position = new Vector2(x * profile.Cell, y * profile.Cell + half);
                    var reach = position.magnitude + half * Mathf.Sqrt(2f);
                    if (position.magnitude < profile.KeepOut + half || reach > radius)
                        continue;

                    var distance = Vector2.Distance(position, core) + (float)random.NextDouble() * profile.Cell * EdgeJitter;
                    lots.Add((position, distance));
                }
            }

            lots.Sort((a, b) => a.Distance.CompareTo(b.Distance));
            return lots;
        }

        private static BuildingSpec Building((Vector2 Position, float Distance) lot, float extent, float tallest, System.Random random, CityProfile profile)
        {
            var centrality = extent > 0f ? 1f - Mathf.Clamp01(lot.Distance / extent) : 1f;
            var largest = Mathf.Min(profile.Footprint.y, profile.Cell - profile.Gap);
            var side = Mathf.Lerp(profile.Footprint.x, largest, centrality);
            var size = new Vector2(Mathf.Min(side * Next(random, 1f - SizeJitter, 1f), largest), Mathf.Min(side * Next(random, 1f - SizeJitter, 1f), largest));
            var slack = (Vector2.one * largest - size) * 0.5f;
            var position = lot.Position + new Vector2(Next(random, -slack.x, slack.x), Next(random, -slack.y, slack.y));
            if (InFrontOfPin(position, size, profile))
                return new BuildingSpec(position, size, profile.Lowest, false);

            var height = Mathf.Lerp(profile.Lowest, tallest, centrality * centrality) * (1f - HeightJitter * (float)random.NextDouble());
            var tower = random.NextDouble() < profile.TowerChance * centrality;
            return new BuildingSpec(position, size, Mathf.Max(height, profile.Lowest), tower);
        }

        private static float Next(System.Random random, float min, float max) => Mathf.Lerp(min, max, (float)random.NextDouble());
    }
}
