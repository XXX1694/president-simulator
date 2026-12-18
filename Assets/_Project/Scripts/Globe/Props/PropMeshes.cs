using System.Collections.Generic;
using PresidentSimulator.UI;
using UnityEngine;

namespace PresidentSimulator.Globe
{
    public static class PropMeshes
    {
        public const float Sink = 0.0012f;
        public const float PumpPivot = 0.0042f;
        public const float RotorHeight = 0.0105f;
        public const float RotorForward = 0.00075f;
        public const float DishHeight = 0.0042f;
        public static readonly Vector3 DishAnchor = new(-0.0012f, DishHeight, -0.0008f);

        private const float FootingSink = 0.0003f;
        private const int RoundSides = 8;
        private const float RoofTint = 0.45f;
        private const float TowerTier = 0.62f;
        private const float TowerInset = 0.68f;
        private const float SpireShare = 0.18f;
        private const float PumpSteelShade = 0.45f;
        private const float PumpAccentMute = 0.55f;

        public static Mesh City(IReadOnlyList<BuildingSpec> buildings, UiPalette palette)
        {
            var builder = new MeshBuilder();
            var wall = palette.Gold;
            var roof = Color.Lerp(palette.Gold, palette.TextDim, RoofTint);
            foreach (var building in buildings)
            {
                var center = new Vector3(building.Position.x, 0f, building.Position.y);
                var size = new Vector3(building.Size.x, 0f, building.Size.y);
                if (!building.Tower)
                {
                    Block(builder, center, size, -Sink, building.Height, wall, roof);
                    continue;
                }

                var tier = building.Height * TowerTier;
                Block(builder, center, size, -Sink, tier, wall, roof);
                Block(builder, center, size * TowerInset, tier, building.Height, wall, roof);
                var spire = building.Height * SpireShare;
                builder.Frustum(center + Vector3.up * building.Height, center + Vector3.up * (building.Height + spire), size.x * 0.06f, 0f, 4, palette.GoldBright);
            }

            return builder.Build("City");
        }

        public static Mesh City(IReadOnlyList<BuildingSpec> buildings, CityModels models, int seed, CityProfile profile, ModelTone tone)
        {
            var builder = new MeshBuilder();
            for (var i = 0; i < buildings.Count; i++)
            {
                var building = buildings[i];
                var kind = CityModelRules.Kind(building, profile.BlockRatio);
                var choices = models.Of(kind);
                var model = choices[CityModelRules.Pick(seed, i, (int)kind, choices.Count)];
                var part = model.Body;
                var variant = CityModelRules.Pick(seed, i, part.Variants + (int)kind, part.Variants);
                var footprint = (building.Size.x + building.Size.y) * 0.5f;
                var natural = part.Bounds.max.y * footprint;
                var stretch = CityModelRules.Stretch(building.Height, natural, profile.Stretch);
                var drop = building.Position.sqrMagnitude * 0.5f + FootingSink;
                var position = new Vector3(building.Position.x, -drop, building.Position.y);
                var turn = Quaternion.Euler(0f, CityModelRules.Turn(seed, i), 0f);
                var transform = Matrix4x4.TRS(position, turn, new Vector3(footprint, footprint * stretch, footprint));
                builder.Append(part, variant, transform, tone);
            }

            return builder.Build("City");
        }

        public static Mesh CityShadow(IReadOnlyList<BuildingSpec> buildings, PropShadow shadow)
        {
            var builder = new MeshBuilder();
            foreach (var building in buildings)
            {
                var drop = building.Position.sqrMagnitude * 0.5f;
                var center = building.Position + shadow.Offset(building.Height) * 0.5f;
                builder.Blob(new Vector3(center.x, shadow.Lift - drop, center.y), shadow.Size(building.Size, building.Height), shadow.Strength);
            }

            return builder.Build("CityShadow");
        }

        public static Mesh Shadow(Bounds bounds, PropShadow shadow)
        {
            var builder = new MeshBuilder();
            var size = new Vector2(bounds.size.x, bounds.size.z) * shadow.Spread;
            builder.Blob(new Vector3(bounds.center.x, shadow.Lift, bounds.center.z), size, shadow.Strength);
            return builder.Build("Shadow");
        }

