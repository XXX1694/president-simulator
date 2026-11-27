using PresidentSimulator.Core;
using UnityEngine;
using UnityEngine.UIElements;

namespace PresidentSimulator.UI
{
    public sealed class ScreenFade
    {
        private const string OpaqueClassName = "screen-fade--opaque";
        private const float FadeSeconds = 0.35f;

        private readonly VisualElement _element;

        public ScreenFade(VisualElement element)
        {
            _element = element;
        }

        public bool IsBusy { get; private set; }

        public void FadeIn()
        {
            _element.AddToClassList(OpaqueClassName);
            _element.schedule.Execute(() => _element.RemoveFromClassList(OpaqueClassName));
        }

        public async Awaitable FadeOutAndLoadAsync(string sceneName)
        {
            if (IsBusy)
                return;

            IsBusy = true;
            _element.pickingMode = PickingMode.Position;
            _element.AddToClassList(OpaqueClassName);
            await Awaitable.WaitForSecondsAsync(FadeSeconds);
            await SceneLoader.LoadAsync(sceneName);
        }
    }
}
