using UnityEngine;

namespace PresidentSimulator.Globe
{
    public static class CityModelRules
    {
        private const int QuarterTurn = 90;
        private const int Turns = 4;

        public static BuildingKind Kind(BuildingSpec building, float blockRatio)
        {
            if (building.Tower)
                return BuildingKind.Tower;

            var footprint = Mathf.Max(building.Size.x, building.Size.y);
            return footprint > 0f && building.Height / footprint >= blockRatio ? BuildingKind.Block : BuildingKind.House;
        }

        public static float Stretch(float wanted, float natural, Vector2 range)
        {
            if (natural <= 0f)
                return 1f;

            return Mathf.Clamp(wanted / natural, range.x, range.y);
        }

        public static int Pick(int seed, int index, int salt, int count)
        {
            if (count <= 1)
                return 0;

            unchecked
            {
                var hash = seed * 73856093 ^ (index + 1) * 19349663 ^ (salt + 1) * 83492791;
                hash ^= hash >> 13;
                hash *= 1274126177;
                return (int)((uint)hash % (uint)count);
            }
        }

        public static float Turn(int seed, int index) => Pick(seed, index, Turns, Turns) * QuarterTurn;
    }
}