        public static Mesh Plane(UiPalette palette)
        {
            var builder = new MeshBuilder();
            var body = palette.GoldBright;
            var dim = palette.TextDim;
            builder.Frustum(new Vector3(0f, 0f, -0.0055f), new Vector3(0f, 0f, 0.0042f), 0.00062f, 0.00072f, RoundSides, body, false);
            builder.Frustum(new Vector3(0f, 0f, 0.0042f), new Vector3(0f, 0f, 0.0062f), 0.00072f, 0.00008f, RoundSides, body);
            builder.Frustum(new Vector3(0f, 0f, -0.0055f), new Vector3(0f, 0.0002f, -0.0068f), 0.00062f, 0.00012f, RoundSides, body);
            builder.Box(new Vector3(-0.0029f, -0.0001f, -0.0002f), new Vector3(0.0054f, 0.00016f, 0.0019f), Quaternion.Euler(0f, 14f, 0f), body, body);
            builder.Box(new Vector3(0.0029f, -0.0001f, -0.0002f), new Vector3(0.0054f, 0.00016f, 0.0019f), Quaternion.Euler(0f, -14f, 0f), body, body);
            builder.Box(new Vector3(0f, 0.0001f, -0.0058f), new Vector3(0.0036f, 0.00014f, 0.0009f), body, body);
            builder.Box(new Vector3(0f, 0.001f, -0.0059f), new Vector3(0.00016f, 0.0017f, 0.0011f), palette.Accent, palette.Accent);
            builder.Frustum(new Vector3(-0.0022f, -0.00045f, 0.0002f), new Vector3(-0.0022f, -0.00045f, 0.0017f), 0.00034f, 0.0003f, RoundSides, dim);
            builder.Frustum(new Vector3(0.0022f, -0.00045f, 0.0002f), new Vector3(0.0022f, -0.00045f, 0.0017f), 0.00034f, 0.0003f, RoundSides, dim);
            return builder.Build("Plane");
        }

        public static Mesh Ship(UiPalette palette)
        {
            var builder = new MeshBuilder();
            var hull = Color.Lerp(palette.Negative, palette.Panel, 0.45f);
            var deck = palette.TextDim;
            var outline = new[]
            {
                new Vector2(-0.0012f, -0.0052f), new Vector2(0.0012f, -0.0052f), new Vector2(0.0013f, 0.0024f),
                new Vector2(0f, 0.0058f), new Vector2(-0.0013f, 0.0024f)
            };
            builder.Prism(outline, -0.0006f, 0.0007f, hull, deck);
            var cargo = new[] { palette.Accent, palette.Warning, palette.Positive, palette.Gold };
            for (var row = 0; row < 4; row++)
            {
                var z = -0.0016f + row * 0.0016f;
                var color = Color.Lerp(cargo[row % cargo.Length], palette.Panel, 0.25f);
                builder.Box(new Vector3(0f, 0.0011f, z), new Vector3(0.0019f, 0.0008f, 0.0013f), color, Color.Lerp(color, Color.white, 0.2f));
            }

            builder.Box(new Vector3(0f, 0.0015f, -0.0041f), new Vector3(0.0022f, 0.0016f, 0.0012f), palette.GoldBright, palette.GoldBright);
            builder.Frustum(new Vector3(0f, 0.0023f, -0.0045f), new Vector3(0f, 0.0031f, -0.0045f), 0.00022f, 0.0002f, RoundSides, palette.Negative);
            return builder.Build("Ship");
        }

        public static Mesh PumpFrame(UiPalette palette)
        {
            var builder = new MeshBuilder();
            var legs = palette.GoldDim;
            var steel = PumpSteel(palette);
            var accent = PumpAccent(palette);
            builder.Box(new Vector3(0f, -Sink * 0.5f + 0.00015f, -0.0006f), new Vector3(0.0014f, Sink + 0.0003f, 0.0074f), steel, palette.GoldDim);
            builder.Box(new Vector3(-0.0005f, PumpPivot * 0.5f, 0f), new Vector3(0.00028f, PumpPivot, 0.0006f), Quaternion.Euler(0f, 0f, -6f), legs, legs);
            builder.Box(new Vector3(0.0005f, PumpPivot * 0.5f, 0f), new Vector3(0.00028f, PumpPivot, 0.0006f), Quaternion.Euler(0f, 0f, 6f), legs, legs);
            builder.Box(new Vector3(0f, 0.0008f, -0.0033f), new Vector3(0.0011f, 0.0012f, 0.0014f), accent, accent);
            builder.Box(new Vector3(0f, 0.0004f, 0.0038f), new Vector3(0.0005f, 0.0009f, 0.0005f), steel, steel);
            return builder.Build("PumpFrame");
        }

