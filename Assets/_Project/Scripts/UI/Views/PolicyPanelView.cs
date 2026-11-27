using System;
using PresidentSimulator.Simulation;
using UnityEngine;
using UnityEngine.UIElements;

namespace PresidentSimulator.UI.Views
{
    public sealed class PolicyPanelView
    {
        private const float Percent = 100f;
        private const string NegativeClassName = "forecast__value--negative";
        private const string PositiveClassName = "forecast__value--positive";

        private readonly SliderInt _tax;
        private readonly SliderInt _spending;
        private readonly SliderInt _economy;
        private readonly SliderInt _social;
        private readonly SliderInt _defense;
        private readonly Label _taxValue;
        private readonly Label _spendingValue;
        private readonly Label _economyShare;
        private readonly Label _socialShare;
        private readonly Label _defenseShare;
        private readonly Label _balance;
        private readonly Label _growth;
        private readonly Label _approval;
        private readonly Label _army;
        private Policy _policy;

        public PolicyPanelView(VisualElement root, BalanceConfig config)
        {
            _tax = root.Q<SliderInt>("tax-rate");
            _spending = root.Q<SliderInt>("spending-rate");
            _economy = root.Q<SliderInt>("economy-weight");
            _social = root.Q<SliderInt>("social-weight");
            _defense = root.Q<SliderInt>("defense-weight");
            _taxValue = root.Q<Label>("tax-rate-value");
            _spendingValue = root.Q<Label>("spending-rate-value");
            _economyShare = root.Q<Label>("economy-share");
            _socialShare = root.Q<Label>("social-share");
            _defenseShare = root.Q<Label>("defense-share");
            _balance = root.Q<Label>("forecast-balance");
            _growth = root.Q<Label>("forecast-growth");
            _approval = root.Q<Label>("forecast-approval");
            _army = root.Q<Label>("forecast-army");

            SetRange(_tax, config.MinTaxRate, config.MaxTaxRate);
            SetRange(_spending, config.MinSpendingRate, config.MaxSpendingRate);
            SetRange(_economy, 0f, 1f);
            SetRange(_social, 0f, 1f);
            SetRange(_defense, 0f, 1f);

            Register(_tax, (p, v) => p.TaxRate = v);
            Register(_spending, (p, v) => p.SpendingRate = v);
            Register(_economy, (p, v) => p.EconomyWeight = v);
            Register(_social, (p, v) => p.SocialWeight = v);
            Register(_defense, (p, v) => p.DefenseWeight = v);
        }

        public event Action PolicyChanged;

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
            _balance.text = Format.SignedMoney(forecast.MonthlyBalance) + " / month";
            _growth.text = Format.SignedPercentage(forecast.AnnualGrowth) + " / year";
            _approval.text = $"{Format.Points(state.Approval)}% → {Format.Points(forecast.ApprovalTarget)}%";
            _army.text = $"{Format.Points(state.Army)} → {Format.Points(forecast.ArmyTarget)}";

            SetTone(_balance, forecast.MonthlyBalance < 0d, forecast.MonthlyBalance > 0d);
            SetTone(_growth, forecast.AnnualGrowth < 0f, forecast.AnnualGrowth > 0f);
            SetTone(_approval, forecast.ApprovalTarget < state.Approval, forecast.ApprovalTarget > state.Approval);
            SetTone(_army, forecast.ArmyTarget < state.Army, forecast.ArmyTarget > state.Army);
        }

        private void Register(SliderInt slider, Action<Policy, float> apply)
        {
            slider.RegisterValueChangedCallback(evt =>
            {
                if (_policy == null)
                    return;

                apply(_policy, evt.newValue / Percent);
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
        }

        private static void SetRange(SliderInt slider, float min, float max)
        {
            slider.lowValue = ToPercent(min);
            slider.highValue = ToPercent(max);
        }

        private static int ToPercent(float fraction) => Mathf.RoundToInt(fraction * Percent);

        private static void SetTone(VisualElement element, bool negative, bool positive)
        {
            element.EnableInClassList(NegativeClassName, negative);
            element.EnableInClassList(PositiveClassName, positive);
        }
    }
}
