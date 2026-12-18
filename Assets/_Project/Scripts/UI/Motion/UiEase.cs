using UnityEngine;

namespace PresidentSimulator.UI
{
    public static class UiEase
    {
        public static float OutCubic(float t)
        {
            var back = 1f - Mathf.Clamp01(t);
            return 1f - back * back * back;
        }

        public static float OutBack(float t, float overshoot)
        {
            var back = Mathf.Clamp01(t) - 1f;
            return 1f + (overshoot + 1f) * back * back * back + overshoot * back * back;
        }

        public static float Breath(float time, float period) => 0.5f - 0.5f * Mathf.Cos(time / Mathf.Max(period, Mathf.Epsilon) * Mathf.PI * 2f);

        public static float Stagger(float elapsed, int index, float step, float duration) => Mathf.Clamp01((elapsed - index * step) / Mathf.Max(duration, Mathf.Epsilon));

        public static float Loop(float time, float period) => Mathf.Repeat(time / Mathf.Max(period, Mathf.Epsilon), 1f);
    }
}
