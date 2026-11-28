using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PresidentSimulator.UI
{
    public sealed class SummaryCard : MonoBehaviour
    {
        private const float ChipTint = 0.06f;
        private const float DownAngle = 180f;

        [SerializeField] private UiPalette _palette;
        [SerializeField] private TMP_Text _value;
        [SerializeField] private Image _chip;
        [SerializeField] private Image _arrow;
        [SerializeField] private TMP_Text _delta;
        [SerializeField] private TMP_Text _was;

        public void Show(string value, Color valueColor, double change, string magnitude, string was)
        {
            _value.text = value;
            _value.color = valueColor;
            if (value == was)
            {
                _chip.gameObject.SetActive(false);
                _was.text = SummaryTexts.Unchanged;
                return;
            }

            _chip.gameObject.SetActive(true);
            var color = change > 0d ? _palette.Positive : _palette.Negative;
            _chip.color = new Color(color.r, color.g, color.b, ChipTint);
            _arrow.color = color;
            _arrow.rectTransform.localEulerAngles = new Vector3(0f, 0f, change > 0d ? 0f : DownAngle);
            _delta.text = magnitude;
            _delta.color = color;
            _was.text = SummaryTexts.Was(was);
        }
    }
}
