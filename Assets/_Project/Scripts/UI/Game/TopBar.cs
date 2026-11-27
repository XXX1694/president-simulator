using PresidentSimulator.Simulation;
using PresidentSimulator.World;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PresidentSimulator.UI
{
    public sealed class TopBar : MonoBehaviour
    {
        private const float DangerMargin = 10f;

        [SerializeField] private UiPalette _palette;
        [SerializeField] private BalanceConfig _balance;
        [SerializeField] private TMP_Text _country;
        [SerializeField] private TMP_Text _treasury;
        [SerializeField] private TMP_Text _gdp;
        [SerializeField] private TMP_Text _growth;
        [SerializeField] private TMP_Text _approval;
        [SerializeField] private TMP_Text _army;
        [SerializeField] private TMP_Text _date;
        [SerializeField] private TMP_Text _term;
        [SerializeField] private Image _termFill;

        public void Bind(GameState state, CountryDefinition country)
        {
            _country.text = country.DisplayName;
            _treasury.text = Format.Money(state.Treasury);
            _treasury.color = state.Treasury < 0d ? _palette.Negative : _palette.Text;
            _gdp.text = Format.Money(state.Gdp);
            _growth.text = Format.SignedPercentage(state.LastAnnualGrowth);
            _growth.color = _palette.Tone(state.LastAnnualGrowth, _palette.Text);
            _approval.text = Format.Points(state.Approval) + "%";
            _approval.color = ApprovalColor(state.Approval);
            _army.text = Format.Points(state.Army);

            var month = Mathf.Min(state.Month, _balance.TermLengthMonths - 1);
            _date.text = GameCalendar.Format(_balance.StartYear, month).ToUpperInvariant();
            _term.text = $"Term · month {month + 1} of {_balance.TermLengthMonths}";
            _termFill.fillAmount = (float)state.Month / _balance.TermLengthMonths;
        }

        private Color ApprovalColor(float approval)
        {
            if (approval < _balance.OustedApproval + DangerMargin)
                return _palette.Negative;
            return approval < _balance.ReelectionApproval ? _palette.Warning : _palette.Text;
        }
    }
}
