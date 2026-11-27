using UnityEngine;

namespace PresidentSimulator.Globe
{
    public sealed class FaceCamera : MonoBehaviour
    {
        private Transform _camera;

        private void Awake()
        {
            if (Camera.main != null)
                _camera = Camera.main.transform;
        }

        private void LateUpdate()
        {
            if (_camera != null)
                transform.rotation = _camera.rotation;
        }
    }
}
