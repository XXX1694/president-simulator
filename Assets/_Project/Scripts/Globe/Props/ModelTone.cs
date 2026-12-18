using System;
using UnityEngine;

namespace PresidentSimulator.Globe
{
    [Serializable]
    public sealed class ModelTone
    {
        [SerializeField, Range(0f, 1.5f)] private float _saturation = 1f;
        [SerializeField, Range(0f, 1f)] private float _lift;
        [SerializeField] private Color _liftColor = Color.white;
        [SerializeField, Range(0f, 1f)] private float _occlusion = 1f;
        [SerializeField, Min(0.00001f)] private float _occlusionHeight = 0.003f;

        public ModelTone()
        {
        }

        public ModelTone(float saturation, float lift, Color liftColor, float occlusion, float occlusionHeight)
        {
            _saturation = saturation;
            _lift = lift;
            _liftColor = liftColor;
            _occlusion = occlusion;
            _occlusionHeight = occlusionHeight;
        }

        public Color32 Apply(Color32 source, float height)
        {
            Color color = source;
            var gray = color.r * 0.2126f + color.g * 0.7152f + color.b * 0.0722f;
            var tinted = Color.LerpUnclamped(new Color(gray, gray, gray), color, _saturation);
            var lifted = Color.Lerp(tinted, _liftColor, _lift);
            var shade = Mathf.Lerp(_occlusion, 1f, Mathf.Clamp01(height / _occlusionHeight));
            var result = new Color(Mathf.Clamp01(lifted.r * shade), Mathf.Clamp01(lifted.g * shade), Mathf.Clamp01(lifted.b * shade), color.a);
            return result;
        }
    }
}
