using TMPro;
using UnityEngine;

namespace PresidentSimulator.UI
{
    public sealed class StatRow : MonoBehaviour
    {
        [SerializeField] private TMP_Text _value;

        public void Show(string value, Color color)
        {
            _value.text = value;
            _value.color = color;
            gameObject.SetActive(true);
        }

        public void Hide() => gameObject.SetActive(false);
    }
}
