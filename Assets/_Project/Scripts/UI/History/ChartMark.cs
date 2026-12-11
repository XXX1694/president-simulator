using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PresidentSimulator.UI
{
    public sealed class ChartMark : MonoBehaviour
    {
        [SerializeField] private RectTransform _rect;
        [SerializeField] private Graphic _line;
        [SerializeField] private TMP_Text _label;
        [SerializeField] private bool _vertical;

        public void Show(float position, string text, Color lineColor, Color textColor)
        {
            gameObject.SetActive(true);
            _rect.anchorMin = _vertical ? new Vector2(position, 0f) : new Vector2(0f, position);
            _rect.anchorMax = _vertical ? new Vector2(position, 1f) : new Vector2(1f, position);
            _rect.anchoredPosition = Vector2.zero;
            _line.color = lineColor;
            _label.text = text;
            _label.color = textColor;
        }

        public void Hide() => gameObject.SetActive(false);
    }
}
