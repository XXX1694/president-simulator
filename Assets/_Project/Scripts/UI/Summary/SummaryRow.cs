using TMPro;
using UnityEngine;

namespace PresidentSimulator.UI
{
    public sealed class SummaryRow : MonoBehaviour
    {
        [SerializeField] private TMP_Text _label;
        [SerializeField] private TMP_Text _value;

        public void Show(string label, string value, Color color)
        {
            _label.text = label;
            _value.text = value;
            _value.color = color;
            gameObject.SetActive(true);
        }

        public void Hide() => gameObject.SetActive(false);
    }
}
