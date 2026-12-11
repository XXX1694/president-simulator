using UnityEngine;

namespace PresidentSimulator.Globe
{
    public static class PropZoom
    {
        public static float Grow(float height, Vector2 fadeHeights)
        {
            if (height <= fadeHeights.x)
                return 1f;

            if (height >= fadeHeights.y)
                return 0f;

            return 1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(fadeHeights.x, fadeHeights.y, height));
        }

        public static GeoZone LabelZone(Vector2 labelPosition, float labelSize, int characters, LabelFootprint footprint)
        {
            var halfWidth = labelSize * characters * footprint.WidthPerCharacter * 0.5f + footprint.Margin;
            var halfHeight = labelSize * footprint.HeightPerSize * 0.5f + footprint.Margin;
            return new GeoZone(labelPosition, halfWidth, halfHeight);
        }
    }
}
