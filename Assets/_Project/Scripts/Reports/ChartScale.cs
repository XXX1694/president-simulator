using UnityEngine;

namespace PresidentSimulator.Reports
{
    public readonly struct ChartScale
    {
        private const float Tolerance = 1e-4f;
        private const float FlatPadding = 0.1f;
        private const float MinPadding = 1f;
        private const float Base = 10f;
        private const float RoundToOne = 1.5f;
        private const float RoundToTwo = 3f;
        private const float RoundToFive = 7f;

        public ChartScale(float min, float max, float step)
        {
            Min = min;
            Max = max;
            Step = step;
        }

        public float Min { get; }
        public float Max { get; }
        public float Step { get; }
        public int TickCount => Step > 0f ? Mathf.RoundToInt((Max - Min) / Step) + 1 : 1;

        public float Tick(int index) => Min + Step * index;

        public float Normalize(float value) => Max > Min ? (value - Min) / (Max - Min) : 0.5f;

        public static ChartScale Fit(float low, float high, int targetTicks)
        {
            if (high < low)
                (low, high) = (high, low);

            if (high - low < Tolerance)
            {
                var padding = Mathf.Max(Mathf.Abs(low) * FlatPadding, MinPadding);
                low -= padding;
                high += padding;
            }

            var step = NiceStep((high - low) / Mathf.Max(1, targetTicks - 1));
            var min = Mathf.Floor(low / step + Tolerance) * step;
            var max = Mathf.Ceil(high / step - Tolerance) * step;
            return new ChartScale(min, max, step);
        }

        public static float NiceStep(float raw)
        {
            var magnitude = Mathf.Pow(Base, Mathf.Floor(Mathf.Log10(raw)));
            var fraction = raw / magnitude;
            var nice = fraction < RoundToOne ? 1f : fraction < RoundToTwo ? 2f : fraction < RoundToFive ? 5f : Base;
            return nice * magnitude;
        }
    }
}
