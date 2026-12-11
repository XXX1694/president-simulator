using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace PresidentSimulator.UI
{
    public static class UiSubmit
    {
        public static bool TrySubmitSelected()
        {
            var system = EventSystem.current;
            var selected = system != null ? system.currentSelectedGameObject : null;
            if (selected == null || !selected.activeInHierarchy)
                return false;
            if (!selected.TryGetComponent<Selectable>(out var selectable) || !selectable.IsInteractable())
                return false;

            return ExecuteEvents.Execute(selected, new BaseEventData(system), ExecuteEvents.submitHandler);
        }

        public static bool TryPress(Button button)
        {
            if (button == null || !button.isActiveAndEnabled || !button.IsInteractable())
                return false;

            button.onClick.Invoke();
            return true;
        }

        public static void ClearSelection()
        {
            if (EventSystem.current != null && EventSystem.current.currentSelectedGameObject != null)
                EventSystem.current.SetSelectedGameObject(null);
        }
    }
}
