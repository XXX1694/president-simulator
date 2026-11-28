using PresidentSimulator.Simulation;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace PresidentSimulator.UI
{
    public sealed class StatCell : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
    {
        private const float DangerTint = 0.035f;
        private const float HoverTint = 0.75f;
        private const float DownAngle = 180f;
        private const float AttentionLine = 2f;
        private const float DangerLine = 3f;

        [SerializeField] private UiPalette _palette;
        [SerializeField] private StatTooltip _tooltip;
        [SerializeField] private TMP_Text _label;
        [SerializeField] private TMP_Text _value;
        [SerializeField] private TMP_Text _delta;
        [SerializeField] private Image _arrow;
        [SerializeField] private Image _warning;
        [SerializeField] private Sprite _attentionSign;
        [SerializeField] private Sprite _dangerSign;
        [SerializeField] private Image _tint;
        [SerializeField] private Image _underline;
        [SerializeField] private bool _lowerIsBetter;

        private IndicatorLevel _level;
        private bool _hovered;
        private string _hint = string.Empty;
        private string _note = string.Empty;

        private void OnDisable()
        {
            _hovered = false;
            _tooltip.Hide(_tint.rectTransform);
        }

        public void Show(string value, Color color, IndicatorLevel level, string hint)
        {
            _level = level;
            _hint = hint;
            _value.text = value;
            _value.color = level switch
            {
                IndicatorLevel.Danger => _palette.Negative,
                IndicatorLevel.Attention => _palette.Warning,
                _ => color
            };
            _label.color = level switch
            {
                IndicatorLevel.Danger => _palette.Text,
                IndicatorLevel.Attention => _palette.Warning,
                _ => _palette.TextDim
            };
            _warning.gameObject.SetActive(level != IndicatorLevel.Normal);
            _warning.sprite = level == IndicatorLevel.Danger ? _dangerSign : _attentionSign;
            _warning.color = LevelColor;
            _underline.enabled = level != IndicatorLevel.Normal;
            _underline.color = LevelColor;
            var line = _underline.rectTransform;
            line.sizeDelta = new Vector2(line.sizeDelta.x, level == IndicatorLevel.Danger ? DangerLine : AttentionLine);
            Paint();
        }

        public void ShowChange(double change, string magnitude, string note)
        {
            var color = change > 0d == _lowerIsBetter ? _palette.Negative : _palette.Positive;
            _note = note;
            _delta.text = magnitude;
            _delta.color = color;
            _delta.gameObject.SetActive(true);
            _arrow.color = color;
            _arrow.rectTransform.localEulerAngles = new Vector3(0f, 0f, change > 0d ? 0f : DownAngle);
            _arrow.gameObject.SetActive(true);
            RefreshTooltip();
        }

        public void HideChange()
        {
            _note = string.Empty;
            _delta.gameObject.SetActive(false);
            _arrow.gameObject.SetActive(false);
            RefreshTooltip();
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            _hovered = true;
            Paint();
            _tooltip.Show(_tint.rectTransform, _label.text, _hint, _note);
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            _hovered = false;
            Paint();
            _tooltip.Hide(_tint.rectTransform);
        }

        public void OnPointerClick(PointerEventData eventData) => _tooltip.Hide(_tint.rectTransform);

        private Color LevelColor => _level == IndicatorLevel.Danger ? _palette.Negative : _palette.Warning;

        private void RefreshTooltip()
        {
            if (_hovered)
                _tooltip.Refresh(_tint.rectTransform, _hint, _note);
        }

        private void Paint()
        {
            if (_hovered)
                _tint.color = WithAlpha(_palette.PanelLight, HoverTint);
            else if (_level == IndicatorLevel.Danger)
                _tint.color = WithAlpha(_palette.Negative, DangerTint);
            else
                _tint.color = Color.clear;
        }

        private static Color WithAlpha(Color color, float alpha) => new(color.r, color.g, color.b, alpha);
    }
}
