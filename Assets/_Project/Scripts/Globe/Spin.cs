using UnityEngine;

namespace PresidentSimulator.Globe
{
    public sealed class Spin : MonoBehaviour
    {
        [SerializeField] private Vector3 _degreesPerSecond = new(0f, 0.6f, 0f);

        private void Update() => transform.Rotate(_degreesPerSecond * Time.unscaledDeltaTime, Space.Self);
    }
}
