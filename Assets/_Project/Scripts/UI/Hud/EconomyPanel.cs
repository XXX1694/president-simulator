using System;
using PresidentSimulator.Economy;
using PresidentSimulator.Simulation;
using UnityEngine;

namespace PresidentSimulator.UI
{
    public sealed class EconomyPanel : MonoBehaviour
    {
        private const double MoneyEpsilon = 0.005d;

        [SerializeField] private UiPalette _palette;
        [SerializeField] private BalanceConfig _balance;
        [SerializeField] private StatRow _taxes;
        [SerializeField] private StatRow _economy;
        [SerializeField] private StatRow _social;
        [SerializeField] private StatRow _defense;
        [SerializeField] private StatRow _resources;
        [SerializeField] private StatRow _laws;
        [SerializeField] private StatRow _interest;
        [SerializeField] private StatRow _total;
        [SerializeField] private ActionButton _loan;
        [SerializeField] private StatRow _inflation;
        [SerializeField] private StatRow _unemployment;
        [SerializeField] private StatRow _market;

        private LoanRules _rules;
        private GameState _state;

        public event Action Changed;

        private LoanRules Rules => _rules ??= new LoanRules(_balance);

        private void Awake() => _loan.Clicked += TakeLoan;

        public void Bind(GameState state, TurnResolver resolver)
        {
            _state = state;
            ShowBudget(resolver.Budget(state));
            ShowIndicators(resolver.Forecast(state));
            ShowLoan();
        }

        private void ShowBudget(BudgetBreakdown budget)
        {
            _taxes.Show(Format.SignedMoney(budget.Taxes), _palette.Text);
            _economy.Show(Format.SignedMoney(-budget.Economy), _palette.Text);
            _social.Show(Format.SignedMoney(-budget.Social), _palette.Text);
            _defense.Show(Format.SignedMoney(-budget.Defense), _palette.Text);
            ShowOptional(_resources, budget.Resources);
            ShowOptional(_laws, budget.Laws);
            ShowOptional(_interest, budget.Interest);
            var balance = Math.Abs(budget.Balance) < MoneyEpsilon ? 0d : budget.Balance;
            _total.Show(Format.SignedMoney(balance), _palette.Tone((float)balance, _palette.Text));
        }

        private void ShowOptional(StatRow row, double value)
        {
            if (Math.Abs(value) < MoneyEpsilon)
                row.Hide();
            else
                row.Show(Format.SignedMoney(value), _palette.Tone((float)value, _palette.Text));
        }

        private void ShowIndicators(Forecast forecast)
        {
            _inflation.Show($"{Format.Rate(_state.Inflation)} → {Format.Rate(forecast.InflationTarget)}", _state.Inflation > _balance.ToleratedInflation ? _palette.Warning : _palette.Text);
            _unemployment.Show($"{Format.Rate(_state.Unemployment)} → {Format.Rate(forecast.UnemploymentTarget)}", _state.Unemployment > _balance.ToleratedUnemployment ? _palette.Warning : _palette.Text);
            var phase = MarketRules.Phase(_state, _balance);
            _market.Show(MarketTexts.Describe(phase, MarketRules.IsRising(_state, _balance)), MarketTone(phase));
        }

        private Color MarketTone(MarketPhase phase) => phase switch
        {
            MarketPhase.Boom => _palette.Positive,
            MarketPhase.Slump => _palette.Negative,
            _ => _palette.Text
        };

        private void ShowLoan()
        {
            const string title = "Госзаём";
            if (_state.HasLoan)
            {
                _loan.Show(title, $"вернуть {Format.Money(_state.LoanDue)}: {GameCalendar.Format(_balance.StartYear, _state.LoanDueMonth)}", false, true);
                return;
            }

            if (!Rules.FitsTerm(_state))
            {
                _loan.Show(title, $"в последние {_balance.LoanTermMonths} мес. срока заём не дают", false);
                return;
            }

            var detail = $"казна {Format.SignedMoney(Rules.Amount(_state))}, через {_balance.LoanTermMonths} мес. {Format.SignedMoney(-Rules.Repayment(_state))}";
            _loan.Show(title, detail, Rules.CanTake(_state));
        }

        private void TakeLoan()
        {
            if (_state != null && Rules.TryTake(_state))
                Changed?.Invoke();
        }
    }
}
