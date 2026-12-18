using PresidentSimulator.Technology;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PresidentSimulator.UI
{
    public sealed class TechBranchView : MonoBehaviour
    {
        [SerializeField] private TechBranch _branch;
        [SerializeField] private TMP_Text _rate;
        [SerializeField] private TMP_Text _studied;
        [SerializeField] private Image _bar;
        [SerializeField] private Image[] _accents = System.Array.Empty<Image>();

        public TechBranch Branch => _branch;

        public void Bind(BranchProgress progress, float monthlyPoints, Color color)
        {
            _rate.text = TechTexts.Rate(monthlyPoints);
            _studied.text = TechTexts.Studied(progress);
            _bar.fillAmount = progress.Fraction;
            _bar.color = color;
            foreach (var accent in _accents)
                accent.color = new Color(color.r, color.g, color.b, accent.color.a);
        }
    }
}
