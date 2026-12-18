using PresidentSimulator.Core;
using UnityEngine;

namespace PresidentSimulator.UI
{
    [RequireComponent(typeof(CanvasGroup))]
    public sealed class ScreenFader : MonoBehaviour
    {
        [SerializeField] private CanvasGroup _group;
        [SerializeField, Min(0.01f)] private float _fadeSeconds = 0.35f;

        private bool _loading;

        private void Start()
        {
            _group.blocksRaycasts = false;
            if (SceneLoader.ArrivedSeamlessly)
            {
                _group.alpha = 0f;
                return;
            }

            _group.alpha = 1f;
            _ = FadeAsync(0f);
        }

        public async Awaitable FadeOutAndLoadAsync(string sceneName)
        {
            if (_loading)
                return;

            _loading = true;
            _group.blocksRaycasts = true;
            await FadeAsync(1f);
            await SceneLoader.LoadAsync(sceneName);
        }

        private async Awaitable FadeAsync(float target)
        {
            var start = _group.alpha;
            var elapsed = 0f;
            while (elapsed < _fadeSeconds)
            {
                elapsed += Time.unscaledDeltaTime;
                _group.alpha = Mathf.Lerp(start, target, elapsed / _fadeSeconds);
                await Awaitable.NextFrameAsync();
                if (this == null)
                    return;
            }

            _group.alpha = target;
        }
    }
}
