using UnityEngine;

namespace PresidentSimulator.Globe
{
    public sealed class ArmyUnit
    {
        private readonly Transform _body;
        private readonly Vector2 _from;
        private readonly Vector2 _to;
        private readonly Quaternion _rest;
        private readonly float _surface;

        public ArmyUnit(Transform body, Vector2 from, Vector2 to, Quaternion rest, float surface)
        {
            _body = body;
            _from = from;
            _to = to;
            _rest = rest;
            _surface = surface;
        }

        public Vector2 Destination => _to;

        public void Apply(float progress)
        {
            if (_body == null)
                return;

            var position = GlobeMath.ToSphere(Vector2.Lerp(_from, _to, progress), _surface);
            var moving = progress < 1f && _from != _to;
            var rotation = moving ? PropPath.Facing(position, GlobeMath.ToSphere(_to, _surface) - GlobeMath.ToSphere(_from, _surface)) : _rest;
            _body.SetLocalPositionAndRotation(position, rotation);
        }
    }
}
