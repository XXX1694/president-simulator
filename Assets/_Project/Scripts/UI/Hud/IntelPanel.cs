using System;
using System.Collections.Generic;
using PresidentSimulator.Diplomacy;
using PresidentSimulator.Events;
using PresidentSimulator.Intelligence;
using PresidentSimulator.Simulation;
using PresidentSimulator.World;
using TMPro;
using UnityEngine;

namespace PresidentSimulator.UI
{
    public sealed class IntelPanel : MonoBehaviour
    {
        [SerializeField] private UiPalette _palette;
        [SerializeField] private BalanceConfig _balance;
        [SerializeField] private ActionButton _forecast;
        [SerializeField] private ActionButton _counter;
        [SerializeField] private TMP_Dropdown _target;
        [SerializeField] private ActionButton _influence;
        [SerializeField] private TMP_Text _result;
        [SerializeField] private TMP_Text _note;

        private readonly List<RelationState> _targets = new();
        private readonly List<string> _names = new();
        private IntelRules _rules;
        private GameState _state;
        private IReadOnlyList<EventDefinition> _events;
        private int _resultMonth = GameState.Never;

        public event Action Changed;

        private IntelRules Rules => _rules ??= new IntelRules(_balance);

        private RelationState Selected => _target.value >= 0 && _target.value < _targets.Count ? _targets[_target.value] : null;

        private void Awake()
        {
            _forecast.Clicked += DoForecast;
            _counter.Clicked += DoCounter;
            _influence.Clicked += DoInfluence;
            _target.onValueChanged.AddListener(_ => Refresh());
        }

        public void Bind(GameState state, MapDefinition map, IReadOnlyList<EventDefinition> events)
        {
            if (_state != state)
                FillTargets(state, map);

            _state = state;
            _events = events;
            Refresh();
        }

        private void FillTargets(GameState state, MapDefinition map)
        {
            _targets.Clear();
            _names.Clear();
            foreach (var relation in state.Relations)
            {
                var country = map.FindCountry(relation.CountryId);
                if (country == null)
                    continue;

                _targets.Add(relation);
                _names.Add(country.DisplayName);
            }

            _target.ClearOptions();
            _target.AddOptions(_names);
            _target.SetValueWithoutNotify(0);
            _resultMonth = GameState.Never;
        }

        private void Refresh()
        {
            if (_state == null)
                return;

            ShowForecast();
            ShowCounter();
            ShowInfluence();
            _result.gameObject.SetActive(_resultMonth == _state.Month);
            _note.text = Rules.ActedThisMonth(_state) ? "Операция проведена, следующая через месяц" : "Одна операция в месяц";
        }

        private void ShowForecast()
        {
            const string title = "Прогноз";
            var known = Rules.HasForecast(_state) ? EventRules.Find(_events, _state.ForecastEventId) : null;
            if (known != null)
            {
                _forecast.Show(title, $"{Date(_state.ForecastEventMonth)}: {known.Title}", false, true);
                return;
            }

            _forecast.Show(title, $"казна {Cost(IntelOperation.Forecast)}, покажет следующее событие", Rules.CanForecast(_state, _events));
        }

        private void ShowCounter()
        {
            const string title = "Контрразведка";
            if (Rules.IsCounterIntelActive(_state))
            {
                _counter.Show(title, $"армия в кризисах {Format.SignedCompact(_state.CrisisArmyBonus)} по {Date(_state.CrisisBonusUntilMonth)}", false, true);
                return;
            }

            var detail = $"казна {Cost(IntelOperation.CounterIntel)}, армия в кризисах {Format.SignedCompact(_balance.CounterIntelArmyBonus)} на {_balance.CounterIntelMonths} мес.";
            _counter.Show(title, detail, Rules.CanCounter(_state));
        }

        private void ShowInfluence()
        {
            var detail = $"казна {Cost(IntelOperation.Influence)}, отношения {Format.SignedInt(_balance.InfluenceRelationGain)}\nриск {Format.Percentage(_balance.InfluenceExposureChance)}: {ExposureText()}";
            _influence.Show("Влияние", detail, Rules.CanInfluence(_state, Selected));
        }

        private void DoForecast()
        {
            if (_state != null && Rules.TryForecast(_state, _events))
                Changed?.Invoke();
        }

        private void DoCounter()
        {
            if (_state != null && Rules.TryCounter(_state))
                Changed?.Invoke();
        }

        private void DoInfluence()
        {
            var relation = Selected;
            if (_state == null || relation == null)
                return;

            var name = _names[_target.value];
            var outcome = Rules.TryInfluence(_state, relation, name);
            if (outcome == IntelOutcome.Refused)
                return;

            var exposed = outcome == IntelOutcome.Exposed;
            _resultMonth = _state.Month;
            _result.text = exposed ? $"{name}: раскрыто, {ExposureText()}" : $"{name}: отношения {Format.SignedInt(_balance.InfluenceRelationGain)}";
            _result.color = exposed ? _palette.Negative : _palette.Positive;
            Changed?.Invoke();
        }

        private string ExposureText()
        {
            return $"отношения {Format.SignedInt(-_balance.ExposureRelationLoss)}, рейтинг {Format.SignedCompact(-_balance.ExposureApprovalLoss)}";
        }

        private string Cost(IntelOperation operation) => Format.SignedMoney(-Rules.Cost(_state, operation));

        private string Date(int month) => GameCalendar.Format(_balance.StartYear, month);
    }
}
