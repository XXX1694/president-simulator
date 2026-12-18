using PresidentSimulator.UI;
using UnityEngine;

namespace PresidentSimulator.Globe
{
    public static class ArmyMeshes
    {
        private const float ArmorTone = 0.42f;
        private const float OliveShare = 0.5f;
        private const float TubeTone = 0.35f;
        private const float TubeTilt = -48f;

        public static Color Armor(UiPalette palette) => Color.Lerp(Color.Lerp(palette.Positive, palette.Gold, OliveShare), palette.Background, ArmorTone);

        public static Mesh LauncherTubes(UiPalette palette)
        {
            var builder = new MeshBuilder();
            var tube = Color.Lerp(Armor(palette), palette.GoldBright, TubeTone);
            var tilt = Quaternion.Euler(TubeTilt, 0f, 0f);
            for (var x = 0; x < 2; x++)
            {
                for (var y = 0; y < 2; y++)
                {
                    var offset = new Vector3((x - 0.5f) * 0.00062f, y * 0.00058f, 0f);
                    builder.Box(tilt * (offset + new Vector3(0f, 0.0003f, 0.0016f)), new Vector3(0.00052f, 0.00052f, 0.0036f), tilt, tube, Color.Lerp(tube, Color.white, 0.2f));
                }
            }

            builder.Box(new Vector3(0f, 0.0001f, 0f), new Vector3(0.0012f, 0.0002f, 0.0012f), palette.TextDim, palette.TextDim);
            return builder.Build("LauncherTubes");
        }
    }
}
