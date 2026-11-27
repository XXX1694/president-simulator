using PresidentSimulator.Simulation;
using PresidentSimulator.World;
using UnityEngine;
using UnityEngine.UIElements;

namespace PresidentSimulator.UI.Views
{
    public sealed class TopBarView
    {
        private const string NegativeClassName = "stat__value--negative";
        private const string PositiveClassName = "stat__value--positive";
        private const string WarningClassName = "stat__value--warning";
        private const float Percent = 100f;
        private const float DangerMargin = 10f;

        private readonly BalanceConfig _config;
        private readonly Label _country;
        private readonly Label _treasury;
        private readonly Label _gdp;
        private readonly Label _growth;
        private readonly Label _approval;
        private readonly Label _army;
        private readonly Label _date;
        private readonly Label _term;
        private readonly VisualElement _termFill;

        public TopBarView(VisualElement root, BalanceConfig config)
        {
            _config = config;
            _country = root.Q<Label>("country-name");
            _treasury = root.Q<Label>("stat-treasury");
            _gdp = root.Q<Label>("stat-gdp");
            _growth = root.Q<Label>("stat-growth");
            _approval = root.Q<Label>("stat-approval");
            _army = root.Q<Label>("stat-army");
            _date = root.Q<Label>("date");
            _term = root.Q<Label>("term");
            _termFill = root.Q<VisualElement>("term-fill");
        }

        public void Bind(GameState state, CountryDefinition country)
        {
            _country.text = country.DisplayName;
            _treasury.text = Format.Money(state.Treasury);
            _gdp.text = Format.Money(state.Gdp);
            _growth.text = Format.SignedPercentage(state.LastAnnualGrowth);
            _approval.text = Format.Points(state.Approval) + "%";
            _army.text = Format.Points(state.Army);

            SetTone(_treasury, state.Treasury < 0d, false);
            SetTone(_growth, state.LastAnnualGrowth < 0f, state.LastAnnualGrowth > 0f);
            _approval.EnableInClassList(WarningClassName, state.Approval < _config.ReelectionApproval);
            _approval.EnableInClassList(NegativeClassName, state.Approval < _config.OustedApproval + DangerMargin);

            var month = Mathf.Min(state.Month, _config.TermLengthMonths - 1);
            _date.text = GameCalendar.Format(_config.StartYear, month).ToUpperInvariant();
            _term.text = $"Term · month {month + 1} of {_config.TermLengthMonths}";
            _termFill.style.width = Length.Percent(Percent * state.Month / _config.TermLengthMonths);
        }

        private static void SetTone(VisualElement element, bool negative, bool positive)
        {
            element.EnableInClassList(NegativeClassName, negative);
            element.EnableInClassList(PositiveClassName, positive);
        }
    }
}
