using UnityEngine;

namespace PresidentSimulator.Globe
{
    public sealed class ArmyFlyer
    {
        private const float LookAhead = 2f;

        private readonly Transform _body;
        private readonly Vector2 _center;
        private readonly float _radius;
        private readonly float _altitude;
        private readonly float _degreesPerSecond;
        private readonly float _phase;

        public ArmyFlyer(Transform body, Vector2 center, float radius, float altitude, float degreesPerSecond, float phase)
        {
            _body = body;
            _center = center;
            _radius = radius;
            _altitude = altitude;
            _degreesPerSecond = degreesPerSecond;
            _phase = phase;
        }

        public void Apply(float clock)
        {
            if (_body == null)
                return;

            var bearing = _phase + clock * _degreesPerSecond;
            var step = Mathf.Sign(_degreesPerSecond) * LookAhead;
            var position = GlobeMath.ToSphere(ArmyDisplayRules.Orbit(_center, _radius, bearing), _altitude);
            var ahead = GlobeMath.ToSphere(ArmyDisplayRules.Orbit(_center, _radius, bearing + step), _altitude);
            _body.SetLocalPositionAndRotation(position, PropPath.Facing(position, ahead - position));
        }
    }
}
