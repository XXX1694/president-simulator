using System;
using PresidentSimulator.Economy;
using PresidentSimulator.Simulation;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PresidentSimulator.UI
{
    public sealed class PolicyPanel : MonoBehaviour
    {
        private const float Percent = 100f;
        private const float NeutralBand = 0.5f;
        private const int HintSizePercent = 70;

        [SerializeField] private UiPalette _palette;
        [SerializeField] private BalanceConfig _balance;
        [SerializeField] private Slider _tax;
        [SerializeField] private Slider _spending;
        [SerializeField] private Slider _economy;
        [SerializeField] private Slider _social;
        [SerializeField] private Slider _defense;
        [SerializeField] private TMP_Text _taxValue;
        [SerializeField] private TMP_Text _spendingValue;
        [SerializeField] private TMP_Text _economyShare;
        [SerializeField] private TMP_Text _socialShare;
        [SerializeField] private TMP_Text _defenseShare;
        [SerializeField] private TMP_Text _forecastBalance;
        [SerializeField] private TMP_Text _forecastGrowth;
        [SerializeField] private TMP_Text _forecastApproval;
        [SerializeField] private TMP_Text _forecastArmy;
        [SerializeField] private TMP_Text _forecastInflation;
        [SerializeField] private TMP_Text _forecastUnemployment;
        [SerializeField] private LayoutElement _economyBar;
        [SerializeField] private LayoutElement _socialBar;
        [SerializeField] private LayoutElement _defenseBar;

        private Policy _policy;

        public event Action PolicyChanged;

        private void Awake()
        {
            SetRange(_tax, _balance.MinTaxRate, _balance.MaxTaxRate);
            SetRange(_spending, _balance.MinSpendingRate, _balance.MaxSpendingRate);
            SetRange(_economy, 0f, 1f);
            SetRange(_social, 0f, 1f);
            SetRange(_defense, 0f, 1f);
            Register(_tax, (p, v) => p.TaxRate = v);
            Register(_spending, (p, v) => p.SpendingRate = v);
            Register(_economy, (p, v) => p.EconomyWeight = v);
            Register(_social, (p, v) => p.SocialWeight = v);
            Register(_defense, (p, v) => p.DefenseWeight = v);
        }

        public void Bind(Policy policy)
        {
            _policy = policy;
            _tax.SetValueWithoutNotify(ToPercent(policy.TaxRate));
            _spending.SetValueWithoutNotify(ToPercent(policy.SpendingRate));
            _economy.SetValueWithoutNotify(ToPercent(policy.EconomyWeight));
            _social.SetValueWithoutNotify(ToPercent(policy.SocialWeight));
            _defense.SetValueWithoutNotify(ToPercent(policy.DefenseWeight));
            RefreshLabels();
        }

        public void ShowForecast(Forecast forecast, GameState state)
        {
            _forecastBalance.text = Format.SignedMoney(forecast.MonthlyBalance) + " в месяц";
            _forecastBalance.color = _palette.Tone((float)forecast.MonthlyBalance, _palette.Text);
            _forecastGrowth.text = Format.SignedPercentage(forecast.AnnualGrowth) + " в год";
            _forecastGrowth.color = _palette.Tone(forecast.AnnualGrowth, _palette.Text);
            _forecastApproval.text = $"{Format.Points(state.Approval)}% → {Format.Points(forecast.ApprovalTarget)}%";
            _forecastApproval.color = Trend(forecast.ApprovalTarget - state.Approval);
            _forecastArmy.text = $"{Format.Points(state.Army)} → {Format.Points(forecast.ArmyTarget)}";
            _forecastArmy.color = Trend(forecast.ArmyTarget - state.Army);
            _forecastInflation.text = $"{Format.Rate(state.Inflation)} → {Format.Rate(forecast.InflationTarget)}";
            _forecastInflation.color = Trend((state.Inflation - forecast.InflationTarget) * Percent);
            _forecastUnemployment.text = $"{Format.Rate(state.Unemployment)} → {Format.Rate(forecast.UnemploymentTarget)}";
            _forecastUnemployment.color = Trend((state.Unemployment - forecast.UnemploymentTarget) * Percent);
            _taxValue.text = TaxText(state);
        }

        private string TaxText(GameState state)
        {
            var current = Format.Percentage(state.Policy.TaxRate);
            var habit = Format.Percentage(MacroRules.HabitualTax(state, _balance));
            if (habit == current)
                return current;

            return $"{current} <size={HintSizePercent}%><color=#{ColorUtility.ToHtmlStringRGB(_palette.TextDim)}>привыкли к {habit}</color></size>";
        }

        private Color Trend(float delta) => Mathf.Abs(delta) < NeutralBand ? _palette.Text : _palette.Tone(delta, _palette.Text);

        private void Register(Slider slider, Action<Policy, float> apply)
        {
            slider.onValueChanged.AddListener(value =>
            {
                if (_policy == null)
                    return;

                apply(_policy, value / Percent);
                RefreshLabels();
                PolicyChanged?.Invoke();
            });
        }

        private void RefreshLabels()
        {
            _taxValue.text = Format.Percentage(_policy.TaxRate);
            _spendingValue.text = Format.Percentage(_policy.SpendingRate);
            _economyShare.text = Format.Percentage(_policy.EconomyShare);
            _socialShare.text = Format.Percentage(_policy.SocialShare);
            _defenseShare.text = Format.Percentage(_policy.DefenseShare);
            _economyBar.flexibleWidth = _policy.EconomyShare;
            _socialBar.flexibleWidth = _policy.SocialShare;
            _defenseBar.flexibleWidth = _policy.DefenseShare;
        }

        private static void SetRange(Slider slider, float min, float max)
        {
            slider.wholeNumbers = true;
            slider.minValue = ToPercent(min);
            slider.maxValue = ToPercent(max);
        }

        private static int ToPercent(float fraction) => Mathf.RoundToInt(fraction * Percent);
    }
}
