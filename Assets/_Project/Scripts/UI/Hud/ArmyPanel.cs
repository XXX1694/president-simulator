using System;
using PresidentSimulator.Diplomacy;
using PresidentSimulator.Military;
using PresidentSimulator.Simulation;
using TMPro;
using UnityEngine;

namespace PresidentSimulator.UI
{
    public sealed class ArmyPanel : MonoBehaviour
    {
        private const float NeutralBand = 0.5f;

        [SerializeField] private UiPalette _palette;
        [SerializeField] private BalanceConfig _balance;
        [SerializeField] private StatRow _strength;
        [SerializeField] private StatRow _target;
        [SerializeField] private StatRow _next;
        [SerializeField] private StatRow _pacts;
        [SerializeField] private StatRow _hostile;
        [SerializeField] private ActionButton _drills;
        [SerializeField] private ActionButton _rearm;
        [SerializeField] private ActionButton _downsize;
        [SerializeField] private TMP_Text _note;

        private ArmyRules _rules;
        private GameState _state;

        public event Action Changed;

        private ArmyRules Rules => _rules ??= new ArmyRules(_balance);

        private void Awake()
        {
            _drills.Clicked += () => Order(ArmyOrder.Drills);
            _rearm.Clicked += () => Order(ArmyOrder.Rearm);
            _downsize.Clicked += () => Order(ArmyOrder.Downsize);
        }

        public void Bind(GameState state, TurnResolver resolver)
        {
            _state = state;
            var next = resolver.NextArmy(state);
            _strength.Show(Format.Points(state.Army), _palette.Text);
            _target.Show(Format.Points(resolver.Forecast(state).ArmyTarget), _palette.Text);
            _next.Show(Format.Points(next), Mathf.Abs(next - state.Army) < NeutralBand ? _palette.Text : _palette.Tone(next - state.Army, _palette.Text));
            ShowNeighbours();
            ShowOrders();
        }

        private void ShowNeighbours()
        {
            var pacts = DiplomacyRules.SecurityCount(_state);
            var hostile = DiplomacyRules.HostileCount(_state);
            var pactText = pacts > 0 ? $"{pacts} · цель {Format.SignedCompact(pacts * _balance.SecurityArmyBonus)}" : "0";
            _pacts.Show(pactText, pacts > 0 ? _palette.Positive : _palette.TextDim);
            _hostile.Show(hostile.ToString(), hostile > 0 ? _palette.Negative : _palette.TextDim);
        }

        private void ShowOrders()
        {
            var drills = $"казна {Format.SignedMoney(-Rules.Cost(_state, ArmyOrder.Drills))}, армия {Format.SignedCompact(Rules.ArmyChange(ArmyOrder.Drills))}";
            var wait = Rules.RearmMonthsLeft(_state);
            var rearm = wait > 0
                ? $"доступно через {wait} мес."
                : $"казна {Format.SignedMoney(-Rules.Cost(_state, ArmyOrder.Rearm))}, армия {Format.SignedCompact(Rules.ArmyChange(ArmyOrder.Rearm))}";
            var downsize = $"армия {Format.SignedCompact(Rules.ArmyChange(ArmyOrder.Downsize))}, казна {Format.SignedMoney(Rules.Refund(_state))}, рейтинг {Format.SignedCompact(-_balance.DownsizeApprovalLoss)}";

            _drills.Show("Учения", drills, Rules.CanOrder(_state, ArmyOrder.Drills));
            _rearm.Show("Перевооружение", rearm, Rules.CanOrder(_state, ArmyOrder.Rearm));
            _downsize.Show("Сокращение", downsize, Rules.CanOrder(_state, ArmyOrder.Downsize));
            _note.text = Rules.OrderedThisMonth(_state) ? "Приказ отдан, следующий через месяц" : "Один приказ в месяц";
        }

        private void Order(ArmyOrder order)
        {
            if (_state != null && Rules.TryOrder(_state, order))
                Changed?.Invoke();
        }
    }
}
