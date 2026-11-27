using UnityEngine;
using UnityEngine.UI;

namespace PresidentSimulator.UI
{
    public sealed class UiMotion : MonoBehaviour
    {
        private void Awake()
        {
            foreach (var button in GetComponentsInChildren<Button>(true))
            {
                if (button.GetComponent<PressScale>() == null)
                    button.gameObject.AddComponent<PressScale>();
            }
        }
    }
}
