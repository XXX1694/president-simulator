using PresidentSimulator.Audio;
using UnityEngine;
using UnityEngine.UI;

namespace PresidentSimulator.UI
{
    public sealed class ComingSoon : MonoBehaviour
    {
        private const string Notice = "Раздел в разработке";

        [SerializeField] private Button _button;
        [SerializeField] private ReportToast _toast;
        [SerializeField] private RectTransform _shaken;
        [SerializeField] private string _title;
        [SerializeField, Min(0f)] private float _shakeDegrees = 9f;
        [SerializeField, Min(0.01f)] private float _shakeSeconds = 0.35f;
        [SerializeField, Min(1f)] private float _shakeTurns = 3f;

        private float _elapsed = float.MaxValue;

        private void Awake() => _button.onClick.AddListener(Notify);

        private void Update()
        {
            if (_elapsed >= _shakeSeconds)
                return;

            _elapsed += Time.unscaledDeltaTime;
            var progress = Mathf.Clamp01(_elapsed / _shakeSeconds);
            var angle = Mathf.Sin(progress * _shakeTurns * Mathf.PI * 2f) * _shakeDegrees * (1f - progress);
            _shaken.localRotation = Quaternion.Euler(0f, 0f, angle);
        }

        private void Notify()
        {
            _elapsed = MotionPreference.Reduced ? float.MaxValue : 0f;
            AudioDirector.Play(SoundId.Back);
            _toast.Show(_title, Notice);
        }
    }
}
