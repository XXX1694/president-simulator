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
        [SerializeField] private Image _flag;
        [SerializeField] private TMP_Text _country;
        [SerializeField] private TMP_Text _treasury;
        [SerializeField] private TMP_Text _gdp;
        [SerializeField] private TMP_Text _growth;
        [SerializeField] private TMP_Text _approval;
        [SerializeField] private TMP_Text _army;
        [SerializeField] private TMP_Text _date;
        [SerializeField] private TMP_Text _term;
        [SerializeField] private Image _termFill;
        [SerializeField] private StatDelta _treasuryDelta;
        [SerializeField] private StatDelta _gdpDelta;
        [SerializeField] private StatDelta _approvalDelta;
        [SerializeField] private StatDelta _armyDelta;
        [SerializeField] private Image _researchFill;
        [SerializeField] private GameObject _researchIdle;

        private const double MoneyEpsilon = 0.005d;
        private const float PointEpsilon = 0.05f;

        private int _lastMonth = -1;
        private double _lastTreasury;
        private double _lastGdp;
        private float _lastApproval;
        private float _lastArmy;

        public void Bind(GameState state, CountryDefinition country)
        {
            _flag.sprite = country.Flag;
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
            _date.text = GameCalendar.Format(_balance.StartYear, month);
            _term.text = $"Месяц {month + 1} из {_balance.TermLengthMonths}";
            _termFill.fillAmount = (float)state.Month / _balance.TermLengthMonths;
            ShowDeltas(state);
        }

        public void ShowResearch(bool active, float progress)
        {
            _researchFill.fillAmount = active ? Mathf.Max(0.04f, progress) : 0f;
            _researchIdle.SetActive(!active);
        }

        private void ShowDeltas(GameState state)
        {
            if (_lastMonth >= 0 && state.Month == _lastMonth + 1)
            {
                ShowMoney(_treasuryDelta, state.Treasury - _lastTreasury);
                ShowMoney(_gdpDelta, state.Gdp - _lastGdp);
                ShowPoints(_approvalDelta, state.Approval - _lastApproval);
                ShowPoints(_armyDelta, state.Army - _lastArmy);
            }

            _lastMonth = state.Month;
            _lastTreasury = state.Treasury;
            _lastGdp = state.Gdp;
            _lastApproval = state.Approval;
            _lastArmy = state.Army;
        }

        private void ShowMoney(StatDelta delta, double change)
        {
            if (System.Math.Abs(change) >= MoneyEpsilon)
                delta.Show(Format.SignedAmount(change), _palette.Tone((float)change, _palette.TextDim));
        }

        private void ShowPoints(StatDelta delta, float change)
        {
            if (Mathf.Abs(change) >= PointEpsilon)
                delta.Show(Format.SignedPoints(change), _palette.Tone(change, _palette.TextDim));
        }

        private Color ApprovalColor(float approval)
        {
            if (approval < _balance.OustedApproval + DangerMargin)
                return _palette.Negative;
            return approval < _balance.ReelectionApproval ? _palette.Warning : _palette.Text;
        }
    }
}
