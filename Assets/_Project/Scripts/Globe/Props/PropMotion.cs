using UnityEngine;

namespace PresidentSimulator.Globe
{
    public sealed class PropMotion
    {
        private readonly Transform _target;
        private readonly Quaternion _rest;
        private readonly Vector3 _axis;
        private readonly float _degreesPerSecond;
        private readonly float _swing;
        private readonly float _period;
        private readonly float _phase;

        private PropMotion(Transform target, Vector3 axis, float degreesPerSecond, float swing, float period, float phase)
        {
            _target = target;
            _rest = target.localRotation;
            _axis = axis;
            _degreesPerSecond = degreesPerSecond;
            _swing = swing;
            _period = period;
            _phase = phase;
        }

        public static PropMotion Spin(Transform target, Vector3 axis, float degreesPerSecond, float phase) => new(target, axis, degreesPerSecond, 0f, 0f, phase);

        public static PropMotion Nod(Transform target, Vector3 axis, float swing, float period, float phase) => new(target, axis, 0f, swing, period, phase);

        public static float Angle(float clock, float degreesPerSecond, float swing, float period, float phase)
        {
            if (period > 0f)
                return swing * Mathf.Sin((clock / period + phase) * Mathf.PI * 2f);

            return Mathf.Repeat(phase * 360f + clock * degreesPerSecond, 360f);
        }

        public void Apply(float clock)
        {
            if (_target == null)
                return;

            _target.localRotation = _rest * Quaternion.AngleAxis(Angle(clock, _degreesPerSecond, _swing, _period, _phase), _axis);
        }
    }
}
