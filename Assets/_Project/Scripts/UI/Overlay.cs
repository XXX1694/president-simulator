using UnityEngine.UIElements;

namespace PresidentSimulator.UI
{
    public static class Overlay
    {
        private const string OpenClassName = "overlay--open";
        private const string VisibleClassName = "overlay--visible";

        public static bool IsShown(VisualElement element) => element.ClassListContains(OpenClassName);

        public static void Show(VisualElement element)
        {
            element.AddToClassList(OpenClassName);
            element.schedule.Execute(() =>
            {
                if (IsShown(element))
                    element.AddToClassList(VisibleClassName);
            });
        }

        public static void Hide(VisualElement element)
        {
            element.RemoveFromClassList(VisibleClassName);
            element.RemoveFromClassList(OpenClassName);
        }
    }
}
