using PresidentSimulator.Core;
using UnityEngine;

namespace PresidentSimulator.UI
{
    [RequireComponent(typeof(CanvasGroup))]
    public sealed class CanvasIntro : MonoBehaviour
    {
        [SerializeField] private CanvasGroup _group;
        [SerializeField, Min(0f)] private float _delaySeconds = 0.1f;
        [SerializeField, Min(0.01f)] private float _revealSeconds = 0.7f;

        private void Start()
        {
            if (!SceneLoader.ArrivedSeamlessly || MotionPreference.Reduced)
                return;

            _ = RevealAsync();
        }

        private async Awaitable RevealAsync()
        {
            _group.alpha = 0f;
            var elapsed = -_delaySeconds;
            while (elapsed < _revealSeconds)
            {
                await Awaitable.NextFrameAsync();
                if (this == null)
                    return;

                elapsed += Time.unscaledDeltaTime;
                _group.alpha = Mathf.SmoothStep(0f, 1f, elapsed / _revealSeconds);
            }

            _group.alpha = 1f;
        }
    }
}
