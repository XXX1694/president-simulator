using PresidentSimulator.Technology;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PresidentSimulator.UI
{
    public sealed class ResearchRow : MonoBehaviour
    {
        private const float IconBackAlpha = 0.2f;
        private const float PausedFill = 0.5f;
        private const float TrackAlpha = 0.12f;

        [SerializeField] private TechBranch _branch;
        [SerializeField] private UiPalette _palette;
        [SerializeField] private Sprite _branchIcon;
        [SerializeField] private Image _iconBack;
        [SerializeField] private Image _icon;
        [SerializeField] private TMP_Text _name;
        [SerializeField] private TMP_Text _detail;
        [SerializeField] private TMP_Text _months;
        [SerializeField] private Image _track;
        [SerializeField] private Image _fill;

        public TechBranch Branch => _branch;

        public void Bind(BranchFocus focus)
        {
            var color = TechScreen.BranchColor(_palette, _branch);
            var title = TechTexts.BranchTitle(_branch);
            _icon.sprite = focus.Tech != null ? focus.Tech.Icon : _branchIcon;
            _iconBack.color = Tint(color, IconBackAlpha);
            _track.color = Tint(_palette.Text, TrackAlpha);
            _fill.fillAmount = focus.Fraction;

            switch (focus.Kind)
            {
                case BranchFocusKind.Active:
                    Show(focus.Tech.Title, _palette.Text, color, title, TechTexts.MonthsLeft(focus.MonthsLeft), color);
                    break;
                case BranchFocusKind.Paused:
                    Show(focus.Tech.Title, _palette.TextDim, _palette.TextDim, TechTexts.Join(title, TechTexts.Paused), string.Empty, Tint(color, PausedFill));
                    break;
                case BranchFocusKind.Complete:
                    Show(TechTexts.BranchDone, _palette.Positive, _palette.Positive, TechTexts.Join(title, TechTexts.Studied(focus.Progress)), string.Empty, _palette.Positive);
                    break;
                default:
                    Show(TechTexts.NotChosen, _palette.TextDim, _palette.TextDim, TechTexts.Join(title, TechTexts.Studied(focus.Progress)), string.Empty, color);
                    break;
            }
        }

        private void Show(string name, Color nameColor, Color iconColor, string detail, string months, Color fill)
        {
            _name.text = name;
            _name.color = nameColor;
            _icon.color = iconColor;
            _detail.text = detail;
            _detail.color = _palette.TextDim;
            _months.text = months;
            _months.color = _palette.Text;
            _fill.color = fill;
        }

        private static Color Tint(Color color, float alpha) => new(color.r, color.g, color.b, alpha);
    }
}
