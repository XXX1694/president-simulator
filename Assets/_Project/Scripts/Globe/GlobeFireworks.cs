using PresidentSimulator.UI;
using UnityEngine;

namespace PresidentSimulator.Globe
{
    public sealed class GlobeFireworks : MonoBehaviour
    {
        [SerializeField] private ParticleSystem _rockets;
        [SerializeField] private ParticleSystem _sparks;
        [SerializeField] private UiPalette _palette;

        private void Awake()
        {
            var gradient = new Gradient { mode = GradientMode.Fixed };
            gradient.SetKeys(
                new[]
                {
                    new GradientColorKey(_palette.Accent, 0.25f),
                    new GradientColorKey(_palette.Text, 0.5f),
                    new GradientColorKey(_palette.Warning, 0.75f),
                    new GradientColorKey(_palette.Positive, 1f)
                },
                new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(1f, 1f) });
            var main = _sparks.main;
            main.startColor = new ParticleSystem.MinMaxGradient(gradient) { mode = ParticleSystemGradientMode.RandomColor };
        }

        public void Play(Vector3 point)
        {
            transform.SetLocalPositionAndRotation(point, Quaternion.FromToRotation(Vector3.up, point.normalized));
            _rockets.Clear(true);
            _rockets.Play(true);
        }

        public void Stop() => _rockets.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
    }
}
