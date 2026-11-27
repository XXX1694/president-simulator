using UnityEngine;
using UnityEngine.UI;

namespace PresidentSimulator.UI
{
    public sealed class SmoothFill : MonoBehaviour
    {
        [SerializeField] private Image _image;
        [SerializeField, Min(0.01f)] private float _smoothTime = 0.22f;

        private float _shown;
        private float _target;
        private float _velocity;

        private void OnEnable()
        {
            _shown = _image.fillAmount;
            _target = _shown;
            _velocity = 0f;
        }

        private void LateUpdate()
        {
            if (!Mathf.Approximately(_image.fillAmount, _shown))
                _target = _image.fillAmount;
            if (Mathf.Approximately(_shown, _target))
                return;

            _shown = MotionPreference.Reduced
                ? _target
                : Mathf.SmoothDamp(_shown, _target, ref _velocity, _smoothTime, Mathf.Infinity, Time.unscaledDeltaTime);
            if (Mathf.Abs(_shown - _target) < 0.001f)
                _shown = _target;
            _image.fillAmount = _shown;
        }
    }
}
