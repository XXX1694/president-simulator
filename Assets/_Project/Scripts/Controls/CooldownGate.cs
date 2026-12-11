namespace PresidentSimulator.Controls
{
    public sealed class CooldownGate
    {
        private readonly float _seconds;
        private float _last = float.NegativeInfinity;

        public CooldownGate(float seconds) => _seconds = seconds;

        public bool TryPass(float now)
        {
            if (now - _last < _seconds)
                return false;

            _last = now;
            return true;
        }
    }
}
