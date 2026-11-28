using PresidentSimulator.Diplomacy;
using PresidentSimulator.Simulation;
using PresidentSimulator.World;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PresidentSimulator.UI
{
    public sealed class TopBar : MonoBehaviour
    {
        private const double MoneyEpsilon = 0.005d;
        private const float PointEpsilon = 0.05f;
        private const float RateEpsilon = 0.0005f;
        private const float Percent = 100f;
        private const float MaxStat = 100f;

        [SerializeField] private UiPalette _palette;
        [SerializeField] private BalanceConfig _balance;
        [SerializeField] private Image _flag;
        [SerializeField] private TMP_Text _country;
        [SerializeField] private StatCell _treasury;
        [SerializeField] private StatCell _gdp;
        [SerializeField] private StatCell _growth;
        [SerializeField] private StatCell _inflation;
        [SerializeField] private StatCell _unemployment;
        [SerializeField] private StatCell _approval;
        [SerializeField] private StatCell _army;
        [SerializeField] private Image _approvalFill;
        [SerializeField] private RectTransform _oustedMark;
        [SerializeField] private RectTransform _electionMark;
        [SerializeField] private TMP_Text _date;
        [SerializeField] private TMP_Text _term;
        [SerializeField] private Image _termFill;
        [SerializeField] private Image _researchFill;
        [SerializeField] private GameObject _researchIdle;

        private void Awake()
        {
            PlaceMark(_oustedMark, _balance.OustedApproval);
            PlaceMark(_electionMark, _balance.ReelectionApproval);
        }

        public void Bind(GameState state, CountryDefinition country)
        {
            _flag.sprite = country.Flag;
            _country.text = country.DisplayName;

            var approval = IndicatorRules.Approval(state, _balance);
            _treasury.Show(Format.Money(state.Treasury), _palette.Text, IndicatorRules.Treasury(state, _balance), TopBarTexts.Treasury(state, _balance));
            _gdp.Show(Format.Money(state.Gdp), _palette.Text, IndicatorLevel.Normal, TopBarTexts.Gdp());
            _growth.Show(Format.SignedPercentage(state.LastAnnualGrowth), _palette.Tone(state.LastAnnualGrowth, _palette.Text), IndicatorLevel.Normal, TopBarTexts.Growth());
            _inflation.Show(Format.Rate(state.Inflation), _palette.Text, IndicatorRules.Inflation(state, _balance), TopBarTexts.Inflation(_balance));
            _unemployment.Show(Format.Rate(state.Unemployment), _palette.Text, IndicatorRules.Unemployment(state, _balance), TopBarTexts.Unemployment(_balance));
            _approval.Show(Format.Points(state.Approval) + "%", _palette.Text, approval, TopBarTexts.Approval(_balance));
            _army.Show(Format.Points(state.Army), _palette.Text, IndicatorRules.Army(state, _balance), TopBarTexts.Army(IndicatorRules.SecureArmyLevel(state, _balance), DiplomacyRules.HostileCount(state), _balance));
            _approvalFill.fillAmount = state.Approval / MaxStat;
            _approvalFill.color = approval switch
            {
                IndicatorLevel.Danger => _palette.Negative,
                IndicatorLevel.Attention => _palette.Warning,
                _ => _palette.Accent
            };

            var month = Mathf.Min(state.Month, _balance.TermLengthMonths - 1);
            _date.text = GameCalendar.Format(_balance.StartYear, month);
            _term.text = $"Месяц {month + 1} из {_balance.TermLengthMonths}";
            _termFill.fillAmount = (float)state.Month / _balance.TermLengthMonths;
            ShowChanges(state);
        }

        public void ShowResearch(bool active, float progress)
        {
            _researchFill.fillAmount = active ? Mathf.Max(0.04f, progress) : 0f;
            _researchIdle.SetActive(!active);
        }

        private void ShowChanges(GameState state)
        {
            var known = MonthChange.TryRead(state, out var change);
            ShowMoney(_treasury, known ? change.Treasury : 0d);
            ShowMoney(_gdp, known ? change.Gdp : 0d);
            ShowRate(_growth, known ? change.Growth : 0f);
            ShowRate(_inflation, known ? change.Inflation : 0f);
            ShowRate(_unemployment, known ? change.Unemployment : 0f);
            ShowShare(_approval, known ? change.Approval : 0f);
            ShowPoints(_army, known ? change.Army : 0f);
        }

        private static void ShowMoney(StatCell cell, double change)
        {
            if (System.Math.Abs(change) >= MoneyEpsilon)
                cell.ShowChange(change, Format.Amount(change), TopBarTexts.Since(Format.SignedMoney(change)));
            else
                cell.HideChange();
        }

        private static void ShowRate(StatCell cell, float change)
        {
            if (Mathf.Abs(change) >= RateEpsilon)
                cell.ShowChange(change, Format.Magnitude(change * Percent), TopBarTexts.Since(Format.SignedShare(change)));
            else
                cell.HideChange();
        }

        private static void ShowShare(StatCell cell, float change)
        {
            if (Mathf.Abs(change) >= PointEpsilon)
                cell.ShowChange(change, Format.Magnitude(change), TopBarTexts.Since(Format.SignedShare(change / Percent)));
            else
                cell.HideChange();
        }

        private static void ShowPoints(StatCell cell, float change)
        {
            if (Mathf.Abs(change) >= PointEpsilon)
                cell.ShowChange(change, Format.Magnitude(change), TopBarTexts.Since(Format.SignedPoints(change)));
            else
                cell.HideChange();
        }

        private static void PlaceMark(RectTransform mark, float approval)
        {
            var x = approval / MaxStat;
            mark.anchorMin = new Vector2(x, mark.anchorMin.y);
            mark.anchorMax = new Vector2(x, mark.anchorMax.y);
            mark.anchoredPosition = new Vector2(0f, mark.anchoredPosition.y);
        }
    }
}