        public static Mesh PumpBeam(UiPalette palette)
        {
            var builder = new MeshBuilder();
            var beam = PumpSteel(palette);
            var accent = PumpAccent(palette);
            builder.Box(new Vector3(0f, 0.0003f, 0.0004f), new Vector3(0.0004f, 0.0004f, 0.0074f), beam, beam);
            builder.Box(new Vector3(0f, -0.0003f, 0.0042f), new Vector3(0.0006f, 0.0019f, 0.0007f), beam, beam);
            builder.Box(new Vector3(0f, -0.0002f, -0.0032f), new Vector3(0.0009f, 0.0011f, 0.0008f), accent, accent);
            return builder.Build("PumpBeam");
        }

        public static Mesh Tower(UiPalette palette)
        {
            var builder = new MeshBuilder();
            var white = palette.GoldBright;
            builder.Frustum(new Vector3(0f, -Sink, 0f), new Vector3(0f, RotorHeight, 0f), 0.00038f, 0.0002f, RoundSides, white);
            builder.Box(new Vector3(0f, RotorHeight, 0.0001f), new Vector3(0.0006f, 0.0006f, 0.0015f), white, white);
            builder.Box(new Vector3(0f, -Sink * 0.5f, 0f), new Vector3(0.0024f, Sink + 0.0003f, 0.0024f), palette.TextDim, palette.GoldDim);
            return builder.Build("Tower");
        }

        public static Mesh Rotor(UiPalette palette)
        {
            var builder = new MeshBuilder();
            var white = palette.GoldBright;
            builder.Frustum(new Vector3(0f, 0f, -0.0002f), new Vector3(0f, 0f, 0.0005f), 0.00036f, 0.00005f, RoundSides, white);
            for (var blade = 0; blade < 3; blade++)
            {
                var turn = Quaternion.Euler(0f, 0f, blade * 120f);
                builder.Box(turn * new Vector3(0f, 0.0026f, 0f), new Vector3(0.0004f, 0.0048f, 0.00008f), turn * Quaternion.Euler(0f, 12f, 0f), white, white);
            }

            return builder.Build("Rotor");
        }

        public static Mesh RadarBase(UiPalette palette)
        {
            var builder = new MeshBuilder();
            var concrete = palette.TextDim;
            builder.Box(new Vector3(0f, -Sink * 0.5f + 0.0004f, 0f), new Vector3(0.0052f, Sink + 0.0008f, 0.0044f), concrete, palette.GoldDim);
            builder.Box(new Vector3(-0.0012f, 0.0012f, -0.0008f), new Vector3(0.0018f, 0.0012f, 0.0016f), palette.Gold, palette.TextDim);
            builder.Dome(new Vector3(0.0014f, 0.0008f, 0.0006f), 0.0016f, RoundSides * 2, 4, palette.GoldBright);
            builder.Frustum(new Vector3(DishAnchor.x, 0.0018f, DishAnchor.z), DishAnchor, 0.00026f, 0.0002f, RoundSides, palette.PanelLight);
            return builder.Build("RadarBase");
        }

        public static Mesh RadarDish(UiPalette palette)
        {
            var builder = new MeshBuilder();
            builder.Box(new Vector3(0f, 0.0006f, 0f), new Vector3(0.0038f, 0.0014f, 0.00022f), Quaternion.Euler(-18f, 0f, 0f), palette.GoldBright, palette.Accent);
            builder.Box(new Vector3(0f, 0.00055f, -0.0004f), new Vector3(0.00018f, 0.00018f, 0.0009f), palette.PanelLight, palette.PanelLight);
            return builder.Build("RadarDish");
        }

        private static Color PumpSteel(UiPalette palette) => Color.Lerp(palette.PanelLight, palette.GoldDim, PumpSteelShade);

        private static Color PumpAccent(UiPalette palette) => Color.Lerp(palette.Warning, palette.GoldDim, PumpAccentMute);

        private static void Block(MeshBuilder builder, Vector3 center, Vector3 footprint, float bottom, float top, Color wall, Color roof)
        {
            var height = top - bottom;
            builder.Box(center + Vector3.up * (bottom + height * 0.5f), new Vector3(footprint.x, height, footprint.z), wall, roof, true);
        }
    }
}
