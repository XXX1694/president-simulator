using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PresidentSimulator.UI
{
    public sealed class AlertRow : MonoBehaviour
    {
        [SerializeField] private Graphic _dot;
        [SerializeField] private TMP_Text _text;

        public void Show(string text, Color color)
        {
            _text.text = text;
            _dot.color = color;
            gameObject.SetActive(true);
        }

        public void Hide() => gameObject.SetActive(false);
    }
}
